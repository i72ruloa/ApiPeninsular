/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Peninsular.Api.Client.Models.Inventories
{
	[XmlRoot("InventoryUpdStatusRQ", Namespace = "http://agsw.es/peninsular/models/inventories")]
    [DataContract, Serializable]
	public class InventoryUpdStatusRQ
	{
		[XmlAttribute, DataMember(Name = "inventoryId", EmitDefaultValue = false)]
		public int InventoryId { get; set; }

		[XmlAttribute, DataMember(Name = "status", EmitDefaultValue = false)]
		public InventoryStatus Status { get; set; }
	}
}
