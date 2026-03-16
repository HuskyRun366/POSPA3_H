using System.Net;
using System.Net.Sockets;
using System.Windows;
using Network;

namespace ChatServer;

public partial class MainWindow : Window
{
    private TcpListener? _listener;
    private bool _running;
    private Database _db = new();
    private List<Receiver> _clients = new();
    private readonly object _lock = new();

    public MainWindow()
    {
        InitializeComponent();
        _db.Initialize();
    }

    private void Log(string message)
    {
        Dispatcher.Invoke(() =>
        {
            lbLog.Items.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
            lbLog.ScrollIntoView(lbLog.Items[^1]);
        });
    }

    private void BtnStart_Click(object sender, RoutedEventArgs e)
    {
        int port = int.Parse(tbPort.Text);
        _listener = new TcpListener(IPAddress.Any, port);
        _listener.Start();
        _running = true;
        btnStart.IsEnabled = false;
        btnStop.IsEnabled = true;
        tbStatus.Text = $"Server läuft auf Port {port}";
        Log($"Server gestartet auf Port {port}");

        ThreadPool.QueueUserWorkItem(_ => AcceptClients());
    }

    private void BtnStop_Click(object sender, RoutedEventArgs e)
    {
        _running = false;
        _listener?.Stop();
        lock (_lock)
        {
            foreach (var c in _clients)
                c.Transfer.Close();
            _clients.Clear();
        }
        btnStart.IsEnabled = true;
        btnStop.IsEnabled = false;
        tbStatus.Text = "Server gestoppt";
        Log("Server gestoppt");
    }

    private void AcceptClients()
    {
        try
        {
            while (_running)
            {
                var tcp = _listener!.AcceptTcpClient();
                var transfer = new Transfer<MSG>(tcp);
                var receiver = new Receiver(transfer);

                transfer.OnMessageReceived += (s, msg) => HandleMessage(receiver, msg);
                transfer.OnDisconnected += (s, e) => HandleDisconnect(receiver);

                lock (_lock) _clients.Add(receiver);
                Log($"Neue Verbindung: {tcp.Client.RemoteEndPoint}");
            }
        }
        catch (Exception) when (!_running) { }
    }

    private void HandleDisconnect(Receiver receiver)
    {
        lock (_lock) _clients.Remove(receiver);
        if (receiver.Username != null)
        {
            Log($"Disconnect: {receiver.Username}");
            foreach (var room in receiver.JoinedRooms.ToList())
            {
                BroadcastToRoom(room, new MSG
                {
                    Type = "USER_LEFT",
                    Username = receiver.Username,
                    Room = room
                }, receiver);
            }
        }
    }

    private void HandleMessage(Receiver receiver, MSG msg)
    {
        switch (msg.Type)
        {
            case "REGISTER":
                HandleRegister(receiver, msg);
                break;
            case "LOGIN":
                HandleLogin(receiver, msg);
                break;
            case "CREATE_ROOM":
                HandleCreateRoom(receiver, msg);
                break;
            case "JOIN_ROOM":
                HandleJoinRoom(receiver, msg);
                break;
            case "LEAVE_ROOM":
                HandleLeaveRoom(receiver, msg);
                break;
            case "MESSAGE":
                HandleChatMessage(receiver, msg);
                break;
            case "PRIVATE_MESSAGE":
                HandlePrivateMessage(receiver, msg);
                break;
            case "SET_IMAGE":
                HandleSetImage(receiver, msg);
                break;
            case "SET_COLOR":
                HandleSetColor(receiver, msg);
                break;
        }
    }

    private void HandleRegister(Receiver receiver, MSG msg)
    {
        bool ok = _db.RegisterUser(msg.Username, msg.Password);
        if (ok)
        {
            Log($"Registrierung: {msg.Username}");
            receiver.Transfer.Send(new MSG { Type = "REGISTER_RESULT", Success = true });
        }
        else
        {
            receiver.Transfer.Send(new MSG { Type = "REGISTER_RESULT", Success = false, Error = "Benutzername bereits vergeben" });
        }
    }

    private void HandleLogin(Receiver receiver, MSG msg)
    {
        var user = _db.LoginUser(msg.Username, msg.Password);
        if (user != null)
        {
            receiver.Username = msg.Username;
            receiver.UserId = user.Value.id;
            receiver.Color = user.Value.color;
            receiver.ImageBase64 = user.Value.image;

            Log($"Login: {msg.Username}");

            var rooms = _db.GetRooms();
            receiver.Transfer.Send(new MSG
            {
                Type = "LOGIN_RESULT",
                Success = true,
                Username = msg.Username,
                Color = receiver.Color,
                ImageBase64 = receiver.ImageBase64,
                Items = rooms
            });
        }
        else
        {
            receiver.Transfer.Send(new MSG { Type = "LOGIN_RESULT", Success = false, Error = "Ungültige Anmeldedaten" });
        }
    }

    private void HandleCreateRoom(Receiver receiver, MSG msg)
    {
        bool ok = _db.CreateRoom(msg.Room);
        if (ok)
        {
            Log($"Raum erstellt: {msg.Room} von {receiver.Username}");
            // notify all connected clients about new room
            lock (_lock)
            {
                var rooms = _db.GetRooms();
                foreach (var c in _clients.Where(c => c.Username != null))
                {
                    c.Transfer.Send(new MSG { Type = "ROOM_LIST", Items = rooms });
                }
            }
        }
        else
        {
            receiver.Transfer.Send(new MSG { Type = "ERROR", Error = "Raum existiert bereits" });
        }
    }

