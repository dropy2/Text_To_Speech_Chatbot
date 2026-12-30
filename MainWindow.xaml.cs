using DesktopWPFAppLowLevelKeyboardHook;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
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

            settings_manager.settings.theme = Themes.Apply(settings_manager.settings.theme);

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

            if (e.KeyPressed == (Key)settings.skipKey) OnHotkey(() => SetColour(frontPage.skipIndicator, "Success"));
            if (e.KeyPressed == (Key)settings.skipAllKey) OnHotkey(() => SetColour(frontPage.skipAllIndicator, "Success"));
        }

        private void _listener_OnKeyDown(object? sender, KeyPressedArgs e)
        {
            Settings settings = settings_manager.settings;

            if (e.KeyPressed == (Key)settings.pauseKey)
            {
                OnHotkey(() =>
                {
                    bool? paused = tts.TogglePause();
                    if (paused != null) SetColour(frontPage.pauseIndicator, paused.Value ? "Danger" : "Success");
                });
            }
            if (e.KeyPressed == (Key)settings.skipKey)
            {
                OnHotkey(() =>
                {
                    SetColour(frontPage.skipIndicator, "Danger");
                    tts.Skip();
                });
            }
            if (e.KeyPressed == (Key)settings.skipAllKey)
            {
                OnHotkey(() =>
                {
                    SetColour(frontPage.skipAllIndicator, "Danger");
                    tts.SkipAll();
                });
            }
        }

        // A reference instead of the brush itself, so that it changes along when another theme is chosen.
        private static void SetColour(Shape shape, string themeColour) => shape.SetResourceReference(Shape.FillProperty, themeColour);

        private void OnHotkey(Action action)
        {
            Dispatcher.BeginInvoke(() => Try(action));
        }

        private void ShowPage(Page page, Border menuItem)
        {
            MainFrame.Content = page;
            foreach (Border item in new[] { navHome, navCommands, navSettings, navAbout })
            {
                item.Tag = item == menuItem ? "active" : null;
            }
        }

        private void MouseDownOnCommandsText(object sender, MouseButtonEventArgs e)
        {
            ShowPage(commandsPage ??= new CommandsPage(tts.commands), navCommands);
        }

        private void MouseDownOnTextToSpeechText(object sender, MouseButtonEventArgs e)
        {
            ShowPage(frontPage, navHome);
        }

        private void MouseDownOnSettingsText(object sender, MouseButtonEventArgs e)
        {
            ShowPage(settingsPage ??= new SettingsPage(settings_manager), navSettings);
        }

        private void MouseDownOnAboutText(object sender, MouseButtonEventArgs e)
        {
            ShowPage(aboutPage ??= new AboutPage(), navAbout);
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
    }

    // A check box that remembers which setting it belongs to.
    class MyCheckBox : CheckBox
    {
        public string name = "";
    }
}
