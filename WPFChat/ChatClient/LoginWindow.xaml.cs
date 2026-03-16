using System.Net.Sockets;
using System.Windows;
using Network;

namespace ChatClient;

public partial class LoginWindow : Window
{
    private ClientSettings _settings;
    private Transfer<MSG>? _transfer;
    private bool _waitingForResponse;

    public LoginWindow()
    {
        InitializeComponent();
        _settings = ClientSettings.Load();
        tbIp.Text = _settings.ServerIp;
        tbPort.Text = _settings.ServerPort;
        tbUsername.Text = _settings.LastUsername;
    }

    private Transfer<MSG>? Connect()
    {
        try
        {
            var tcp = new TcpClient();
            tcp.Connect(tbIp.Text.Trim(), int.Parse(tbPort.Text.Trim()));
            return new Transfer<MSG>(tcp);
        }
        catch (Exception ex)
        {
            tbError.Text = $"Verbindung fehlgeschlagen: {ex.Message}";
            return null;
        }
    }

    private void BtnLogin_Click(object sender, RoutedEventArgs e)
    {
        if (_waitingForResponse) return;

        var username = tbUsername.Text.Trim();
        var password = pbPassword.Password;
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            tbError.Text = "Bitte alle Felder ausfüllen";
            return;
        }

        _transfer = Connect();
        if (_transfer == null) return;

        _waitingForResponse = true;
        btnLogin.IsEnabled = false;
        btnRegister.IsEnabled = false;
        tbError.Text = "Verbinde...";

        _transfer.OnMessageReceived += (s, msg) =>
        {
            Dispatcher.Invoke(() =>
            {
                _waitingForResponse = false;
                if (msg.Type == "LOGIN_RESULT")
                {
                    if (msg.Success)
                    {
                        SaveSettings();
                        var main = new MainWindow(_transfer!, username, msg.Color, msg.ImageBase64, msg.Items);
                        main.Show();
                        _transfer.OnMessageReceived = null;
                        Close();
                    }
                    else
                    {
                        tbError.Text = msg.Error;
                        btnLogin.IsEnabled = true;
                        btnRegister.IsEnabled = true;
                        _transfer.Close();
                    }
                }
            });
        };

        _transfer.OnDisconnected += (s, ev) =>
        {
            Dispatcher.Invoke(() =>
            {
                _waitingForResponse = false;
                tbError.Text = "Verbindung verloren";
                btnLogin.IsEnabled = true;
                btnRegister.IsEnabled = true;
            });
        };

        _transfer.Send(new MSG
        {
            Type = "LOGIN",
            Username = username,
            Password = password
        });
    }

    private void BtnRegister_Click(object sender, RoutedEventArgs e)
    {
        if (_waitingForResponse) return;

        var username = tbUsername.Text.Trim();
        var password = pbPassword.Password;
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            tbError.Text = "Bitte alle Felder ausfüllen";
            return;
        }

        _transfer = Connect();
        if (_transfer == null) return;

        _waitingForResponse = true;
        btnLogin.IsEnabled = false;
        btnRegister.IsEnabled = false;
        tbError.Text = "Registriere...";

        _transfer.OnMessageReceived += (s, msg) =>
        {
            Dispatcher.Invoke(() =>
            {
                _waitingForResponse = false;
                btnLogin.IsEnabled = true;
                btnRegister.IsEnabled = true;
                if (msg.Type == "REGISTER_RESULT")
                {
                    if (msg.Success)
                    {
                        tbError.Foreground = System.Windows.Media.Brushes.Green;
                        tbError.Text = "Registrierung erfolgreich! Jetzt anmelden.";
                    }
                    else
                    {
                        tbError.Text = msg.Error;
                    }
                }
                _transfer.Close();
            });
        };

        _transfer.OnDisconnected += (s, ev) =>
        {
            Dispatcher.Invoke(() =>
            {
                _waitingForResponse = false;
                tbError.Text = "Verbindung verloren";
                btnLogin.IsEnabled = true;
                btnRegister.IsEnabled = true;
            });
        };

        _transfer.Send(new MSG
        {
            Type = "REGISTER",
            Username = username,
            Password = password
        });
    }

    private void SaveSettings()
    {
        _settings.ServerIp = tbIp.Text.Trim();
        _settings.ServerPort = tbPort.Text.Trim();
        _settings.LastUsername = tbUsername.Text.Trim();
        _settings.Save();
    }
}
