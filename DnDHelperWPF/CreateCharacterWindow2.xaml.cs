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

    public partial class CreateCharacterWindow2 : Window
    {
        CharacterCreator cc = new CharacterCreator();
        public CreateCharacterWindow2(CharacterCreator kaka)
        {
            InitializeComponent();
            cc.SetClass(kaka.Class);
            cc.SetName(kaka.Name);
            cc.SetRace(kaka.Race);
        }

        private void AlignmentButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string tag)
            {
                string[] parts = tag.Split(',');
                if (parts.Length == 2 &&
                    int.TryParse(parts[0], out int alignment1) &&
                    int.TryParse(parts[1], out int alignment2))
                {
                    cc.SetAlignment(alignment1, alignment2);
                }
            }
            CreateCharacterWindow3 characterWindow = new CreateCharacterWindow3(cc);
            characterWindow.Show();
            this.Close();
        }
        private void Back_Button_Click(object sender, RoutedEventArgs e)
        {
            CreateCharacterWindow1 characterWindow = new CreateCharacterWindow1();
            characterWindow.Show();
            this.Close();
        }
    }
}
