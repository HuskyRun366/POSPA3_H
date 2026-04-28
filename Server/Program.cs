// See https://aka.ms/new-console-template for more information
using System.Net;
using System.Net.Sockets;

class Programm : Receiver
{
    Transfer player1;
    Transfer player2;
    public static void Main(string[] args)
    {
        Console.WriteLine("Server started");
        ThreadPool.QueueUserWorkItem((o) =>
        {
            Programm pr = new Programm();
            pr.Start();
            Console.ReadLine();
        });
        Console.ReadLine();
    }

    public void Start()
    {
        TcpListener listener = new TcpListener(IPAddress.Any, 12345);
        listener.Start();
        TcpClient client = listener.AcceptTcpClient();
        player1 = new Transfer(client, this);
        player1.Start();
        TcpClient client2 = listener.AcceptTcpClient();
        player2 = new Transfer(client2, this);
        player2.Start();

        MSG msg = new MSG();
        msg.type = MSGType.Start;
        msg.starter = true;
        player1.Send(msg);
        
        MSG m2 = new MSG();
        m2.type = MSGType.Start;
        m2.starter = false;
        player2.Send(m2);
    }

    public void AddDebugInfo(Transfer t, string m, bool sent)
    {
        
    }

    public void ReceiveMessage(MSG m, Transfer t)
    {

            if(t == player1)
            {
                player2.Send(m);
                return;
            }
            player1.Send(m);
    }

    public void TransferDisconnected(Transfer t)
    {
        Console.WriteLine(t.getIP() + " disconnected");
    }
}