    private void HandleJoinRoom(Receiver receiver, MSG msg)
    {
        receiver.JoinedRooms.Add(msg.Room);
        Log($"{receiver.Username} betritt Raum: {msg.Room}");

        // send existing messages
        var messages = _db.GetMessages(msg.Room);
        foreach (var m in messages)
        {
            receiver.Transfer.Send(new MSG
            {
                Type = "MESSAGE",
                Username = m.username,
                Room = msg.Room,
                Content = m.content,
                Color = m.color,
                Timestamp = m.timestamp
            });
        }

        // send profile images of users in this room
        lock (_lock)
        {
            foreach (var c in _clients.Where(c => c.Username != null && c.JoinedRooms.Contains(msg.Room) && c != receiver))
            {
                if (!string.IsNullOrEmpty(c.ImageBase64))
                {
                    receiver.Transfer.Send(new MSG
                    {
                        Type = "PROFILE_IMAGE",
                        Username = c.Username!,
                        ImageBase64 = c.ImageBase64
                    });
                }
            }
        }

        receiver.Transfer.Send(new MSG { Type = "ROOM_JOINED", Room = msg.Room });

        // send own profile image to others in the room
        if (!string.IsNullOrEmpty(receiver.ImageBase64))
        {
            BroadcastToRoom(msg.Room, new MSG
            {
                Type = "PROFILE_IMAGE",
                Username = receiver.Username!,
                ImageBase64 = receiver.ImageBase64
            }, receiver);
        }

        BroadcastToRoom(msg.Room, new MSG
        {
            Type = "USER_JOINED",
            Username = receiver.Username!,
            Room = msg.Room
        }, receiver);

        // send online users in this room
        lock (_lock)
        {
            var onlineUsers = _clients
                .Where(c => c.Username != null && c.JoinedRooms.Contains(msg.Room))
                .Select(c => c.Username!)
                .ToList();
            receiver.Transfer.Send(new MSG
            {
                Type = "ONLINE_USERS",
                Room = msg.Room,
                Items = onlineUsers
            });
        }
    }

    private void HandleLeaveRoom(Receiver receiver, MSG msg)
    {
        receiver.JoinedRooms.Remove(msg.Room);
        Log($"{receiver.Username} verlässt Raum: {msg.Room}");
        receiver.Transfer.Send(new MSG { Type = "ROOM_LEFT", Room = msg.Room });
        BroadcastToRoom(msg.Room, new MSG
        {
            Type = "USER_LEFT",
            Username = receiver.Username!,
            Room = msg.Room
        }, receiver);
    }

    private void HandleChatMessage(Receiver receiver, MSG msg)
    {
        msg.Username = receiver.Username!;
        msg.Color = receiver.Color;
        msg.Timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        _db.SaveMessage(receiver.UserId, msg.Room, msg.Content, msg.Timestamp);
        Log($"[{msg.Room}] {receiver.Username}: {msg.Content}");
        BroadcastToRoom(msg.Room, msg, null);
    }

    private void HandlePrivateMessage(Receiver receiver, MSG msg)
    {
        msg.Username = receiver.Username!;
        msg.Color = receiver.Color;
        msg.Timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        var recipientId = _db.GetUserId(msg.Recipient);
        if (recipientId.HasValue)
            _db.SavePrivateMessage(receiver.UserId, recipientId.Value, msg.Content, msg.Timestamp);

        Log($"[PM] {receiver.Username} -> {msg.Recipient}: {msg.Content}");

        // send to recipient if online
        lock (_lock)
        {
            var target = _clients.FirstOrDefault(c => c.Username == msg.Recipient);
            target?.Transfer.Send(msg);
        }

        // also echo back to sender
        receiver.Transfer.Send(msg);
    }

    private void HandleSetImage(Receiver receiver, MSG msg)
    {
        receiver.ImageBase64 = msg.ImageBase64;
        _db.UpdateImage(receiver.UserId, msg.ImageBase64);
        Log($"{receiver.Username} hat Profilbild geändert");

        // broadcast to all rooms the user is in
        foreach (var room in receiver.JoinedRooms)
        {
            BroadcastToRoom(room, new MSG
            {
                Type = "PROFILE_IMAGE",
                Username = receiver.Username!,
                ImageBase64 = msg.ImageBase64
            }, null);
        }
    }

    private void HandleSetColor(Receiver receiver, MSG msg)
    {
        receiver.Color = msg.Color;
        _db.UpdateColor(receiver.UserId, msg.Color);
        Log($"{receiver.Username} hat Farbe geändert zu {msg.Color}");
    }

    private void BroadcastToRoom(string room, MSG msg, Receiver? except)
    {
        lock (_lock)
        {
            foreach (var c in _clients.Where(c => c.Username != null && c.JoinedRooms.Contains(room) && c != except))
            {
                try { c.Transfer.Send(msg); } catch { }
            }
        }
    }

    private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        _running = false;
        _listener?.Stop();
        lock (_lock)
        {
            foreach (var c in _clients)
                try { c.Transfer.Close(); } catch { }
        }
    }
}
