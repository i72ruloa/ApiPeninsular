/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using Agsw.Peninsular.Models.Enums;

namespace Agsw.Peninsular.Data.Entities.INV
{
	public class InventoryItem
    {
        public Inventory Inventory { get; set; }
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
	}
}
