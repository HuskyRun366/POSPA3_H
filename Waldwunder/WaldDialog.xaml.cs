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
using DataModel;
using Microsoft.Win32;

namespace Waldwunder
{
    /// <summary>
    /// Interaktionslogik für WaldDialog.xaml
    /// </summary>
    public partial class WaldDialog : Window
    {
        public WaldDialog(List<string> proviz)
        {
            InitializeComponent();
            this.DataContext = this;
            foreach (var item in proviz)
            {
                ProvinzComboBox.Items.Add(item);
            }
            
        }

        public ObservableCollection<ImgPath> ImgPathMap { get; set; } = new();
        public ReturnDialog Zuruck { get; set; } = new();
        

        //ADD
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Images|*.jpg;*.png;*.jpeg";
            if (openFileDialog.ShowDialog() == true)
            {
                var name = System.IO.Path.GetFileName(openFileDialog.FileName);
                var path = openFileDialog.FileName;
                ImgPathMap.Add(new ImgPath() { Name=name ,Path=path});
            }

        }

        //Remove
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            ImgPathMap.RemoveAt(FileListBox.SelectedIndex);
        }
        //Registe
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            Zuruck.imgPath = ImgPathMap.ToList();
            Zuruck.desc = BeschreibungBox.Text;
            Zuruck.provinz = (string) ProvinzComboBox.SelectedValue;
            Zuruck.lat = double.Parse(LatName.Text.Replace('.',','));
            Zuruck.lon = double.Parse(LonName.Text.Replace(".",","));
            Zuruck.name = NameBox.Text;
            Zuruck.Type = TypeBox.Text;
            this.DialogResult = true;
            this.Close();
        }
    }
}
