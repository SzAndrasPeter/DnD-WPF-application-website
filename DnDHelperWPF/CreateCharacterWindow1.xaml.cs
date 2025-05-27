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
    /// <summary>
    /// Interaction logic for CreateCharacterWindow1.xaml
    /// </summary>
    public partial class CreateCharacterWindow1 : Window
    {
        private CharacterCreator cc;
        public CreateCharacterWindow1()
        {
            InitializeComponent();
        }

        private void Next_Button_Click(object sender, RoutedEventArgs e)
        {
            if (CharacterNameInput.Text == "")
            {
                MessageBox.Show("Please name your character");
                return;
            }
            cc = new CharacterCreator();
            cc.SetName(CharacterNameInput.Text);
            cc.SetRace(raceSelector.Text);
            cc.SetClass(classSelector.Text);
            CreateCharacterWindow2 characterWindow = new CreateCharacterWindow2(cc);
            characterWindow.Show();
            this.Close();
        }
        private void Back_Button_Click(object sender, RoutedEventArgs e)
        {
            MainWindow characterWindow = new MainWindow();
            characterWindow.Show();
            this.Close();
        }
    }
}
