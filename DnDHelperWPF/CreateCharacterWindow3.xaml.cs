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
    public partial class CreateCharacterWindow3 : Window
    {
        CharacterCreator cc = new CharacterCreator();
        private int pointsRemaining = 12;
        private Dictionary<string, int> attributes = new Dictionary<string, int>
        {
            {"STR", 10}, {"DEX", 10}, {"CON", 10}, {"INT", 10}, {"WIS", 10}, {"CHA", 10}
        };

        public CreateCharacterWindow3(CharacterCreator kaka)
        {
            InitializeComponent();
            UpdatePointsDisplay();
            cc.SetClass(kaka.Class);
            cc.SetName(kaka.Name);
            cc.SetRace(kaka.Race);
            cc.Alignment1 = kaka.Alignment1;
            cc.Alignment2 = kaka.Alignment2;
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
            CreateCharacterWindow2 previousWindow = new CreateCharacterWindow2(cc);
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
            cc.SetStat(0,int.Parse(STRValue.Text));
            cc.SetStat(1,int.Parse(DEXValue.Text));
            cc.SetStat(2,int.Parse(CONValue.Text));
            cc.SetStat(3,int.Parse(INTValue.Text));
            cc.SetStat(4,int.Parse(WISValue.Text));
            cc.SetStat(5,int.Parse(CHAValue.Text));
            CharacterPage nextWindow = new CharacterPage(cc.Finalize());
            nextWindow.Show();
            this.Close();
        }

    }
}
