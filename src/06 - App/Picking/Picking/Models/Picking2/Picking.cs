using System;
using System.Collections.Generic;
using Peninsular.Api.Client.Models.Picking2;

namespace Picking.Models.Picking2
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
		public int PickingId { get; set; }
		public string Warehouse { get; set; }
		public string Weight { get; set; }
		public string Device { get; set; }

		public List<Customer> Customers { get; set; }
		public List<PickingLog> Logs { get; set; }

		public Status Status { get; set; }
	}
}
