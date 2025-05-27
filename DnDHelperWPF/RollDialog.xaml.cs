using System;
using System.Windows;
using System.Windows.Controls;
using DnDHelperLib;

namespace DnDHelperWPF
{
    public partial class RollDialog : Window
    {
        private Character character;

        public RollDialog(Character character)
        {
            InitializeComponent();
            this.character = character;
            DiceRadio.IsChecked = true;
        }

        private void Radio_Checked(object sender, RoutedEventArgs e)
        {
            DicePanel.Visibility = DiceRadio.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
            SkillPanel.Visibility = SkillRadio.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        }

        private void DiceButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Content is string dieLabel)
            {
                int max = dieLabel switch
                {
                    "D4" => 4,
                    "D6" => 6,
                    "D8" => 8,
                    "D10" => 10,
                    "D12" => 12,
                    "D20" => 20,
                    "D100" => 100,
                    "Coin" => 2,
                    
                    _ => 20
                };
                int result = Random.Shared.Next(1, max + 1);
                if (dieLabel!="Coin")
                    MessageBox.Show($"You rolled a {result} on a {dieLabel}.", "Result");
                else
                {
                    switch (result)
                    {
                        case 1:
                            MessageBox.Show($"Heads!");
                            break;
                        case 2:
                            MessageBox.Show($"Tails!");
                            break;
                    }
                }
            }
            this.Close();
        }

        private void SkillButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && int.TryParse(btn.Tag.ToString(), out int statID))
            {
                int result = character.SkillCheck(statID);
                string statName = btn.Content.ToString();
                MessageBox.Show($"{statName} skill check result: {result}", "Skill Check");
            }
            this.Close();
        }
    }
}