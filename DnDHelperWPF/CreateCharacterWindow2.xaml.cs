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

    public partial class CreateCharacterWindow2 : Window
    {
        public CreateCharacterWindow2()
        {
            InitializeComponent();
        }

        private void AlignmentButton_Click(object sender, RoutedEventArgs e)
        {
            CreateCharacterWindow3 characterWindow = new CreateCharacterWindow3();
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
