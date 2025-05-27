using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DnDHelperLib;

namespace DnDHelperWPF
{
    public partial class StatIncreaseDialog : Window
    {
        public string SelectedStat { get; private set; }

        public StatIncreaseDialog(Character character)
        {
            InitializeComponent();

            AddStatButton("Strength", character.Strength);
            AddStatButton("Dexterity", character.Dexterity);
            AddStatButton("Constitution", character.Constitution);
            AddStatButton("Intelligence", character.Intelligence);
            AddStatButton("Wisdom", character.Wisdom);
            AddStatButton("Charisma", character.Charisma);

            if (ButtonPanel.Children.Count == 0)
            {
                DialogResult = false;
                Close();
            }
        }

        private void AddStatButton(string statName, int statValue)
        {
            if (statValue < 20)
            {
                var button = new Button
                {
                    Content = statName,
                    Width = 120,
                    Height = 40,
                    Margin = new Thickness(5),
                    Background = new SolidColorBrush(Color.FromRgb(51, 51, 51)),
                    Foreground = Brushes.White,
                };
                button.Click += (s, e) =>
                {
                    SelectedStat = statName;
                    DialogResult = true;
                    Close();
                };
                ButtonPanel.Children.Add(button);
            }
        }
    }
}