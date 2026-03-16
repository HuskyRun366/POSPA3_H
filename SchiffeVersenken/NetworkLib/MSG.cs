using System.Drawing;
using System;
using System.Net.Sockets;
using System.Xml.Serialization;

namespace NetworkLib
{
    public class MSG
    {
        public enum Type { Spielerwahl, Zug, Antwort, Bereit, AlleDa, None };

        public Type type = Type.None;
        public int x = -1;
        public int y = -1;

        public bool? hit = null;

        public string message;

        public bool duBistStart = false;

        public bool youWin = false;
    }

}
