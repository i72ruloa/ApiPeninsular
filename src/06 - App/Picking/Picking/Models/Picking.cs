using System;

namespace Picking.Models
{
    public class Picking
	{
        public Guid Id { get; set; }
        public string Transporter { get; set; }
        public string Plate { get; set; }
        public string Nif { get; set; }
	}
}
