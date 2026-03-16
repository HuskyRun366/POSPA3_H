using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using Network;
using Xceed.Wpf.Toolkit;

namespace ChatClient;

public partial class MainWindow : Window
{
    private Transfer<MSG> _transfer;
    private string _username;
    private string _color;
    private string _imageBase64;
    private Dictionary<string, BitmapImage> _profileImages = new();
    private HashSet<string> _onlineUsers = new();

    public MainWindow(Transfer<MSG> transfer, string username, string color, string imageBase64, List<string> rooms)
    {
        InitializeComponent();
        _transfer = transfer;
        _username = username;
        _color = color;
        _imageBase64 = imageBase64;
        Title = $"WPF Chat - {_username}";

        if (!string.IsNullOrEmpty(_imageBase64))
            _profileImages[_username] = Base64ToImage(_imageBase64);

        foreach (var room in rooms)
            lbRooms.Items.Add(room);

        _transfer.OnMessageReceived += (s, msg) => Dispatcher.Invoke(() => HandleMessage(msg));
        _transfer.OnDisconnected += (s, e) => Dispatcher.Invoke(() =>
        {
            System.Windows.MessageBox.Show("Verbindung zum Server verloren!", "Fehler",
                MessageBoxButton.OK, MessageBoxImage.Error);
            Close();
        });
    }

    private void HandleMessage(MSG msg)
    {
        switch (msg.Type)
        {
            case "ROOM_LIST":
                lbRooms.Items.Clear();
                foreach (var r in msg.Items) lbRooms.Items.Add(r);
                break;

            case "ROOM_JOINED":
                AddRoomTab(msg.Room);
                break;

            case "ROOM_LEFT":
                RemoveRoomTab(msg.Room);
                break;

            case "MESSAGE":
                AppendMessage(msg.Room, msg.Username, msg.Content, msg.Color, msg.Timestamp);
                break;

            case "PRIVATE_MESSAGE":
                HandlePrivateMessageReceived(msg);
                break;

            case "USER_JOINED":
                AppendSystemMessage(msg.Room, $"{msg.Username} ist beigetreten");
                if (!_onlineUsers.Contains(msg.Username))
                {
                    _onlineUsers.Add(msg.Username);
                    RefreshOnlineUsers();
                }
                break;

            case "USER_LEFT":
                AppendSystemMessage(msg.Room, $"{msg.Username} hat den Raum verlassen");
                break;

            case "PROFILE_IMAGE":
                if (!string.IsNullOrEmpty(msg.ImageBase64))
                {
                    _profileImages[msg.Username] = Base64ToImage(msg.ImageBase64);
                    RefreshAllMessages();
                }
                break;

            case "ONLINE_USERS":
                foreach (var u in msg.Items)
                    _onlineUsers.Add(u);
                RefreshOnlineUsers();
                break;

            case "ERROR":
                System.Windows.MessageBox.Show(msg.Error, "Fehler");
                break;
        }
    }

    // ---- Room tab management ----

    private void AddRoomTab(string room)
    {
        if (FindTab(room) != null) return;

        var tab = new TabItem { Header = room, Tag = room };

        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var listView = new ListView { Name = "lvMessages", Tag = room };
        listView.SetValue(ScrollViewer.HorizontalScrollBarVisibilityProperty, ScrollBarVisibility.Disabled);
        Grid.SetRow(listView, 0);
        grid.Children.Add(listView);

        var inputPanel = new DockPanel { Margin = new Thickness(0, 5, 0, 0) };
        var sendButton = new Button { Content = "Senden", Padding = new Thickness(10, 5, 10, 5) };
        DockPanel.SetDock(sendButton, Dock.Right);

        var textBox = new TextBox { Name = "tbInput", Margin = new Thickness(0, 0, 5, 0) };
        textBox.KeyDown += (s, e) =>
        {
            if (e.Key == System.Windows.Input.Key.Enter)
                SendMessage(room, textBox);
        };
        sendButton.Click += (s, e) => SendMessage(room, textBox);

        inputPanel.Children.Add(sendButton);
        inputPanel.Children.Add(textBox);
        Grid.SetRow(inputPanel, 1);
        grid.Children.Add(inputPanel);

        tab.Content = grid;
        tcRooms.Items.Add(tab);
        tcRooms.SelectedItem = tab;
    }

    private void RemoveRoomTab(string room)
    {
        var tab = FindTab(room);
        if (tab != null)
            tcRooms.Items.Remove(tab);
    }

