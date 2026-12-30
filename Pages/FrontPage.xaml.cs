using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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

            connectButtonTwitch.Content = "Connect";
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

            // Both can take seconds. On another thread, so that the window keeps responding.
            if (twitchBot.IsConnected)
            {
                await Task.Run(() => twitchBot.Disconnect("Disconnecting TTS TwitchBot."));
                connectButtonTwitch.Content = "Connect";
            }
            else
            {
                bool success = await Task.Run(twitchBot.Connect);
                connectButtonTwitch.Content = success ? "Disconnect" : "Connect";
            }

            isConnecting = false;
        }

        private void volumeSliderLoaded(object sender, RoutedEventArgs e)
        {
            volumeSlider.Value = settingsManager.settings.volume;
        }
    }
}
