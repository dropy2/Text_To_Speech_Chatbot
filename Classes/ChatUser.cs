using System;

namespace TTSBot;

[Serializable]
public class ChatUser
{
    public string name { get; set; }
    public string alias { get; set; }
    public int voiceNumber { get; set; }
    public string voiceName { get; set; }
    public float voiceRate { get; set; }
    public bool ignored { get; set; }
    public string origin { get; set; }

    // The nulls are for files written by older versions, which may lack some of the values.
    public ChatUser(string? name, string? alias = null, int voiceNumber = 0, string? voiceName = "", float voiceRate = 200.0f, bool ignored = false, string? origin = "")
    {
        this.name = (name ?? "").ToLowerInvariant();
        // set alias to name if not present
        this.alias = alias ?? name ?? "";
        this.voiceNumber = voiceNumber;
        this.voiceName = voiceName ?? "";
        this.voiceRate = voiceRate;
        this.ignored = ignored;
        this.origin = origin ?? "";
    }
}
