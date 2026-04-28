using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Windows.Media.Imaging;

namespace Waldwunder
{
    public class ImgPath
    {
        public string Name { get; set; }
        public string Path { get; set; }
    }

    public class ReturnDialog
    {
        public List<ImgPath> imgPath { get; set; }
        public string name { get; set; }
        public string desc { get; set; }
        public string Type { get; set; }
        public string provinz {  get; set; }
        public double lat { get; set; }
        public double lon { get; set; }

    }

    public class Bild
    {
        public BitmapSource bild { get; set; }
    }
}
