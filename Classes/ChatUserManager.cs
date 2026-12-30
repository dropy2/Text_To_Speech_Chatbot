using System.Collections.Generic;
using System.Linq;

namespace TTSBot;

/// <summary>
/// Remembers the alias, voice and ignored state of chat users.
/// The same name on two platforms counts as two users.
/// </summary>
public class ChatUserManager
{
    private readonly string dataPath = DataFile.PathOf("twitchUserData.json");

    private readonly Dictionary<(string name, string origin), ChatUser> users = new();

    public ChatUserManager()
    {
        foreach (ChatUser? user in DataFile.Load<List<ChatUser?>>(dataPath) ?? new())
        {
            if (user != null) users.TryAdd((user.name, user.origin), user);
        }
    }

    public IEnumerable<ChatUser> IgnoredUsers => users.Values.Where(user => user.ignored);

    /// <summary>Returns the stored user, or null if nothing has been saved for them.</summary>
    public ChatUser? Find(string name, string origin)
    {
        return users.GetValueOrDefault((name.ToLowerInvariant(), origin));
    }

    /// <summary>Returns the stored user, and adds them first if they are new.</summary>
    public ChatUser GetOrAdd(string name, string origin)
    {
        ChatUser? user = Find(name, origin);
        if (user == null)
        {
            user = new ChatUser(name, origin: origin);
            users.Add((user.name, user.origin), user);
        }
        return user;
    }

    public bool Save() => DataFile.Save(dataPath, users.Values);
}
