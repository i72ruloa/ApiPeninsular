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
	[XmlRoot("InventoryUpdDeviceRQ", Namespace = "http://agsw.es/peninsular/models/inventories")]
    [DataContract, Serializable]
	public class InventoryUpdDeviceRQ
	{
		[XmlAttribute, DataMember(Name = "inventoryId", EmitDefaultValue = false)]
		public int InventoryId { get; set; }

		[XmlAttribute, DataMember(Name = "dvice", EmitDefaultValue = false)]
		public string Device { get; set; }
	}
}
