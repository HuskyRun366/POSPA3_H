using DataModel;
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
using System.Windows.Shapes;

namespace Waldwunder
{
    /// <summary>
    /// Interaktionslogik für DetailDialog.xaml
    /// </summary>
    public partial class DetailDialog : Window
    {
        public DetailDialog(DataModel.Waldwunder wunder,List<Bilder> bildi)
        {
            InitializeComponent();
            this.DataContext = this;
            VieleBilder = new();
            nameLabel.Content = wunder.Name;
            BeschreibungLabel.Text = wunder.Description;
            artLabel.Content = wunder.Type;
            ProvinzLabel.Content = wunder.Province;
            LatLabel.Content = wunder.Latitude.ToString();
            LonLabel.Content = wunder.Longitude.ToString();
            //List<Bilder> bilid = wunder.Bilders.ToList();
            foreach (var item in bildi)
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri("Images/"+item.Name, UriKind.Relative);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                //Image im = new();
                //im.bit
                VieleBilder.Add(new Bild() { bild=bitmap});
            }

        }

        public ObservableCollection<Bild> VieleBilder { get; set; }
    }
}
