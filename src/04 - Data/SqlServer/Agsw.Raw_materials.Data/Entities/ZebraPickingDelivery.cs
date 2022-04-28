/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.RawMaterials.Data.Entities
{
	public class ZebraPickingDelivery
	{
        public ZebraPicking Picking { get; set; }
        public int Cono { get; set; }
        public string Divi { get; set; }
		public int Cuno { get; set; }
        public string Cunm { get; set; }
        public string Orno { get; set; }
        public int Dlix { get; set; }
        public int Ponr { get; set; }
        public string Itno { get; set; }
        public string Fuds { get; set; }
        public string Whlo { get; set; }
        public string Whsl { get; set; }
        public string Bano { get; set; }
        public string Bref { get; set; }
		public decimal Trqt { get; set; }
        public DateTime ReportTimestamp { get; set; }
        public decimal ReportWeight { get; set; }
	}
}
