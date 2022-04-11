/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.RawMaterials.Data.Entities
{
	public class ZebraPickingTicket
	{
        public ZebraPicking Picking { get; set; }
        public string ProposedTicket { get; set; }
        public string Cuno { get; set; }
        public string Orno { get; set; }
        public int Dlix { get; set; }
        public int Ponr { get; set; }
        public string Itno { get; set; }
        public string Bref { get; set; }
        public decimal Trqt { get; set; }
        public string ChargedTicket { get; set; }
    }
}
