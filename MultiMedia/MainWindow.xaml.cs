using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Diagnostics.Metrics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Threading;

namespace MultiMedia
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            Media.LoadedBehavior = MediaState.Manual;
            progressTimer.Tick += ProgressTimer_Tick;
        }

        Uri? video = null;
        public ObservableCollection<Display> displayCollection { get; set; } = new ObservableCollection<Display>();
        public ObservableCollection<Display> history { get; set; } = new();
        bool abbruch = false;
        bool paused = false;
        DispatcherTimer progressTimer = new() { Interval = TimeSpan.FromMilliseconds(250) };

        private void CommandBinding_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            if (video != null)
            {
                e.CanExecute = true;
            } else { e.CanExecute = false; }
        }

        private void CommandBinding_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            Media.Pause();
            paused = true;
            progressTimer.Stop();
        }

        private void CommandBinding_CanExecute_1(object sender, CanExecuteRoutedEventArgs e)
        {
            if (video != null)
            {
                e.CanExecute = true;
            } else { e.CanExecute = false; }
        }

        private void CommandBinding_Executed_1(object sender, ExecutedRoutedEventArgs e)
        {
            Media.Play();
            paused = false;
            abbruch = false;
            progressTimer.Start();
        }

        private void CommandBinding_CanExecute_2(object sender, CanExecuteRoutedEventArgs e)
        {
            if (video != null)
            {
                e.CanExecute = true;
            } else { e.CanExecute = false; }
        }

        private void CommandBinding_Executed_2(object sender, ExecutedRoutedEventArgs e)
        {
            if (Media.Source is null || displayCollection.Count == 0)
                return;

            abbruch = true;
            Display dis = new();
            dis.uri = Media.Source;
            dis.name = Path.GetFileName(Media.Source.AbsolutePath).Split('.')[0];
            history.Add(dis);
            displayCollection.RemoveAt(0);
            Media.Source = displayCollection.First().uri;
            video = Media.Source;
            abbruch = false;
        }

        private void CommandBinding_CanExecute_3(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        private void CommandBinding_Executed_3(object sender, ExecutedRoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "(Videos) | *.mp4";
            if(openFileDialog.ShowDialog() == true)
            {
                Display dis = new();
                dis.uri = new Uri(openFileDialog.FileName);
                dis.name = Path.GetFileName(openFileDialog.FileName).Split('.')[0];
                displayCollection.Add(dis);
            }
        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                ListBox lis = (ListBox)sender;
                if (lis.SelectedItems.Count == 0)
                    return;
                Display dis = (Display)lis.SelectedItem;

                abbruch = true;
                Media.Source = dis.uri;
                video = Media.Source;
            }
            catch (Exception ex) { }
        }

        private void ListBox_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                ListBox lis = (ListBox)sender;
                if (lis.SelectedItems.Count == 0)
                    return;
                Display dis = (Display)lis.SelectedItem;

                abbruch = true;
                Media.Source = dis.uri;
                video = Media.Source;
            }
            catch (Exception ex) { }
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            Slider slid = (Slider)sender;
            Media.Volume = slid.Value / 100.0;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Media.Volume = 0;
            VolumeSlider.Value = 0;
        }

        private void ProgressTimer_Tick(object? sender, EventArgs e)
        {
            /*
            if (!Media.NaturalDuration.HasTimeSpan)
                return;
            */
            //Bar.Value = Math.Min(Media.Position.TotalSeconds, Bar.Maximum);
            Bar.Value = Media.Position.TotalSeconds;
        }

        private void Media_MediaOpened(object sender, RoutedEventArgs e)
        {
            /*
            if (!Media.NaturalDuration.HasTimeSpan)
                return;
            */
            Bar.Minimum = 0;
            Bar.Maximum = 60;//Media.NaturalDuration.TimeSpan.TotalSeconds;
            Bar.Value = 0;
        }

        private void Media_MediaEnded(object sender, RoutedEventArgs e)
        {
            abbruch = true;
            progressTimer.Stop();
            Bar.Value = Bar.Maximum;
        }
    }
}