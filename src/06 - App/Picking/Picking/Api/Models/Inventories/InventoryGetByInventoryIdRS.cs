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
	[XmlRoot("InventoryGetByInventoryIdRS", Namespace = "http://agsw.es/peninsular/models/inventories")]
    [DataContract, Serializable]
	public class InventoryGetByInventoryIdRS : Response
	{
		[XmlElement, DataMember(Name = "inventory", EmitDefaultValue = false)]
		public Inventory Inventory { get; set; }
	}
}
