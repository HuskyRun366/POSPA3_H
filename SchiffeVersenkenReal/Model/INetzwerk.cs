using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Net;

namespace SchiffeVersenkenReal.Model
{
    internal class Netzwerk
    {
        private TcpListener listener;
        private TcpClient client;
        private NetworkStream stream;
        public event Action<string> MessageReceived;

        public async Task StartServer(int port)
        {
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            client = await listener.AcceptTcpClientAsync();
            stream = client.GetStream();
        }

        public async Task ConnectClient(string ip, int port)
        {
            client = new TcpClient();
            await client.ConnectAsync(ip, port);
            stream = client.GetStream();
        }

        public async Task SendMessage(string message) {
            byte[] data = Encoding.UTF8.GetBytes(message);
            await stream.WriteAsync(data, 0, data.Length);
        }

        public async Task StartReciving()
        {
            byte[] buffer = new byte[1024];
            while (true)
            {
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (bytesRead == 0) break;

                string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                MessageReceived?.Invoke(message);
            }
        }
    }
}
