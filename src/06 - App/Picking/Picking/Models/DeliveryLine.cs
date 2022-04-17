using System;
using System.Collections.Generic;

namespace Picking.Models
{
	[Serializable]
	public class DeliveryLine
	{
        public int Ponr { get; set; }
        public string Itno { get; set; }
        public string Fuds { get; set; }

		public List<Ticket> Tickets { get; set; }
	}
}
