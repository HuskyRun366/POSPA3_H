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
    /// Interaktionslogik für InputDialog.xaml
    /// </summary>
    public partial class InputDialog : UserControl
    {
        public string InputText { get; private set; } = "";

        public InputDialog(string prompt = "Name:", string defaultValue = "")
        {
            InitializeComponent();
            PromptLabel.Content = prompt;
            InputBox.Text = defaultValue;
            Loaded += (_, _) => { InputBox.SelectAll(); InputBox.Focus(); };
        }

        private Window ParentWindow => Window.GetWindow(this);

        private void Accept_Click(object sender, RoutedEventArgs e)
        {
            InputText = InputBox.Text.Trim();
            if (string.IsNullOrEmpty(InputText)) return;
            ParentWindow.DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
            => ParentWindow.DialogResult = false;

        private void InputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape) Cancel_Click(null, null);
        }
    }
}
