using KickLib.Api.Unofficial;
using KickLib.Api.Unofficial.Interfaces;
using KickLib.Api.Unofficial.Models;
using KickLib.Api.Unofficial.Models.Response.v1.Channels;
using KickLib.Client;
using KickLib.Client.Interfaces;
using KickLib.Client.Models.Args;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace TTSBot
{
    /// <summary>
    /// The connection to Kick chat. The user interface for it is currently switched off, so
    /// nothing creates this at startup.
    /// </summary>
    public class KickBot
    {
        private readonly IUnofficialKickApi kickApi = new KickUnofficialApi();
        private readonly IKickClient client = new KickClient();
        private readonly TextToSpeech text_to_speech;
        private readonly Settings settings;
        private ChannelResponse? channelInfo;

        public KickBot(TextToSpeech text_to_speech, Settings settings)
        {
            this.text_to_speech = text_to_speech;
            this.settings = settings;
            client.OnMessage += Client_OnMessageReceived;
            client.OnConnected += Client_OnConnected;
        }

        public async Task Connect()
        {
            try
            {
                channelInfo = await kickApi.Channels.GetChannelInfoAsync(settings.kickChannelUserName);
                if (channelInfo?.Chatroom == null) return;

                var authSettings = new AuthenticationSettings(settings.kickChannelUserName, settings.KickPassword)
                {
                    TwoFactorAuthCode = settings.Kick2FAToken
                };

                await kickApi.AuthenticateAsync(authSettings);
                await client.ListenToChatRoomAsync(channelInfo.Chatroom.Id);
                await client.ConnectAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }

        public async void SendMessage(string channelid, string message)
        {
            try
            {
                await kickApi.Messages.SendMessageAsync(int.Parse(channelid), message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }

        private void Client_OnMessageReceived(object? sender, ChatMessageEventArgs e)
        {
            text_to_speech.Receive(new ChatData(e, settings));
        }

        private void Client_OnConnected(object? sender, EventArgs e)
        {
            if (channelInfo?.Chatroom != null) SendMessage(channelInfo.Chatroom.Id.ToString(), "TTS Connected.");
        }
    }
}
