/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Peninsular.Data.Entities.PKG
{
	public class Picking2Item
	{
        public Picking Picking { get; set; }
        public string Ticket { get; set; }
		public string Division { get; set; }
		public string Cliente { get; set; }
		public string ClienteNombre { get; set; }
		public int Index { get; set; }
		public int Suffix { get; set; }
		public string Pedido { get; set; }
		public int Linea { get; set; }
		public string Articulo { get; set; }
		public string ArticuloDescripcion { get; set; }
		public decimal Medida { get; set; }
		public string Almacen { get; set; }
		public string Ubicacion { get; set; }
		public string Colada { get; set; }
		public decimal Kilos { get; set; }
        public DateTime Read { get; set; }
		public string TicketLeido { get; set; }
	}
}
