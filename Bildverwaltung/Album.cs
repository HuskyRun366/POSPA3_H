using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Bildverwaltung
{
    public class ImgPathCollection : ObservableCollection<ImgPath> { }

    public class Album
    {
        public ImgPathCollection Images { get; set; } = [];
        public string Name { get; set; } = "";
    }
}
