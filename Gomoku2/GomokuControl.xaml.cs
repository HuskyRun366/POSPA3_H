using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Interaktionslogik für GomokuControl.xaml
    /// </summary>
    public partial class GomokuControl : UserControl
    {
        public GomokuControl(IController controller)
        {
            InitializeComponent();
            this.DataContext = this;
            this.controller = controller;
            feld = controller.Feld;
            //UniGrid1.Rows = feld.Size;
            //UniGrid1.Columns = feld.Size;

            foreach (var item in feld.field)
            {
                foreach (var item1 in item)
                {
                    felds.Add(item1);
                    /*
                    Canvas can = new();
                    Ellipse el = item1.ellipse;
                    el.Height = 100;
                    el.Width = 100;
                    
                    el.Fill = item1.Color;
                    el.MouseDown += MouseDon;
                    //UniGrid.Children.Add(el);
                    */
                }

            }
            //MainControl.ItemsSource = feld.field;
        }

        IController controller;
        Field feld;
        public ObservableCollection<Cell> felds { get; } = new();

        private void Ellipse_MouseDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void MouseDon(object sender, MouseButtonEventArgs e)
        {
            //Cell cell = (Cell) MainControl.SelectedItem;
            Cell? cell = (Cell)((Ellipse)sender).DataContext;

            //MessageBox.Show();
            if (cell == null) { return; }
            string outString = controller.MainEval(cell);
            if(outString == string.Empty) { return; }
            MessageBox.Show(outString);
            //ObservableCollection<Cell> 
        }
    }
}
