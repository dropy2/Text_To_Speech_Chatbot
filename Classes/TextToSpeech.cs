using ExtensionMethods;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Speech.Synthesis;
using System.Text.RegularExpressions;
using System.Threading;

namespace TTSBot
{
    /// <summary>Runs the chat commands and speaks the chat messages.</summary>
    public class TextToSpeech
    {
        private static readonly Regex notAllowedInAlias = new(@"[^a-zA-Z0-9 -.&,%£+=?*@!#]");

        public readonly TwitchBot twitch_bot;

        public readonly CommandsManager commands;

        /// <summary>Raised by the command that closes the program. Not raised on the UI thread.</summary>
        public event Action? CloseRequested;

        private readonly SettingsManager settingsManager;

        private readonly ChatUserManager users = new();

        private readonly IgnoredWords ignoredWords = new();

        private readonly SubstitutionWords substitutionWords = new();

        // Commands run when they arrive while the speech thread may be preparing a message, and both use the
        // three objects above. Never held while speaking.
        private readonly object dataLock = new();

        private readonly SpeechSynthesizer synth = new();

        private readonly Lazy<IReadOnlyList<InstalledVoice>> voices;

        // Messages waiting to be spoken.
        private readonly BlockingCollection<ChatData> messageBuffer = new();

        private readonly CancellationTokenSource cts = new();

        private KickBot? kick_bot;

        private string previousUserName = "";

        public TextToSpeech(SettingsManager settingsManager)
        {
            this.settingsManager = settingsManager;
            voices = new(() => synth.GetInstalledVoices());
            commands = new CommandsManager(this);
            twitch_bot = new TwitchBot(this, settingsManager.settings);

            // A background thread cannot keep the program running after its window is closed.
            new Thread(MainLoop) { IsBackground = true, Name = "Speech" }.Start();
        }

        /// <summary>Handles a new chat message: runs it if it is a command, and queues it for speaking.</summary>
        public void Receive(ChatData chatData)
        {
            CheckForChatCommands(chatData);
            messageBuffer.Add(chatData);
        }

        /// <summary>Pauses or resumes the speech. Returns null if there was nothing to pause.</summary>
        public bool? TogglePause()
        {
            switch (synth.State)
            {
                case SynthesizerState.Paused:
                    synth.Resume();
                    return false;
                case SynthesizerState.Speaking:
                    synth.Pause();
                    return true;
                default:
                    return null;
            }
        }

        public void Skip() => synth.SpeakAsyncCancelAll();

        public void SkipAll()
        {
            while (messageBuffer.TryTake(out _)) { }
            Skip();
        }

        /// <summary>Stops speaking for good.</summary>
        public void Shutdown()
        {
            cts.Cancel();
            SkipAll();
            // While paused it would wait forever for the current message to end.
            if (synth.State == SynthesizerState.Paused) synth.Resume();
            synth.Dispose();
        }

        private void MainLoop()
        {
            try
            {
                // Sleeps until there is a message.
                foreach (ChatData chatData in messageBuffer.GetConsumingEnumerable(cts.Token))
                {
                    try
                    {
                        Speak(chatData);
                    }
                    catch (Exception ex) when (!cts.IsCancellationRequested)
                    {
                        // Skipping a message ends up here too. One failed message must not stop the ones after it.
                        Debug.WriteLine(ex);
                    }
                }
            }
            catch (Exception ex) when (cts.IsCancellationRequested)
            {
                Debug.WriteLine("Speech thread stopped: " + ex.Message);
            }
        }

        private void Speak(ChatData chatData)
        {
            Settings settings = settingsManager.settings;
            string spokenString;
            string userName;
            string voiceName;

            lock (dataLock)
            {
                if (!ShouldSpeak(chatData, settings)) return;

                ChatUser? user = users.Find(chatData.user_name, chatData.origin);
                if (user is { ignored: true }) return;

                userName = user?.alias ?? chatData.user_name;
                voiceName = user?.voiceName ?? "";
                spokenString = substitutionWords.Apply(
                    chatData.message,
                    settings.settingDictionary["substituteEnabled"],
                    settings.settingDictionary["substituteRegexEnabled"]);
            }

            // only say who said it if it is not the same user as last time
            if (previousUserName != userName && settings.settingDictionary["speakUserNameEnabled"])
            {
                spokenString = $"{userName} {settings.saidString} {spokenString}";
            }

            // Done for every message so that it follows when another default device is chosen in Windows.
            synth.SetOutputToDefaultAudioDevice();
            SelectVoice(voiceName, chatData.user_name);
            synth.Volume = Math.Clamp(settings.volume, 0, 100);
            synth.Speak(spokenString);

            previousUserName = userName;
        }

