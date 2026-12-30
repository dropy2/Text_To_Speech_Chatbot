using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Shapes;
using TTSBot;

namespace WpfApp1.Pages
{
    /// <summary>
    /// Interaction logic for FrontPage.xaml
    /// </summary>
    public partial class FrontPage : Page
    {
        private readonly SettingsManager settingsManager;
        private readonly TwitchBot twitchBot;

        private bool dragStarted = false;
        private bool isConnecting = false;

        public FrontPage(SettingsManager settingsManager, TwitchBot twitchBot)
        {
            this.settingsManager = settingsManager;
            this.twitchBot = twitchBot;

            InitializeComponent();
        }

        // Also runs when coming back from the Settings page, where the keys may have been changed.
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Settings settings = settingsManager.settings;
            pauseKeyText.Text = ((Key)settings.pauseKey).ToString();
            skipKeyText.Text = ((Key)settings.skipKey).ToString();
            skipAllKeyText.Text = ((Key)settings.skipAllKey).ToString();
        }

        private void Slider_DragCompleted(object sender, DragCompletedEventArgs e)
        {
            SetVolume(((Slider)sender).Value);
            dragStarted = false;
        }

        private void Slider_DragStarted(object sender, DragStartedEventArgs e)
        {
            dragStarted = true;
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!dragStarted) SetVolume(((Slider)sender).Value);
        }

        private void SetVolume(double value)
        {
            int volume = Convert.ToInt32(value);
            if (volume == settingsManager.settings.volume) return;

            settingsManager.settings.volume = volume;
            settingsManager.Save();
        }

        private async void OnClickConnectButton(object sender, RoutedEventArgs e)
        {
            // Another click while it is still busy with the previous one does nothing.
            if (isConnecting) return;
            isConnecting = true;
            connectButtonTwitch.IsEnabled = false;

            // Both can take seconds. On another thread, so that the window keeps responding.
            if (twitchBot.IsConnected)
            {
                ShowStatus("Disconnecting…", "TextMuted");
                await Task.Run(() => twitchBot.Disconnect("Disconnecting TTS TwitchBot."));
                ShowStatus("Not connected", "TextMuted");
            }
            else
            {
                string channel = settingsManager.settings.defaultJoinChannel;
                ShowStatus($"Connecting to {channel}…", "TextMuted");
                bool success = await Task.Run(twitchBot.Connect);
                if (success) ShowStatus($"Connected to {channel}", "Success");
                else ShowStatus("Could not connect. Check the internet connection and the Settings page.", "Danger");
            }

            connectButtonTwitch.Content = twitchBot.IsConnected ? "Disconnect" : "Connect";
            connectButtonTwitch.IsEnabled = true;
            isConnecting = false;
        }

        private void ShowStatus(string text, string colour)
        {
            connectionStatusText.Text = text;
            connectionIndicator.SetResourceReference(Shape.FillProperty, colour);
        }

        private void volumeSliderLoaded(object sender, RoutedEventArgs e)
        {
            volumeSlider.Value = settingsManager.settings.volume;
        }
    }
}
