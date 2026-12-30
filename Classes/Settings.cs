using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Input;

namespace TTSBot;

[System.Serializable]
public class Settings
    {

        private const string passphrase = "Sup3rS3curePass!";
        private const string oAuthKey = "oauth:6lwp9xs2oye948hx2hpv5hilldl68g"; // this is a public value 

        public string botName = "COHopponentBot"; // the bots chat userName
        [JsonPropertyAttribute] private string botOAuthKey = Encrypt(oAuthKey, passphrase); // stored in file as simple encrypted string.
        public string defaultJoinChannel = "xereborn"; // typically the broadcasters twitch channel
        public string twitchAdminUserName = "xereborn"; // incase you want to use the bot on someone elses channel only you will hear the tts.
        public string kickChannelUserName = "Xcom-Reborn";    
        public string kickChannelAdminUserName = "Xcom_Reborn";
        [JsonPropertyAttribute] private string kickPassword = "";// stored in file as simple encrypted string.
        [JsonPropertyAttribute] private string kick2FAToken = "";// stored in file as simple encrypted string.

    // Stores whose text messages the bot will speak.
    public string saidString = "said";

        public Dictionary<string, bool> settingDictionary = new Dictionary<string, bool>
    {
        {"adminSpeaks", true },
        {"broadcasterSpeaks" , true },
        {"modSpeaks" , true },
        {"vipSpeaks" , true },
        {"userSpeaks" , true },
        {"subscriberSpeaks" , true },
        {"substituteEnabled" , true },
        {"substituteRegexEnabled" , true },
        {"displayConnectionMessage" , true },
        {"displayDisconnectionMessage" , true },
        {"speakUserNameEnabled" , true },

    };

        // The colour theme, a file name from the Themes folder.
        public string theme = WpfApp1.Themes.Default;

        //Volume
        public int volume = 100;

        //Keys for speech message stack manipulation
        public int pauseKey = ((int)Key.Add);
        public int skipKey = ((int)Key.Multiply);
        public int skipAllKey = ((int)Key.Divide);

    [JsonIgnore] public string KickPassword { get { return Decrypt(kickPassword, passphrase) ?? ""; } set { kickPassword = Encrypt(value, passphrase); } }
    [JsonIgnore] public string Kick2FAToken { get { return Decrypt(kick2FAToken, passphrase) ?? ""; } set { kick2FAToken = Encrypt(value, passphrase); } }
    [JsonIgnore] public string BotOAuthKey { get { return Decrypt(botOAuthKey, passphrase) ?? oAuthKey; } set { botOAuthKey = Encrypt(value, passphrase); } }

    private static string Encrypt(string plainText, string password)
    {
        if (string.IsNullOrEmpty(plainText)) return "";
        byte[] cipher = ProtectedData.Protect(Encoding.UTF8.GetBytes(plainText), Encoding.UTF8.GetBytes(password), DataProtectionScope.CurrentUser);
        return Convert.ToBase64String(cipher);
    }

    /// <summary>
    /// Returns null if the value cannot be decrypted. Windows only lets the user who saved it do that,
    /// so it happens when the data folder is copied to another computer or user account.
    /// </summary>
    private static string? Decrypt(string cipherText, string password)
    {
        if (string.IsNullOrEmpty(cipherText)) return "";
        try
        {
            byte[] data = ProtectedData.Unprotect(Convert.FromBase64String(cipherText), Encoding.UTF8.GetBytes(password), DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(data);
        }
        catch (Exception ex) when (ex is CryptographicException or FormatException)
        {
            Debug.WriteLine(ex);
            return null;
        }
    }
}
