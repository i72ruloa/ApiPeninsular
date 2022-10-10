/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Inventories
{
    [XmlRoot("InventoryGetByDateRangeRS", Namespace = "http://agsw.es/peninsular/models/inventories")]
    [DataContract, Serializable]
	public class InventoryGetByDateRangeRS : Response
	{
		[XmlArray("Inventories"), XmlArrayItem("Inventory"), DataMember(Name = "inventories", EmitDefaultValue = false)]
		public List<Inventory> Inventories { get; set; }
	}
}
