namespace TTSBot;

public class SettingsManager
{
    private readonly string userSettingsPath = DataFile.PathOf("userSettings.json");

    public Settings settings;

    public SettingsManager()
    {
        // use the defaults if there are no saved settings
        Settings? saved = DataFile.Load<Settings>(userSettingsPath);
        settings = saved ?? new Settings();
        if (saved == null) Save();
    }

    public bool Save() => DataFile.Save(userSettingsPath, settings);
}
