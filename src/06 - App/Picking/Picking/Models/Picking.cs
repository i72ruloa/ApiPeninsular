using System;
using System.Collections.Generic;
using Peninsular.Api.Client.Models.Zebra;

namespace Picking.Models
{
	public enum Status
	{
		Ready = 0,
		Changed = 1,
		Delete = 2
	}

	[Serializable]
	public class Picking
	{
		public Guid Id { get; set; }
		public string Transporter { get; set; }
		public string Plate { get; set; }
		public string Nif { get; set; }
		public string Device { get; set; }

		public List<Delivery> Deliveries { get; set; }
		public List<byte[]> Pictures { get; set; }
		public List<PickingLog> Logs { get; set; }

		public Status Status { get; set; }
	}
}
