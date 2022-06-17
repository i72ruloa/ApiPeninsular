using System;
using System.Collections.Generic;
using Peninsular.Api.Client.Models.Zebra;

namespace Picking.Models.Inventories
{
	public enum Status
	{
		Ready = 0,
		Changed = 1,
		Delete = 2
	}

	[Serializable]
	public class Inventory
	{
		public int InventoryId { get; set; }
		public string Warehouse { get; set; }
		public string Date { get; set; }
		public List<Group> Groups { get; set; }
		public Status Status { get; set; }
	}
}