        private bool ShouldSpeak(ChatData chatData, Settings settings)
        {
            if (string.IsNullOrWhiteSpace(chatData.message) || chatData.message[0] == '!') return false;

            string levelSetting = chatData.user_level switch
            {
                Commands.UserLevel.ADMIN => "adminSpeaks",
                Commands.UserLevel.STREAMER => "broadcasterSpeaks",
                Commands.UserLevel.MOD => "modSpeaks",
                Commands.UserLevel.VIP => "vipSpeaks",
                _ => "userSpeaks"
            };

            return settings.settingDictionary[levelSetting]
                && (!chatData.is_subscriber || settings.settingDictionary["subscriberSpeaks"])
                && !ignoredWords.ContainsIgnoredWord(chatData.message);
        }

        /// <summary>
        /// Selects the voice the user chose. If they did not choose one, or it is no longer installed,
        /// they get one based on their name, so that it is always the same.
        /// </summary>
        private void SelectVoice(string voiceName, string userName)
        {
            List<string> available = voices.Value.Where(voice => voice.Enabled).Select(voice => voice.VoiceInfo.Name).ToList();
            if (available.Count == 0) return;

            if (!available.Contains(voiceName))
            {
                voiceName = available[(int)(userName.ToLowerInvariant().GetIntFromString() % (uint)available.Count)];
            }

            synth.SelectVoice(voiceName);
        }

