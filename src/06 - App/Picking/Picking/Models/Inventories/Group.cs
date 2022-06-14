using System;
using System.Collections.Generic;

namespace Picking.Models.Inventories
{
    [Serializable]
	public class Group
    {
        public string Medida { get; set; }
        public string Cantida { get; set; }
        public string Kilos { get; set; }
        public string Leidos { get; set; }
        public string SinLeer { get; set; }
        public string Nuevos { get; set; }
        public List<Item> Articulos { get; set; }
    }
}
