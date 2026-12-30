using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TTSBot;

namespace WpfApp1.Pages
{
    /// <summary>
    /// Interaction logic for SettingsPage.xaml
    /// </summary>
    public partial class SettingsPage : Page
    {
        private readonly SettingsManager settingsManager;

        private Settings Settings => settingsManager.settings;

        public SettingsPage(SettingsManager settingsManager)
        {
            this.settingsManager = settingsManager;

            InitializeComponent();

            Loaded += LoadValues;

            var checkboxes = new Dictionary<MyCheckBox, string>
            {
                [adminCheckbox] = "adminSpeaks",
                [streamerCheckbox] = "broadcasterSpeaks",
                [moderatorCheckbox] = "modSpeaks",
                [vipCheckbox] = "vipSpeaks",
                [usersCheckbox] = "userSpeaks",
                [subscribersCheckbox] = "subscriberSpeaks",
                [substituteCheckbox] = "substituteEnabled",
                [substituteRegexCheckbox] = "substituteRegexEnabled",
                [displayConnectionMessageCheckbox] = "displayConnectionMessage",
                [displayDisconnectionMessageCheckbox] = "displayDisconnectionMessage",
                [speakUserNameCheckbox] = "speakUserNameEnabled",
            };

            foreach (var (checkbox, settingName) in checkboxes)
            {
                checkbox.name = settingName;
                checkbox.IsChecked = Settings.settingDictionary[settingName];
                checkbox.Click += OnCheckBoxSettingsChanged;
            }

            foreach (var (_, name) in Themes.All) themeComboBox.Items.Add(name);
            themeComboBox.SelectedIndex = Themes.All.ToList().FindIndex(theme => theme.file == Settings.theme);

            // initialize all the hotkeys to the saved values.
            pauseKeyTextBox.Text = ((Key)Settings.pauseKey).ToString();
            skipKeyTextBox.Text = ((Key)Settings.skipKey).ToString();
            skipAllKeyTextBox.Text = ((Key)Settings.skipAllKey).ToString();
        }

        private void LoadValues(object sender, RoutedEventArgs e)
        {
            botTwitchUserNameTextBox.Text = Settings.botName;
            botTwitchOAuthKey.Password = Settings.BotOAuthKey;
            channelNameTextBox.Text = Settings.defaultJoinChannel;
            adminUserNameTextBox.Text = Settings.twitchAdminUserName;
            saidStringTextBox.Text = Settings.saidString;
        }

        private void OnCheckBoxSettingsChanged(object sender, RoutedEventArgs e)
        {
            var checkbox = (MyCheckBox)sender;
            Settings.settingDictionary[checkbox.name] = checkbox.IsChecked == true;
            settingsManager.Save();
        }

        private void TextBoxLostFocus(object sender, RoutedEventArgs e)
        {
            Settings.botName = botTwitchUserNameTextBox.Text.Trim();
            Settings.defaultJoinChannel = channelNameTextBox.Text.Trim();
            Settings.twitchAdminUserName = adminUserNameTextBox.Text.Trim();

            string key = botTwitchOAuthKey.Password.Trim();
            if (key.Length > 0) Settings.BotOAuthKey = key;

            settingsManager.Save();
        }

        private void PauseKeySelectionKeyDown(object sender, KeyEventArgs e)
        {
            Settings.pauseKey = (int)ChooseKey(pauseKeyTextBox, e);
        }

        private void SkipKeySelectionKeyDown(object sender, KeyEventArgs e)
        {
            Settings.skipKey = (int)ChooseKey(skipKeyTextBox, e);
        }

        private void SkipAllKeySelectionKeyDown(object sender, KeyEventArgs e)
        {
            Settings.skipAllKey = (int)ChooseKey(skipAllKeyTextBox, e);
        }

        /// <summary>Shows the key that was pressed in the box and saves it.</summary>
        private Key ChooseKey(TextBox textBox, KeyEventArgs e)
        {
            // With Alt held down the actual key is in SystemKey.
            Key key = e.Key == Key.System ? e.SystemKey : e.Key;
            e.Handled = true;
            textBox.Text = key.ToString();
            // Saved by the caller first.
            Dispatcher.BeginInvoke(() => settingsManager.Save());
            return key;
        }

        private void ThemeChanged(object sender, SelectionChangedEventArgs e)
        {
            if (themeComboBox.SelectedIndex < 0) return;

            string file = Themes.All[themeComboBox.SelectedIndex].file;
            if (file == Settings.theme) return;

            Settings.theme = Themes.Apply(file);
            settingsManager.Save();
        }

        private void saidStringTextBoxLostFocus(object sender, RoutedEventArgs e)
        {
            Settings.saidString = saidStringTextBox.Text.Trim();
            settingsManager.Save();
        }
    }
}
