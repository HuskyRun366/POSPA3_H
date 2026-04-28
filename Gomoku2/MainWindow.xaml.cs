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

namespace Gomoku2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
        }
        //Lokal
        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            EtwasGrid.Children.Clear();
            GomokuControl gokmok = new GomokuControl(new LocalController(5));
            EtwasGrid.Children.Add(gokmok);
        }
        //Network
        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            EtwasGrid.Children.Clear();
            GomokuControl gokmok = new GomokuControl(new NetworkController(5));
            EtwasGrid.Children.Add(gokmok);
        }
    }
}