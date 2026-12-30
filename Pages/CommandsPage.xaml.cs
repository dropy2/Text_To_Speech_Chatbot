using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using TTSBot;

namespace WpfApp1.Pages
{
    /// <summary>
    /// Interaction logic for Page1.xaml
    /// </summary>
    public partial class CommandsPage : Page
    {
        // From the highest level to the lowest.
        private static readonly string[] privilegeNames =
        {
            "Admin Only",
            "Streamer + Admin",
            "Mod + Streamer + Admin",
            "VIP + Mod + Streamer + Admin",
            "Everyone"
        };

        private readonly CommandsManager commands;

        public CommandsPage(CommandsManager commands)
        {
            this.commands = commands;

            InitializeComponent();

            int row = 1; // row 0 holds the column titles
            foreach (Commands command in commands.All)
            {
                AddRow(command, row++);
            }
        }

        private void AddRow(Commands command, int row)
        {
            commandsTable.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // A line above each row, and every other row slightly shaded.
            Border background = new() { BorderThickness = new Thickness(0, 1, 0, 0) };
            background.SetResourceReference(Border.BorderBrushProperty, "CardBorder");
            if (row % 2 == 0) background.SetResourceReference(Border.BackgroundProperty, "RowAlt");
            Grid.SetColumnSpan(background, 5);
            AddCell(background, row, 0);

            TextBlock usageText = CreateText(UsageOf(command), "Accent");
            usageText.FontFamily = new FontFamily("Consolas, Courier New");

            TextBox commandTextBox = new() { Text = command.ttsComparisonCommand };
            commandTextBox.TextChanged += (sender, e) =>
            {
                command.ttsComparisonCommand = commandTextBox.Text;
                usageText.Text = UsageOf(command);
                commands.Save();
            };

            ComboBox privilegeComboBox = new() { ItemsSource = privilegeNames };
            privilegeComboBox.SelectedIndex = (int)Commands.UserLevel.ADMIN - (int)command.privilageLevel;
            privilegeComboBox.SelectionChanged += (sender, e) =>
            {
                command.privilageLevel = Commands.UserLevel.ADMIN - privilegeComboBox.SelectedIndex;
                commands.Save();
            };

            CheckBox enabledCheckBox = new()
            {
                IsChecked = command.enabled,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            enabledCheckBox.Click += (sender, e) =>
            {
                command.enabled = enabledCheckBox.IsChecked == true;
                commands.Save();
            };

            AddCell(commandTextBox, row, 0);
            AddCell(usageText, row, 1);
            AddCell(CreateText(command.description, "TextMuted"), row, 2);
            AddCell(privilegeComboBox, row, 3);
            AddCell(enabledCheckBox, row, 4);
        }

        private static string UsageOf(Commands command) => string.Format(command.usage, command.ttsComparisonCommand);

        private static TextBlock CreateText(string text, string colour)
        {
            TextBlock textBlock = new() { Text = text, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
            textBlock.SetResourceReference(TextBlock.ForegroundProperty, colour);
            return textBlock;
        }

        private void AddCell(FrameworkElement element, int row, int column)
        {
            if (element is not Border) element.Margin = new Thickness(14, 8, 14, 8);
            Grid.SetRow(element, row);
            Grid.SetColumn(element, column);
            commandsTable.Children.Add(element);
        }
    }
}
