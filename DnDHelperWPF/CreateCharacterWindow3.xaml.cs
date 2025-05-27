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
    public partial class CreateCharacterWindow3 : Window
    {
 
        private int pointsRemaining = 12;
        private Dictionary<string, int> attributes = new Dictionary<string, int>
        {
            {"STR", 10}, {"DEX", 10}, {"CON", 10}, {"INT", 10}, {"WIS", 10}, {"CHA", 10}
        };

        public CreateCharacterWindow3()
        {
            InitializeComponent();
            UpdatePointsDisplay();
        }

        private void IncrementAttribute_Click(object sender, RoutedEventArgs e)
        {
            if (pointsRemaining <= 0) return;

            string attribute = (sender as Button)?.Tag?.ToString();
            if (string.IsNullOrEmpty(attribute)) return;

            int currentValue = attributes[attribute];

            if (currentValue >= 15) return;

            attributes[attribute] = currentValue + 1;
            pointsRemaining--;

            UpdateAttributeDisplay(attribute);
            UpdatePointsDisplay();
        }

        private void DecrementAttribute_Click(object sender, RoutedEventArgs e)
        {
            string attribute = (sender as Button)?.Tag?.ToString();
            if (string.IsNullOrEmpty(attribute)) return;

            int currentValue = attributes[attribute];

            if (currentValue <= 5) return;

            attributes[attribute] = currentValue - 1;
            pointsRemaining++;

            UpdateAttributeDisplay(attribute);
            UpdatePointsDisplay();
        }

        private void UpdateAttributeDisplay(string attribute)
        {

            if (FindName(attribute + "Value") is TextBlock display)
            {
                display.Text = attributes[attribute].ToString();
            }
        }

        private void UpdatePointsDisplay()
        {
            PointsDisplay.Text = $"Points to spend: {pointsRemaining}";
        }


        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            CreateCharacterWindow2 previousWindow = new CreateCharacterWindow2();
            previousWindow.Show();
            this.Close();
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            if (pointsRemaining > 0)
            {
                MessageBox.Show("Please allocate all points before proceeding");
                return;
            }

            CharacterPage nextWindow = new CharacterPage();
            nextWindow.Show();
            this.Close();
        }

    }
}
