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
    /// <summary>
    /// Interaction logic for CreateCharacterWindow1.xaml
    /// </summary>
    public partial class CreateCharacterWindow1 : Window
    {
        public CreateCharacterWindow1()
        {
            InitializeComponent();
        }

        private void Next_Button_Click(object sender, RoutedEventArgs e)
        {
            CreateCharacterWindow2 characterWindow = new CreateCharacterWindow2();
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
