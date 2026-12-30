using System;
using System.Collections.Generic;
using System.Linq;

namespace TTSBot;

/// <summary>
/// The chat commands, what each one runs, and the text, privilege and enabled state the user chose for it.
/// </summary>
public class CommandsManager
{
    private readonly string commandFilePath = DataFile.PathOf("commandFile.json");

    private readonly List<(Commands command, Action<ChatData> action)> commands;

    public IEnumerable<Commands> All => commands.Select(item => item.command);

    public CommandsManager(TextToSpeech tts)
    {
        commands = new()
        {
            (new Commands("!closetts", Commands.UserLevel.ADMIN, "!closetts", true, "{0}", "Closes the TTS twitch_bot."), tts.CloseTTS),
            (new Commands("!ignoreword", Commands.UserLevel.STREAMER, "!ignoreword", true, "{0} [word]", "Adds word to be ignored, will not speak the entire user message."), tts.SetIgnoreWord),
            (new Commands("!unignoreword", Commands.UserLevel.STREAMER, "!unignoreword", true, "{0} [word]", "Removes word if it has previously been added to the ignore word list."), tts.SetUnignoreWord),
            (new Commands("!alias", Commands.UserLevel.MOD, "!alias", true, "{0} #", "Gives the chat user name an alternative alias in text to speech."), tts.SetAlias),
            (new Commands("!useralias", Commands.UserLevel.MOD, "!useralias", true, "{0} [userName] #", "Gives another chat user name an alternative alias in text to speech."), tts.SetUserAlias),
            (new Commands("!ignorelist", Commands.UserLevel.MOD, "!ignorelist", true, "{0}", "Displays the userNames currently being ignored in chat."), tts.DisplayBlackList),
            (new Commands("!ignore", Commands.UserLevel.MOD, "!ignore", true, "{0} [userName]", "Mutes the specified user."), tts.SetIgnore),
            (new Commands("!unignore", Commands.UserLevel.MOD, "!unignore", true, "{0} [userName]", "Unmutes the specified user."), tts.SetUnignore),
            (new Commands("!voices", Commands.UserLevel.USER, "!voices", true, "{0}", "Displays the available voices and the number indicies."), tts.DisplayAvailableVoices),
            (new Commands("!voice", Commands.UserLevel.USER, "!voice", true, "{0} #", "Chooses an available voice using the number index."), tts.SetVoice),
            (new Commands("!uservoice", Commands.UserLevel.MOD, "!uservoice", true, "{0} [userName] #", "Chooses an available voice for a specified user using the number index."), tts.SetUserVoice),
            (new Commands("!substitute", Commands.UserLevel.STREAMER, "!substitute", true, "{0} [word] [substitute words]", "Substitutes a word for another word or phrase."), tts.SetSubstituteWord),
            (new Commands("!removesubstitute", Commands.UserLevel.STREAMER, "!removesubstitute", true, "{0} [word]", "Removes a word that was previously being substituted."), tts.RemoveSubstitute),
            (new Commands("!regex", Commands.UserLevel.STREAMER, "!regex", true, "{0} [regex] [substitute words]", "Substitutes a regular expression for another word or phrase."), tts.SetRegex),
            (new Commands("!removeregex", Commands.UserLevel.STREAMER, "!removeregex", true, "{0} [regex]", "Removes a regular expression that was previously being substituted."), tts.RemoveRegex),
        };

        if (!Load()) Save();
    }

    /// <summary>
    /// Finds the enabled command that this user level may run. If two commands were given the same
    /// text, the one with the highest privilege wins.
    /// </summary>
    public Action<ChatData>? Find(string text, Commands.UserLevel userLevel)
    {
        Commands? best = null;
        Action<ChatData>? bestAction = null;

        foreach (var (command, action) in commands)
        {
            if (command.enabled
                && command.ttsComparisonCommand == text
                && command.privilageLevel <= userLevel
                && (best == null || command.privilageLevel > best.privilageLevel))
            {
                best = command;
                bestAction = action;
            }
        }

        return bestAction;
    }

    private bool Load()
    {
        List<Commands?>? saved = DataFile.Load<List<Commands?>>(commandFilePath);
        if (saved == null) return false;

        foreach (Commands? item in saved)
        {
            Commands? command = All.FirstOrDefault(x => x.name == item?.name);
            if (command == null || item == null) continue;

            // Only what the user can change. Usage and description always come from the program.
            command.ttsComparisonCommand = item.ttsComparisonCommand ?? command.name;
            command.enabled = item.enabled;
            if (Enum.IsDefined(item.privilageLevel)) command.privilageLevel = item.privilageLevel;
        }

        return true;
    }

    public bool Save() => DataFile.Save(commandFilePath, All);
}
