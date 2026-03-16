using System;
using System.Collections.Generic;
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

namespace Bildverwaltung
{
    /// <summary>
    /// Interaktionslogik für SelectorDialog.xaml
    /// </summary>
    public partial class SelectorDialog : UserControl
    {
        public string SelectedItem { get; private set; } = "";

        public SelectorDialog(string prompt, IEnumerable<string> items, string defaultItem = null)
        {
            InitializeComponent();
            PromptLabel.Content = prompt;
            SelectorBox.ItemsSource = items.ToList();
            SelectorBox.SelectedItem = defaultItem ?? SelectorBox.Items[0];
            AcceptButton.IsEnabled = SelectorBox.SelectedItem != null;
        }

        private void SelectorBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
            => AcceptButton.IsEnabled = SelectorBox.SelectedItem != null;

        private Window ParentWindow => Window.GetWindow(this);

        private void Accept_Click(object sender, RoutedEventArgs e)
        {
            SelectedItem = SelectorBox.SelectedItem?.ToString() ?? "";
            ParentWindow.DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
            => ParentWindow.DialogResult = false;
    }
}
