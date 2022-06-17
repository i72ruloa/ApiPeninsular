using System;

namespace Picking.Models.Inventories
{
    public enum InventoryOrigin
    {
        Movex = 0,
        Device = 1
    }

    [Serializable]
	public class Item
    {
        public string Ori { get; set; }
        public string Ticket { get; set; }
        public InventoryOrigin Origin { get; set; }
        public string Articulo { get; set; }
        public string ArticuloDescripcion { get; set; }
        public decimal Medida { get; set; }
        public string AleacionI { get; set; }
        public string AleacionE { get; set; }
        public decimal Kilos { get; set; }
        public string Colada { get; set; }
        public string Pedido { get; set; }
        public int Linea { get; set; }
        public DateTime Fecha { get; set; }
        public string Cliente { get; set; }
        public string ClienteNombre { get; set; }
        public string ClienteFinal { get; set; }
        public string ClienteFinalNombre { get; set; }
        public DateTime Read { get; set; }
        public bool Scanned { get; set; }
    }
}
