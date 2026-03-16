using NetworkLib;
using SchiffeVersenken.Models;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SchiffeVersenken.Views
{
    /// <summary>
    /// Interaktionslogik für GegnerFeld.xaml
    /// </summary>
    public partial class GegnerFeld : UserControl
    {
        public GegnerFeld()
        {
            InitializeComponent();
        }
        private void Field_Click(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is not GameModel game)
                return;

      

            var field = (sender as FrameworkElement)?.DataContext as FieldModel;
            if (field == null)
                return;

            if(game.Phase != GamePhase.Playing)
            {
                return;
            }

            MainWindow.client.Send(new MSG { x = field.Column, y = field.Row, type=MSG.Type.Zug});

        }
    }
}
