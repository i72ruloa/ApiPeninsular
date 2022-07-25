using System;

namespace Picking.Models
{
	[Serializable]
	public class Ticket
	{
        public string Whlo { get; set; }
        public string Whsl { get; set; }
        public string Bano { get; set; }
		public int Cuno { get; set; }
		public string Bref { get; set; }
        public decimal Trqt { get; set; }
		public string Rprt { get; set; }
		public bool Scanned { get; set; }
        public decimal Reported { get; set; }
        public DateTime Timestamp { get; set; }
	}
}
