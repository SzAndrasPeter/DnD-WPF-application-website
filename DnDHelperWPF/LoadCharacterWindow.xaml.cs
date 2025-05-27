using DnDHelperLib;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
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

    public partial class LoadCharacterWindow : Window
    {

        public LoadCharacterWindow()
        {
            InitializeComponent();
            LoadCharacterList();
        }

        private void LoadCharacterList()
        {
            try
            {
                string savePath = "../../../../saves/index.json";
                List<Character> characters = new List<Character>();
                string json = File.ReadAllText(savePath);
                List<string> lines = JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();

                foreach (string line in lines)
                {
                    string[] parts = line.Split(';');


                    Character character = new Character(Name = parts[0], int.Parse(parts[1]), parts[2], parts[3], int.Parse(parts[4]), int.Parse(parts[5]), int.Parse(parts[6]), int.Parse(parts[7]), int.Parse(parts[8]), int.Parse(parts[9]), int.Parse(parts[10]), int.Parse(parts[11]), int.Parse(parts[12]));

                    characters.Add(character);
                }

                CharacterList.ItemsSource = characters;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading characters: {ex.Message}");
            }
        }

        private void CharacterButton_Click(object sender, RoutedEventArgs e)
        {
            string savePath = "../../../../saves/index.json";
            List<Character> characters = new List<Character>();
            string json = File.ReadAllText(savePath);
            List<string> lines = JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            foreach (string line in lines)
            {
                string[] parts = line.Split(';');


                Character character = new Character(Name = parts[0], int.Parse(parts[1]), parts[2], parts[3], int.Parse(parts[4]), int.Parse(parts[5]), int.Parse(parts[6]), int.Parse(parts[7]), int.Parse(parts[8]), int.Parse(parts[9]), int.Parse(parts[10]), int.Parse(parts[11]), int.Parse(parts[12]));

                characters.Add(character);
            }
            
            var button = (Button)sender;
            string name = (string)button.Content;

            // Here you would pass the loaded character to your main window
            // For example:
            CharacterPage CP = new CharacterPage(characters.FirstOrDefault(x => x.Name == name));
            CP.Show();
            this.Close();

        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