    private TabItem? FindTab(string room)
    {
        foreach (TabItem tab in tcRooms.Items)
        {
            if (tab.Tag as string == room)
                return tab;
        }
        return null;
    }

    private ListView? FindListView(string room)
    {
        var tab = FindTab(room);
        if (tab?.Content is Grid grid)
        {
            foreach (var child in grid.Children)
            {
                if (child is ListView lv)
                    return lv;
            }
        }
        return null;
    }

    // ---- Messaging ----

    private void SendMessage(string room, TextBox textBox)
    {
        var content = textBox.Text.Trim();
        if (string.IsNullOrEmpty(content)) return;

        if (room.StartsWith("PM: "))
        {
            var recipient = room.Substring(4);
            _transfer.Send(new MSG
            {
                Type = "PRIVATE_MESSAGE",
                Recipient = recipient,
                Content = content
            });
        }
        else
        {
            _transfer.Send(new MSG
            {
                Type = "MESSAGE",
                Room = room,
                Content = content
            });
        }

        textBox.Clear();
        textBox.Focus();
    }

    private void AppendMessage(string room, string username, string content, string color, string timestamp)
    {
        var lv = FindListView(room);
        if (lv == null) return;

        var panel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(2) };

        // profile image
        var img = new System.Windows.Controls.Image
        {
            Width = 40,
            Height = 40,
            Margin = new Thickness(0, 0, 8, 0),
            Stretch = Stretch.UniformToFill
        };
        img.Clip = new EllipseGeometry(new Point(20, 20), 20, 20);
        if (_profileImages.ContainsKey(username))
            img.Source = _profileImages[username];
        else
            img.Source = CreateDefaultAvatar(username);
        panel.Children.Add(img);

        // message content
        var textPanel = new StackPanel { VerticalAlignment = VerticalAlignment.Center };

