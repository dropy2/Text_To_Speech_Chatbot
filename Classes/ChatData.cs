using KickLib.Client.Models.Args;
using KickLib.Client.Models.Events.Chatroom;
using System;
using System.Collections.Generic;
using TwitchLib.Client.Events;
using TwitchLib.Client.Models;

namespace TTSBot;

/// <summary>A chat message in the same form for every platform.</summary>
public class ChatData
{
    public const string Twitch = "TWITCH";
    public const string Kick = "KICK";

    public string user_name { get; }
    public string message { get; }
    public string channel { get; }
    public string origin { get; }
    public bool is_subscriber { get; }
    public Commands.UserLevel user_level { get; }

    public ChatData(OnMessageReceivedArgs e, Settings settings)
    {
        ChatMessage chatMessage = e.ChatMessage;

        user_name = chatMessage.Username;
        channel = chatMessage.Channel;
        message = chatMessage.Message ?? "";
        origin = Twitch;
        is_subscriber = chatMessage.IsSubscriber;

        user_level =
            IsSameName(user_name, settings.twitchAdminUserName) ? Commands.UserLevel.ADMIN
            : chatMessage.IsBroadcaster ? Commands.UserLevel.STREAMER
            : chatMessage.IsModerator ? Commands.UserLevel.MOD
            : chatMessage.IsVip ? Commands.UserLevel.VIP
            : Commands.UserLevel.USER;
    }

    public ChatData(ChatMessageEventArgs e, Settings settings)
    {
        user_name = e.Data.Sender.Username;
        channel = e.Data.ChatroomId.ToString();
        message = e.Data.Content ?? "";
        origin = Kick;

        foreach (Badge badge in e.Data.Sender.Identity?.Badges ?? (ICollection<Badge>)Array.Empty<Badge>())
        {
            if (badge.Type == BadgeType.Subscriber) is_subscriber = true;

            Commands.UserLevel badgeLevel =
                badge.Type == BadgeType.Broadcaster ? Commands.UserLevel.STREAMER
                : badge.Type == BadgeType.Moderator ? Commands.UserLevel.MOD
                : badge.Type == BadgeType.Vip ? Commands.UserLevel.VIP
                : Commands.UserLevel.USER;

            if (badgeLevel > user_level) user_level = badgeLevel;
        }

        if (IsSameName(user_name, settings.kickChannelAdminUserName)) user_level = Commands.UserLevel.ADMIN;
    }

    private static bool IsSameName(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
}