        private void CheckForChatCommands(ChatData chatData)
        {
            string[] words = SplitWords(chatData);
            if (words.Length == 0) return;

            Action<ChatData>? command = commands.Find(words[0], chatData.user_level);
            if (command == null) return;

            try
            {
                lock (dataLock) command(chatData);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }

        // Two spaces in a row must not produce an empty word.
        private static string[] SplitWords(ChatData chatData)
        {
            return chatData.message.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        }

        // Twitch puts an @ in front of a name when it completes it.
        private static string UserNameFrom(string word) => word.TrimStart('@');

        private void OutputMessage(ChatData chatData, string message)
        {
            if (chatData.origin == ChatData.Twitch)
            {
                twitch_bot.SendMessage(chatData.channel, message);
            }
            else if (chatData.origin == ChatData.Kick)
            {
                kick_bot ??= new KickBot(this, settingsManager.settings);
                kick_bot.SendMessage(chatData.channel, message);
            }
        }

        // The chat commands.

        public void CloseTTS(ChatData chatData) => CloseRequested?.Invoke();

        public void SetRegex(ChatData chatData)
        {
            string[] wordList = SplitWords(chatData);
            if (wordList.Length < 3)
            {
                OutputMessage(chatData, "Please enter the command in the form : !regex pattern substitute");
                return;
            }

            // typical input in the form of !regex \b8=*D\b|\b8-*D\b wub
            string pattern = wordList[1];
            string wordToSubstitute = string.Join(" ", wordList.Skip(2));

            if (!substitutionWords.AddRegularExpressionSubPair(pattern, wordToSubstitute))
            {
                OutputMessage(chatData, $"{pattern} is not a valid regex pattern.");
                return;
            }

            substitutionWords.Save();
            OutputMessage(chatData, $"{pattern} regex pattern will be substituted with {wordToSubstitute} in text to speech.");
        }

        public void RemoveRegex(ChatData chatData)
        {
            string[] wordList = SplitWords(chatData);
            if (wordList.Length < 2)
            {
                OutputMessage(chatData, "Please enter word to remove in the form of !removeregex word.");
                return;
            }

            string pattern = wordList[1];
            if (!substitutionWords.RemoveRegularExpressionSubPair(pattern))
            {
                OutputMessage(chatData, $"Could not remove {pattern} pattern from the regex substitution list.");
                return;
            }

            substitutionWords.Save();
            OutputMessage(chatData, $"{pattern} pattern has been removed from the word regex substitution list.");
        }

        public void SetSubstituteWord(ChatData chatData)
        {
            string[] wordList = SplitWords(chatData);
            if (wordList.Length < 3)
            {
                OutputMessage(chatData, "Please enter the command in the form : !substitute word substitute");
                return;
            }

            // typical input in the form of !substitute <3 wub
            string word = wordList[1];
            string wordToSubstitute = string.Join(" ", wordList.Skip(2));

            substitutionWords.AddWordPair(word, wordToSubstitute);
            substitutionWords.Save();
            OutputMessage(chatData, $"{word} will be substituted with {wordToSubstitute} in text to speech.");
        }

        public void RemoveSubstitute(ChatData chatData)
        {
            string[] wordList = SplitWords(chatData);
            if (wordList.Length < 2)
            {
                OutputMessage(chatData, "Please enter word to remove in the form of !removesubstitute word.");
                return;
            }

            string word = wordList[1];
            if (!substitutionWords.RemoveWord(word))
            {
                OutputMessage(chatData, $"Could not remove {word} from the word substitution list.");
                return;
            }

            substitutionWords.Save();
            OutputMessage(chatData, $"{word} has been removed from the word substitution list.");
        }

        public void SetIgnoreWord(ChatData chatData)
        {
            string[] wordList = SplitWords(chatData);
            if (wordList.Length < 2) return;

            ignoredWords.AddWord(wordList[1]);
            ignoredWords.Save();
            OutputMessage(chatData, $"messages containing {wordList[1]} will be ignored.");
        }

        public void SetUnignoreWord(ChatData chatData)
        {
            string[] wordList = SplitWords(chatData);
            if (wordList.Length < 2) return;

            ignoredWords.RemoveWord(wordList[1]);
            ignoredWords.Save();
            OutputMessage(chatData, $"messages containing {wordList[1]} will not be ignored.");
        }

        public void DisplayBlackList(ChatData chatData)
        {
            OutputMessage(chatData, $"Ignored Users : {string.Join(",", users.IgnoredUsers.Select(user => user.name))}.");
        }

        public void SetIgnore(ChatData chatData) => SetIgnored(chatData, true);

        public void SetUnignore(ChatData chatData) => SetIgnored(chatData, false);

        private void SetIgnored(ChatData chatData, bool ignored)
        {
            string[] wordList = SplitWords(chatData);
            if (wordList.Length < 2) return;

            ChatUser user = users.GetOrAdd(UserNameFrom(wordList[1]), chatData.origin);
            user.ignored = ignored;
            users.Save();
            OutputMessage(chatData, $"{user.name} will {(ignored ? "" : "not ")}be ignored.");
        }

        public void SetAlias(ChatData chatData)
        {
            string[] wordList = SplitWords(chatData);
            if (wordList.Length < 2) return;

            ChangeAlias(chatData, chatData.user_name, string.Join(" ", wordList.Skip(1)));
        }

        public void SetUserAlias(ChatData chatData)
        {
            string[] wordList = SplitWords(chatData);
            if (wordList.Length < 3)
            {
                OutputMessage(chatData, "Correct usage in the form !useralias user_name alias");
                return;
            }

            ChangeAlias(chatData, UserNameFrom(wordList[1]), string.Join(" ", wordList.Skip(2)));
        }

        private void ChangeAlias(ChatData chatData, string userName, string requestedAlias)
        {
            string alias = notAllowedInAlias.Replace(requestedAlias, "").Trim();
            if (alias.Length == 0)
            {
                OutputMessage(chatData, "The alias has no letters that can be used.");
                return;
            }

            users.GetOrAdd(userName, chatData.origin).alias = alias;
            users.Save();
            OutputMessage(chatData, $"{userName}'s alias has been set to {alias}");
        }

        public void SetVoice(ChatData chatData)
        {
            string[] wordList = SplitWords(chatData);
            if (wordList.Length < 2) return;

            ChatUser? user = ChangeVoice(chatData, chatData.user_name, wordList[1]);
            if (user != null) OutputMessage(chatData, $"{user.name} has selected voice : {user.voiceName}");
        }

        public void SetUserVoice(ChatData chatData)
        {
            string[] wordList = SplitWords(chatData);
            if (wordList.Length < 3)
            {
                OutputMessage(chatData, "Correct usage in the form of !uservoice [UserName] [VoiceNumber]");
                return;
            }

            ChatUser? user = ChangeVoice(chatData, UserNameFrom(wordList[1]), wordList[2]);
            if (user != null) OutputMessage(chatData, $"{user.name} voice has been set to voice : {user.voiceName}");
        }

        private ChatUser? ChangeVoice(ChatData chatData, string userName, string voiceNumberString)
        {
            if (!int.TryParse(voiceNumberString, out int voiceNumber) || voiceNumber < 0 || voiceNumber >= voices.Value.Count)
            {
                OutputMessage(chatData, $"{voiceNumberString} is not a valid voice number.");
                return null;
            }

            ChatUser user = users.GetOrAdd(userName, chatData.origin);
            user.voiceNumber = voiceNumber;
            user.voiceName = voices.Value[voiceNumber].VoiceInfo.Name;
            users.Save();
            return user;
        }

        public void DisplayAvailableVoices(ChatData chatData)
        {
            IEnumerable<string> descriptions = voices.Value.Select((voice, index) =>
                $" {index}. {ShortVoiceName(voice.VoiceInfo.Name)} ({CountryOf(voice.VoiceInfo)}) ");

            OutputMessage(chatData, "Available Voices : " + string.Concat(descriptions));
        }

        private static string ShortVoiceName(string name)
        {
            return name.Replace("Microsoft ", "").Replace("Desktop", "").Replace("Mobile", "").Replace("-", "").Replace("(Canada)", "");
        }

        private static string CountryOf(VoiceInfo voice)
        {
            // "US" from "en-US"
            string culture = voice.Culture?.Name ?? "";
            return culture.Length >= 5 ? culture.Substring(3, 2) : "  ";
        }
    }
}
