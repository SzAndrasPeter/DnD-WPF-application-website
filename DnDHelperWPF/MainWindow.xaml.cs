using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DnDHelperWPF;


public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    private void CreateButton_Click(object sender, RoutedEventArgs e)
    {
        CreateCharacterWindow1 characterWindow = new CreateCharacterWindow1();
        characterWindow.Show();
        this.Close();
    }
    private void LoadButton_Click(object sender, RoutedEventArgs e)
    {
        LoadCharacterWindow characterWindow = new LoadCharacterWindow();
        characterWindow.Show();
        this.Close();
    }
}