        var header = new TextBlock
        {
            FontWeight = FontWeights.Bold,
            FontSize = 13
        };
        try { header.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color)); }
        catch { header.Foreground = Brushes.White; }
        header.Text = $"{username}  {timestamp}";
        textPanel.Children.Add(header);

        var body = new TextBlock
        {
            Text = content,
            TextWrapping = TextWrapping.Wrap,
            MaxWidth = 500,
            FontSize = 14
        };
        textPanel.Children.Add(body);

        panel.Children.Add(textPanel);
        lv.Items.Add(panel);
        lv.ScrollIntoView(panel);
    }

    private void AppendSystemMessage(string room, string text)
    {
        var lv = FindListView(room);
        if (lv == null) return;

        var tb = new TextBlock
        {
            Text = $"--- {text} ---",
            Foreground = Brushes.Gray,
            FontStyle = FontStyles.Italic,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 5, 0, 5)
        };
        lv.Items.Add(tb);
        lv.ScrollIntoView(tb);
    }

    private void HandlePrivateMessageReceived(MSG msg)
    {
        var partner = msg.Username == _username ? msg.Recipient : msg.Username;
        var pmRoom = $"PM: {partner}";

        if (FindTab(pmRoom) == null)
            AddRoomTab(pmRoom);

        AppendMessage(pmRoom, msg.Username, msg.Content, msg.Color, msg.Timestamp);
    }

    // ---- Room buttons ----

    private void BtnCreateRoom_Click(object sender, RoutedEventArgs e)
    {
        var name = tbNewRoom.Text.Trim();
        if (string.IsNullOrEmpty(name)) return;
        _transfer.Send(new MSG { Type = "CREATE_ROOM", Room = name });
        tbNewRoom.Clear();
    }

    private void BtnJoinRoom_Click(object sender, RoutedEventArgs e)
    {
        var room = lbRooms.SelectedItem as string;
        if (room == null) return;
        if (FindTab(room) != null)
        {
            tcRooms.SelectedItem = FindTab(room);
            return;
        }
        _transfer.Send(new MSG { Type = "JOIN_ROOM", Room = room });
    }

    private void BtnLeaveRoom_Click(object sender, RoutedEventArgs e)
    {
        if (tcRooms.SelectedItem is TabItem tab && tab.Tag is string room && !room.StartsWith("PM: "))
        {
            _transfer.Send(new MSG { Type = "LEAVE_ROOM", Room = room });
        }
        else if (tcRooms.SelectedItem is TabItem pmTab && pmTab.Tag is string pmRoom && pmRoom.StartsWith("PM: "))
        {
            tcRooms.Items.Remove(pmTab);
        }
    }

    private void BtnStartPm_Click(object sender, RoutedEventArgs e)
    {
        var user = lbOnlineUsers.SelectedItem as string;
        if (user == null || user == _username) return;
        var pmRoom = $"PM: {user}";
        if (FindTab(pmRoom) == null)
            AddRoomTab(pmRoom);
        tcRooms.SelectedItem = FindTab(pmRoom);
    }

    // ---- Profile ----

    private void MenuColor_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ColorPickerDialog();
        dialog.Owner = this;
        try { dialog.SelectedColor = (Color)ColorConverter.ConvertFromString(_color); } catch { }
        if (dialog.ShowDialog() == true && dialog.SelectedColor.HasValue)
        {
            _color = dialog.SelectedColor.Value.ToString();
            _transfer.Send(new MSG { Type = "SET_COLOR", Color = _color });
        }
    }

    private void MenuImage_Click(object sender, RoutedEventArgs e)
    {
        var ofd = new OpenFileDialog
        {
            Filter = "Bilder|*.png;*.jpg;*.jpeg;*.bmp;*.gif",
            Title = "Profilbild auswählen"
        };
        if (ofd.ShowDialog() == true)
        {
            var bi = new BitmapImage();
            bi.BeginInit();
            bi.CacheOption = BitmapCacheOption.OnLoad;
            bi.DecodePixelWidth = 50;
            bi.UriSource = new Uri(ofd.FileName);
            bi.EndInit();

            _profileImages[_username] = bi;

            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bi));
            using var ms = new MemoryStream();
            encoder.Save(ms);
            _imageBase64 = Convert.ToBase64String(ms.ToArray());

            _transfer.Send(new MSG { Type = "SET_IMAGE", ImageBase64 = _imageBase64 });
            RefreshAllMessages();
        }
    }

    // ---- Helpers ----

    private BitmapImage Base64ToImage(string base64)
    {
        var bytes = Convert.FromBase64String(base64);
        var bi = new BitmapImage();
        bi.BeginInit();
        bi.CacheOption = BitmapCacheOption.OnLoad;
        bi.DecodePixelWidth = 50;
        bi.StreamSource = new MemoryStream(bytes);
        bi.EndInit();
        bi.Freeze();
        return bi;
    }

    private BitmapSource CreateDefaultAvatar(string username)
    {
        var dv = new DrawingVisual();
        using (var dc = dv.RenderOpen())
        {
            dc.DrawRectangle(Brushes.Gray, null, new Rect(0, 0, 40, 40));
            var text = new FormattedText(
                username.Length > 0 ? username[0].ToString().ToUpper() : "?",
                System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface("Segoe UI"),
                20,
                Brushes.White,
                1.0);
            dc.DrawText(text, new Point((40 - text.Width) / 2, (40 - text.Height) / 2));
        }
        var rtb = new RenderTargetBitmap(40, 40, 96, 96, PixelFormats.Pbgra32);
        rtb.Render(dv);
        rtb.Freeze();
        return rtb;
    }

    private void RefreshOnlineUsers()
    {
        lbOnlineUsers.Items.Clear();
        foreach (var u in _onlineUsers.OrderBy(u => u))
            lbOnlineUsers.Items.Add(u);
    }

    private void RefreshAllMessages()
    {
        // forces re-render of profile images; simple approach: no-op for now
        // images will update for new messages
    }

    private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        try { _transfer.Close(); } catch { }
    }
}

// simple color picker dialog using Extended WPF Toolkit
public class ColorPickerDialog : Window
{
    public Color? SelectedColor { get; set; }
    private ColorPicker _picker;

    public ColorPickerDialog()
    {
        Title = "Farbe wählen";
        Width = 300;
        Height = 350;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ResizeMode = ResizeMode.NoResize;

        var panel = new StackPanel { Margin = new Thickness(10) };

        _picker = new ColorPicker
        {
            DisplayColorAndName = true,
            ShowAdvancedButton = true,
            Width = 260,
            Height = 240
        };
        if (SelectedColor.HasValue)
            _picker.SelectedColor = SelectedColor.Value;

        panel.Children.Add(_picker);

        var btnOk = new Button
        {
            Content = "OK",
            Width = 80,
            Padding = new Thickness(5),
            Margin = new Thickness(0, 10, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Center
        };
        btnOk.Click += (s, e) =>
        {
            SelectedColor = _picker.SelectedColor;
            DialogResult = true;
        };
        panel.Children.Add(btnOk);

        Content = panel;
    }
}
