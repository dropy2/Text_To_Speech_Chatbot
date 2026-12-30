using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace WpfApp1
{
    /// <summary>The colour themes in the Themes folder, and switching between them while the program runs.</summary>
    public static class Themes
    {
        public const string Default = "TwitchPurple";

        /// <summary>File name (without .xaml) and the name shown in Settings.</summary>
        public static readonly IReadOnlyList<(string file, string name)> All = new[]
        {
            ("TwitchPurple", "Twitch Purple (default)"),
            ("Midnight", "Midnight"),
            ("CleanLight", "Clean Light"),
            ("Graphite", "Graphite"),
            ("Neon", "Neon"),
            ("WW2", "WW2 Field Manual"),
        };

        /// <summary>
        /// Replaces the colours of the whole program. Everything that uses them updates straight away.
        /// An unknown name, for example from an edited settings file, gives the default theme.
        /// </summary>
        public static string Apply(string? file)
        {
            if (!All.Any(theme => theme.file == file)) file = Default;

            Application.Current.Resources.MergedDictionaries[0] = new ResourceDictionary
            {
                Source = new Uri($"pack://application:,,,/Themes/{file}.xaml")
            };

            return file!;
        }
    }
}
