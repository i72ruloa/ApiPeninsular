/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using Agsw.Peninsular.Models.Enums;

namespace Agsw.Peninsular.Models.Inventories
{
    [XmlRoot("InventoryNewRS", Namespace = "http://agsw.es/peninsular/models/inventories")]
    [DataContract, Serializable]
	public class InventoryNewRS : Response
	{
		[XmlAttribute, DataMember(Name = "inventoryId", EmitDefaultValue = false)]
		public int InventoryId { get; set; }

		[XmlAttribute, DataMember(Name = "warehouse", EmitDefaultValue = false)]
		public string Warehouse { get; set; }

		[XmlAttribute, DataMember(Name = "user", EmitDefaultValue = false)]
		public string User { get; set; }

		[XmlAttribute, DataMember(Name = "createdDate", EmitDefaultValue = false)]
		public DateTime CreatedDate { get; set; }

		[XmlAttribute, DataMember(Name = "closedDate", EmitDefaultValue = false)]
		public DateTime ClosedDate { get; set; }

		[XmlAttribute, DataMember(Name = "device", EmitDefaultValue = false)]
		public string Device { get; set; }

		[XmlAttribute, DataMember(Name = "status", EmitDefaultValue = false)]
		public InventoryStatus InventoryStatus { get; set; }

		[XmlArray("Items"), XmlArrayItem("Item"), DataMember(Name = "items", EmitDefaultValue = false)]
		public List<TICKET> Items { get; set; }
	}
}
