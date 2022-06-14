/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Peninsular.Api.Client.Models.Inventories
{
	[XmlRoot("InventoryGetAvailableRS", Namespace = "http://agsw.es/peninsular/models/inventories")]
    [DataContract, Serializable]
	public class InventoryGetAvailableRS : Response
	{
		[XmlArray("Inventories"), XmlArrayItem("Inventory"), DataMember(Name = "inventories", EmitDefaultValue = false)]
		public List<Inventory> Inventories { get; set; }
	}
}
