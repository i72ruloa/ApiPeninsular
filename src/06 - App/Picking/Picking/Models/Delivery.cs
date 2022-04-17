using System;
using System.Collections.Generic;

namespace Picking.Models
{
	[Serializable]
	public class Delivery
	{
        public int Cono { get; set; }
        public string Divi { get; set; }
        public int Cuno { get; set; }
        public string cunm { get; set; }
        public string Orno { get; set; }
        public int Dlix { get; set; }

		public List<DeliveryLine> Lines { get; set; }
	}
}
