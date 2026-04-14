using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ChatApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, Receiver, INotifyPropertyChanged
    {
        public ObservableCollection<Message> MsgItems { get; set; } = new ObservableCollection<Message>();
        Transfer trans;
        bool isConnected = false;
        string _name = String.Empty;
        string Name
        {
            get { return _name; }
            set {
                    _name = value;
                    PropertyChanged(this, new PropertyChangedEventArgs(nameof(Name)));
            } }

        public event PropertyChangedEventHandler? PropertyChanged;

        public ICommand JoinCommand { get; }
        public ICommand NameCommand { get; }
        public ICommand SendCommand { get; }
        public ICommand RoomCommand { get; }

        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            JoinCommand = new CustomCommand(Join, () => _name != String.Empty);
            NameCommand = new CustomCommand(ChangeName);
            SendCommand = new CustomCommand(Send, () => isConnected);
            RoomCommand = new CustomCommand(CreateRoom);
        }

        public void AddDebugInfo(Transfer t, string m, bool sent)
        {
            
        }

        public void ReceiveMessage(MSG m, Transfer t)
        {
            Dispatcher.Invoke(() =>
            {
                Message msg = new Message();
                msg.sender = m.sender;
                msg.text = m.nachricht;
                msg.color = m.sender == Name ? "#a498e0" : "#FF078BB7";
                msg.horiAllig = m.sender == Name ? "Right" : "Left";
                MsgItems.Add(msg);
            });
            
        }

        public void TransferDisconnected(Transfer t)
        {
            Dispatcher.Invoke(() =>
            {
                MessageBox.Show("Disconnected");
            });
        }

        private void Send()
        {
            MSG m = new MSG();
            m.sender = Name;
            m.nachricht = inputBox.Text;
            trans.Send(m);

            Message msg = new Message();
            msg.sender = Name;
            msg.text = inputBox.Text;
            msg.color = "#a498e0";
            msg.horiAllig = "Right";
            MsgItems.Add(msg);
            inputBox.Clear();
        }

        private void ChangeName()
        {
            Window dialog = new Window();
            dialog.Title = "Name ändern";
            dialog.Width = 300;
            dialog.Height = 150;
            dialog.ResizeMode = ResizeMode.NoResize;
            dialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;

            StackPanel panel = new StackPanel() { Margin = new Thickness(15) };
            TextBox input = new TextBox() { Text = Name };
            Button btn = new Button() { Content = "OK", Margin = new Thickness(0, 10, 0, 0) };

            btn.Click += (s, args) => { dialog.DialogResult = true; };

            panel.Children.Add(input);
            panel.Children.Add(btn);
            dialog.Content = panel;

            if (dialog.ShowDialog() == true)
                Name = input.Text;
        }

        private void Join()
        {
            if(trans == null)
            {
                TcpClient tcpClient = new TcpClient();
                tcpClient.Connect("127.0.0.1", 12345);
                trans = new Transfer(tcpClient, this);
                trans.Start();
            }
            Window window = new Window();
            window.Width = 300;
            window.Height = 150;
            window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            window.Title = "Neuer Raum Name";
            StackPanel panel = new StackPanel();
            TextBox box = new TextBox();
            Button btn = new Button();
            btn.Content = "OK";
            Label lablel = new Label();
            bool isOk = false;
            string value = "";

            lablel.Content = "Bitte Raum namen eingeben";
            panel.Children.Add(lablel);
            panel.Children.Add(box);

            btn.Click += (sender, args) =>
            {
                isOk = true;
                value = box.Text;
                window.Close();
            };
            panel.Children.Add(btn);
            window.Content = panel;
            window.ShowDialog();
            if (isOk)
            {
                if (value == "") return;
                MsgItems.Clear();
                MSG m = new MSG();
                m.type = MSGTypes.joinRoom;
                m.roomName = value;
                trans.Send(m);
                isConnected = true;
            }

        }

        private void CreateRoom() {
            if (trans == null)
            {
                TcpClient tcpClient = new TcpClient();
                tcpClient.Connect("127.0.0.1", 12345);
                trans = new Transfer(tcpClient, this);
                trans.Start();
            }

            Window window = new Window();
            window.Width = 300;
            window.Height = 150;
            window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            window.Title = "Neuer Raum Name";
            StackPanel panel = new StackPanel();
            TextBox box = new TextBox();
            Button btn = new Button();
            btn.Content = "Ok";
            Label lablel = new Label();
            bool isOk = false;
            string value = "";

            lablel.Content = "Bitte Raum namen eingeben";
            panel.Children.Add(lablel);
            panel.Children.Add(box);

            btn.Click += (sender, args) =>
            {
                isOk = true;
                value = box.Text;
                window.Close();
            };
            panel.Children.Add(btn);
            window.Content = panel;
            window.ShowDialog();
            if (isOk)
            {
                if (value == "") return;
                MSG m = new MSG();
                m.type = MSGTypes.createRoom;
                m.roomName = value;
                trans.Send(m);
            }
        }
    }
}