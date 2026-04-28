using LinqToDB;
using LinqToDB.Data;
using LinqToDB.DataProvider.SQLite;
using LinqToDB.Internal.DataProvider.SQLite;
using Models;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

class Server : Receiver
{
    CUsersClemensSourceReposChatServerDbSqliteDb db;
    private TcpListener tcpListener;
    private List<Transfer> clients = new();
    private Dictionary<Transfer, string> roomMap = new();
    public Server()
    {
        
        DataConnection.AddConfiguration("default", "Data Source=db.sqlite", SQLiteTools.GetDataProvider());
        DataConnection.DefaultConfiguration = "default";
        db = new CUsersClemensSourceReposChatServerDbSqliteDb();
    }

    public void Start()
    {
        tcpListener = new TcpListener(IPAddress.Any, 12345);
        tcpListener.Start();
        while (true) { 
            TcpClient client = tcpListener.AcceptTcpClient();
            Transfer trans = new Transfer(client, this);
            clients.Add(trans);
            trans.Start();
        }
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Server started");
        Server server = new Server();
        //ThreadPool.QueueUserWorkItem(server.Start);
        server.Start();
        
    }

    public void ReceiveMessage(MSG m, Transfer t)
    {
        if(m.type == MSGTypes.createRoom)
        {
            Room rom = new Room();
            rom.Name = m.roomName;
            db.Insert<Room>(rom);
        }

        if(m.type == MSGTypes.joinRoom)
        {
            roomMap.Remove(t);
            roomMap.Add(t, m.roomName);
            var querry = from n in db.Nachrichts
                         join rom in db.Rooms on n.RoomId equals rom.Id
                         where rom.Name == m.roomName
                         orderby n.Count ascending
                         select n;

            var list = querry.ToList<Nachricht>();
            foreach (var item in list)
            {
                MSG m1 = new MSG();
                m1.sender = item.Sender;
                m1.nachricht = item.Nachricht1;
                t.Send(m1);
            }

            
        }

        if(m.type == MSGTypes.msg)
        {
            var query = from r in db.Rooms
                        where r.Name == roomMap[t]
                        select r;
            var list = query.FirstOrDefault();
            db.Insert(new Nachricht { Nachricht1 = m.nachricht, Sender = m.sender, RoomId = list.Id });
            foreach (var value in roomMap.Where((s) => s.Value == roomMap[t]))
            {
                if (value.Key != t)
                {
                    value.Key.Send(m);
                }
            }
        }
    }

    public void TransferDisconnected(Transfer t)
    {
        clients.Remove(t);
        string final = t.getIP() + " disconnected";
        Console.WriteLine(final);
    }

    public void AddDebugInfo(Transfer t, string m, bool sent)
    {
        
    }
}

