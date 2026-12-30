using DesktopWPFAppLowLevelKeyboardHook;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using TTSBot;
using WpfApp1.Pages;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly SettingsManager settings_manager = new();
        private readonly TextToSpeech tts;
        private readonly LowLevelKeyboardListener _listener = new();

        private readonly FrontPage frontPage;

        // Created when they are first opened.
        private CommandsPage? commandsPage;
        private SettingsPage? settingsPage;
        private AboutPage? aboutPage;

        public MainWindow()
        {
            tts = new TextToSpeech(settings_manager);
            tts.CloseRequested += () => Dispatcher.BeginInvoke(Close);

            InitializeComponent();

            frontPage = new FrontPage(settings_manager, tts.twitch_bot);
            MainFrame.Content = frontPage;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _listener.OnKeyDown += _listener_OnKeyDown;
            _listener.OnKeyUp += _listener_OnKeyUp;
            _listener.HookKeyboard();
        }

        // Every key press in Windows waits for these two methods, so they only hand over the work.

        private void _listener_OnKeyUp(object? sender, KeyPressedArgs e)
        {
            Settings settings = settings_manager.settings;

            if (e.KeyPressed == (Key)settings.skipKey) OnHotkey(() => frontPage.skipIndicator.Fill = Brushes.LightGreen);
            if (e.KeyPressed == (Key)settings.skipAllKey) OnHotkey(() => frontPage.skipAllIndicator.Fill = Brushes.LightGreen);
        }

        private void _listener_OnKeyDown(object? sender, KeyPressedArgs e)
        {
            Settings settings = settings_manager.settings;

            if (e.KeyPressed == (Key)settings.pauseKey)
            {
                OnHotkey(() =>
                {
                    bool? paused = tts.TogglePause();
                    if (paused != null) frontPage.pauseIndicator.Fill = paused.Value ? Brushes.Red : Brushes.LightGreen;
                });
            }
            if (e.KeyPressed == (Key)settings.skipKey)
            {
                OnHotkey(() =>
                {
                    frontPage.skipIndicator.Fill = Brushes.Red;
                    tts.Skip();
                });
            }
            if (e.KeyPressed == (Key)settings.skipAllKey)
            {
                OnHotkey(() =>
                {
                    frontPage.skipAllIndicator.Fill = Brushes.Red;
                    tts.SkipAll();
                });
            }
        }

        private void OnHotkey(Action action)
        {
            Dispatcher.BeginInvoke(() => Try(action));
        }

        private void MouseDownOnCommandsText(object sender, MouseButtonEventArgs e)
        {
            MainFrame.Content = commandsPage ??= new CommandsPage(tts.commands);
        }

        private void MouseDownOnTextToSpeechText(object sender, MouseButtonEventArgs e)
        {
            MainFrame.Content = frontPage;
        }

        private void MouseDownOnSettingsText(object sender, MouseButtonEventArgs e)
        {
            MainFrame.Content = settingsPage ??= new SettingsPage(settings_manager);
        }

        private void MouseDownOnAboutText(object sender, MouseButtonEventArgs e)
        {
            MainFrame.Content = aboutPage ??= new AboutPage();
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            Try(_listener.UnHookKeyboard);
            Try(() => tts.twitch_bot.Disconnect("Closing TTS TwitchBot."));
            Try(tts.Shutdown);
        }

        private static void Try(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }

        private void Menu_MouseEnter(object sender, MouseEventArgs e)
        {
            ((TextBlock)sender).Foreground = Brushes.Red;
        }

        private void Menu_MouseLeave(object sender, MouseEventArgs e)
        {
            ((TextBlock)sender).Foreground = Brushes.White;
        }
    }

    // A check box that remembers which setting it belongs to.
    class MyCheckBox : CheckBox
    {
        public string name = "";
    }
}
