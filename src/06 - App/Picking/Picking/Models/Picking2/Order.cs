/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;

namespace Picking.Models.Picking2
{
    [Serializable]
	public class Order
    {
        public string Pedido { get; set; }
        public int Linea { get; set; }
        public string Articulo { get; set; }
        public string ArticuloDescripcion { get; set; }
        public decimal Medida { get; set; }
        public string Almacen { get; set; }
        public string Ubicacion { get; set; }
        public string Ticket { get; set; }
        public string Colada { get; set; }
        public decimal Kilos { get; set; }
        public List<Requirement> Requerimientos { get; set; }

        public string Peso { get; set; }
        public string Requerimiento { get; set; }

        public bool Scanned { get; set; }
        public string TicketReported { get; set; }
        public decimal KilosReported { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
