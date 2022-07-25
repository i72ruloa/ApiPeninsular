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
	public class Customer
    {
        public string Division { get; set; }
        public string Cliente { get; set; }
        public string Nombre { get; set; }
        public decimal Index { get; set; }
        public decimal Suffix { get; set; }

        public string Picking { get; set; }
        public string Kilos { get; set; }
        public string KilosReported { get; set; }

        public List<Order> Pedidos { get; set; }
    }
}
