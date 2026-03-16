using System.Drawing;
using System;
using System.Net.Sockets;
using System.Xml.Serialization;

namespace NetworkLib
{
    public interface Receiver
    {
        void ReceiveMessage(MSG m, Transfer t);
        void TransferDisconnected(Transfer t);
        void AddDebugInfo(Transfer t, String m, bool sent);
    }
}
