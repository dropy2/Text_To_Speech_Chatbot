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

            int row = 0;
            foreach (Commands command in commands.All)
            {
                AddRow(command, row++);
            }
        }

        private void AddRow(Commands command, int row)
        {
            Label usageLabel = CreateLabel(UsageOf(command));

            TextBox commandTextBox = new()
            {
                Text = command.ttsComparisonCommand,
                Foreground = Brushes.Red
            };
            commandTextBox.TextChanged += (sender, e) =>
            {
                command.ttsComparisonCommand = commandTextBox.Text;
                usageLabel.Content = UsageOf(command);
                commands.Save();
            };

            ComboBox privilegeComboBox = new();
            foreach (string privilegeName in privilegeNames)
            {
                privilegeComboBox.Items.Add(new TextBlock { Foreground = Brushes.Blue, Text = privilegeName });
            }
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

            AddCell(commandColumn, row, commandTextBox);
            AddCell(usageColumn, row, usageLabel);
            AddCell(descriptionColumn, row, CreateLabel(command.description));
            AddCell(privilegeColumn, row, privilegeComboBox);
            AddCell(enabledColumn, row, enabledCheckBox);
        }

        private static string UsageOf(Commands command) => string.Format(command.usage, command.ttsComparisonCommand);

        private static Label CreateLabel(string text)
        {
            return new Label { Content = text, Foreground = Brushes.Blue, HorizontalAlignment = HorizontalAlignment.Center };
        }

        private static void AddCell(Grid column, int row, UIElement element)
        {
            column.RowDefinitions.Add(new RowDefinition());
            Grid.SetRow(element, row);
            column.Children.Add(element);
        }
    }
}
