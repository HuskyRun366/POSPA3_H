using System;
using System.Xml.Serialization;

namespace NetworkLib
{
    public class MSG
    {
        public enum Type { NEW, PICK, SAVE, EXPLODE, None };

        public Type type = Type.None;
        public int x = -1;
        public int y = -1;
        public int size = -1;
        public int mines = -1;
        public int gameNumber = -1;
        public int value = -1;
    }
}
