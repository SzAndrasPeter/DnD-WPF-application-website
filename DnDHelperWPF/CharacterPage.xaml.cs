using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace DnDHelperWPF
{

    public partial class CharacterPage : Window
    {
        public CharacterPage()
        {
            InitializeComponent();
        }
        private void DamageButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new NumberInputDialog("Enter damage amount:");
            if (dialog.ShowDialog() == true)
            {
                int damage = dialog.EnteredNumber;
            }
        }

        private void HealButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new NumberInputDialog("Enter healing amount:");
            if (dialog.ShowDialog() == true)
            {
                int heal = dialog.EnteredNumber;
            }
        }

        private void AddXPButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new NumberInputDialog("Enter XP to add:");
            if (dialog.ShowDialog() == true)
            {
                int xp = dialog.EnteredNumber;
            }
        }
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {

        }
        private void MainMenuButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow characterWindow = new MainWindow();
            characterWindow.Show();
            this.Close();
        }
        private void RollButton_Click(object sender, RoutedEventArgs e)
        {

        }
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }

    public class NumberInputDialog : Window
    {
        public int EnteredNumber { get; private set; }

        public NumberInputDialog(string prompt)
        {
            Width = 300;
            Height = 150;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Title = "Input";

            var stack = new StackPanel { Margin = new Thickness(10) };

            stack.Children.Add(new TextBlock { Text = prompt, Margin = new Thickness(0, 0, 0, 10) });

            var textBox = new TextBox();
            stack.Children.Add(textBox);

            var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 10, 0, 0) };

            var okButton = new Button { Content = "OK", Width = 80, Margin = new Thickness(0, 0, 5, 0) };
            okButton.Click += (s, e) =>
            {
                if (int.TryParse(textBox.Text, out int number))
                {
                    EnteredNumber = number;
                    DialogResult = true;
                }
            };

            var cancelButton = new Button { Content = "Cancel", Width = 80 };
            cancelButton.Click += (s, e) => DialogResult = false;

            buttonPanel.Children.Add(okButton);
            buttonPanel.Children.Add(cancelButton);
            stack.Children.Add(buttonPanel);

            Content = stack;
        }
    }
}

