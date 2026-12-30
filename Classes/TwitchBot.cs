using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using TwitchLib.Client;
using TwitchLib.Client.Events;
using TwitchLib.Client.Models;
using TwitchLib.Communication.Clients;
using TwitchLib.Communication.Models;

namespace TTSBot
{
    /// <summary>The connection to Twitch chat.</summary>
    public class TwitchBot
    {
        private const int maxMessageLength = 500; // Twitch does not accept anything longer.

        private readonly TextToSpeech text_to_speech;
        private readonly Settings settings;

        // Both exist only while connected (or while connecting).
        private WebSocketClient? socket;
        private TwitchClient? client;

        public TwitchBot(TextToSpeech textToSpeech, Settings settings)
        {
            text_to_speech = textToSpeech;
            this.settings = settings;
        }

        public bool IsConnected => client?.IsConnected ?? false;

        /// <summary>Connects with the current settings. This can take a while, so do not call it on the UI thread.</summary>
        public bool Connect()
        {
            Release();

            try
            {
                socket = new WebSocketClient(new ClientOptions
                {
                    MessagesAllowedInPeriod = 750,
                    ThrottlingPeriod = TimeSpan.FromSeconds(30)
                });

                client = new TwitchClient(socket);
                client.Initialize(new ConnectionCredentials(settings.botName, settings.BotOAuthKey), ChannelName);
                client.OnJoinedChannel += Client_OnJoinedChannel;
                client.OnMessageReceived += Client_OnMessageReceived;

                if (client.Connect()) return true;
            }
            catch (Exception ex)
            {
                // for example no internet connection, or an empty bot name in the settings
                Debug.WriteLine(ex);
            }

            Release();
            return false;
        }

        /// <summary>Says goodbye in the chat, if that is enabled, and disconnects.</summary>
        public void Disconnect(string farewell)
        {
            if (IsConnected && settings.settingDictionary["displayDisconnectionMessage"])
            {
                SendMessage(ChannelName, farewell);
                // Closing throws away what has not been sent yet, so give the message a moment to leave.
                for (int i = 0; i < 20 && socket?.SendQueueLength > 0; i++) Thread.Sleep(50);
                Thread.Sleep(100);
            }

            Release();
        }

        public void SendMessage(string channel, string message)
        {
            if (message.Length > maxMessageLength) message = message.Substring(0, maxMessageLength);

            try
            {
                client?.SendMessage(channel, message);
            }
            catch (Exception ex)
            {
                // for example when the channel has not been joined yet
                Debug.WriteLine(ex);
            }
        }

        // Twitch channel names are lower case, and the library does not find the channel otherwise.
        private string ChannelName => settings.defaultJoinChannel.Trim().TrimStart('#').ToLowerInvariant();

        /// <summary>
        /// Closes the connection for good. Without this the library keeps checking the state of the old
        /// connection five times per second for as long as the program runs.
        /// </summary>
        private void Release()
        {
            if (client != null)
            {
                client.OnJoinedChannel -= Client_OnJoinedChannel;
                client.OnMessageReceived -= Client_OnMessageReceived;
                client = null;
            }

            WebSocketClient? oldSocket = socket;
            socket = null;
            if (oldSocket == null) return;

            // Takes at least half a second.
            Task.Run(() =>
            {
                try { oldSocket.Dispose(); }
                catch (Exception ex) { Debug.WriteLine(ex); }
            });
        }

        private void Client_OnJoinedChannel(object? sender, OnJoinedChannelArgs e)
        {
            if (!settings.settingDictionary["displayConnectionMessage"]) return;

            string name = settings.twitchAdminUserName.Length > 0 ? settings.twitchAdminUserName : e.Channel;
            SendMessage(e.Channel, $"{char.ToUpper(name[0])}{name.Substring(1)}'s TTSBot Has Connected to This Channel!");
        }

        private void Client_OnMessageReceived(object? sender, OnMessageReceivedArgs e)
        {
            text_to_speech.Receive(new ChatData(e, settings));
        }
    }
}
