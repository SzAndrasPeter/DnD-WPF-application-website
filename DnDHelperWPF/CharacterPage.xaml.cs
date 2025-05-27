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
using DnDHelperLib;

namespace DnDHelperWPF
{

    public partial class CharacterPage : Window
    {
        Character character;
        public CharacterPage(Character Char)
        {
            InitializeComponent();
            character = Char;
            name.Text = character.Name;
            race.Text = character.Race;
            _class.Text = character.Class;
            level.Text = $"LVL: {character.Level}";
            alignment.Text = character.getAlignment();
            currHP.Text = $"{character.CurrentHP}";
            maxHP.Text = $"{character.MaxHP}";
            str.Text = $"{character.Strength} ({(character.getModif(character.Strength) > 0 ? "+" : "")}{character.getModif(character.Strength)})";
            dex.Text = $"{character.Dexterity} ({(character.getModif(character.Dexterity) > 0 ? "+" : "")}{character.getModif(character.Dexterity)})";
            con.Text = $"{character.Constitution} ({(character.getModif(character.Constitution) > 0 ? "+" : "")}{character.getModif(character.Constitution)})";
            @int.Text = $"{character.Intelligence} ({(character.getModif(character.Intelligence) > 0 ? "+" : "")}{character.getModif(character.Intelligence)})";
            wis.Text = $"{character.Wisdom} ({(character.getModif(character.Wisdom) > 0 ? "+" : "")}{character.getModif(character.Wisdom)})";
            cha.Text = $"{character.Charisma} ({(character.getModif(character.Charisma) > 0 ? "+" : "")}{character.getModif(character.Charisma)})";
            prof.Text = $"Proficiency bonus: +{character.ProfBonus}";
            progbar.Value = character.Experience;
            progbar.Maximum = getLvlupthreshold(character.Experience);
            xptext.Text = $"{character.Experience}/{getLvlupthreshold(character.Experience)}";
        }
        private void DamageButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new NumberInputDialog("Enter damage amount:");
            if (dialog.ShowDialog() == true)
            {
                character.TakeDmg(dialog.EnteredNumber);
            }
            currHP.Text = $"{character.CurrentHP}";
        }

        private void HealButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new NumberInputDialog("Enter healing amount:");
            if (dialog.ShowDialog() == true)
            {
                character.Heal(dialog.EnteredNumber);
                currHP.Text = $"{character.CurrentHP}";
            }
        }

        private void AddXPButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new NumberInputDialog("Enter XP to add:");
            if (dialog.ShowDialog() == true)
            {
                int templvl = character.Level;
                character.addExp(dialog.EnteredNumber);
                progbar.Value = character.Experience;
                progbar.Maximum = getLvlupthreshold(character.Experience);
                xptext.Text = $"{character.Experience}/{getLvlupthreshold(character.Experience)}";
                level.Text = $"LVL: {character.Level}";
                if (character.Level > templvl && character.Strength < 20 && character.Dexterity < 20 && character.Constitution < 20 && character.Intelligence < 20 && character.Wisdom < 20 && character.Charisma < 20)
                {
                    for (int i = 0; i < 2; i++) // Always show two popups per level-up
                    {
                        var statDialog = new StatIncreaseDialog(character);
                        if (statDialog.ShowDialog() == true)
                        {
                            string selectedStat = statDialog.SelectedStat;
                            switch (selectedStat)
                            {
                                case "Strength": character.Strength++; break;
                                case "Dexterity": character.Dexterity++; break;
                                case "Constitution": character.Constitution++; break;
                                case "Intelligence": character.Intelligence++; break;
                                case "Wisdom": character.Wisdom++; break;
                                case "Charisma": character.Charisma++; break;
                            }
                        }
                    }
                }
                maxHP.Text = $"{character.MaxHP}";
                str.Text = $"{character.Strength} ({(character.getModif(character.Strength) > 0 ? "+" : "")}{character.getModif(character.Strength)})";
                dex.Text = $"{character.Dexterity} ({(character.getModif(character.Dexterity) > 0 ? "+" : "")}{character.getModif(character.Dexterity)})";
                con.Text = $"{character.Constitution} ({(character.getModif(character.Constitution) > 0 ? "+" : "")}{character.getModif(character.Constitution)})";
                @int.Text = $"{character.Intelligence} ({(character.getModif(character.Intelligence) > 0 ? "+" : "")}{character.getModif(character.Intelligence)})";
                wis.Text = $"{character.Wisdom} ({(character.getModif(character.Wisdom) > 0 ? "+" : "")}{character.getModif(character.Wisdom)})";
                cha.Text = $"{character.Charisma} ({(character.getModif(character.Charisma) > 0 ? "+" : "")}{character.getModif(character.Charisma)})";
                prof.Text = $"Proficiency bonus: +{character.ProfBonus}";
            }
        }
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            character.delete();
        }
        private void MainMenuButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow characterWindow = new MainWindow();
            characterWindow.Show();
            this.Close();
        }
        private void RollButton_Click(object sender, RoutedEventArgs e)
        {
            var rollDialog = new RollDialog(character);
            rollDialog.Owner = this;
            rollDialog.ShowDialog();
        }
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            character.save();
        }
        
        private int getLvlupthreshold(int xp) => xp switch
        {
            >= 355000 => 999999,
            >= 305000 => 355000,
            >= 265000 => 305000,
            >= 225000 => 265000,
            >= 195000 => 225000,
            >= 165000 => 195000,
            >= 140000 => 165000,
            >= 120000 => 140000,
            >= 100000 => 120000,
            >= 85000  => 100000,
            >= 64000  => 85000,
            >= 48000  => 64000,
            >= 34000  => 48000,
            >= 23000  => 34000,
            >= 14000  => 23000,
            >= 6500   => 14000,
            >= 2700   => 6500,
            >= 900    => 2700,
            >= 300    => 900,
            _         => 300
        };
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

