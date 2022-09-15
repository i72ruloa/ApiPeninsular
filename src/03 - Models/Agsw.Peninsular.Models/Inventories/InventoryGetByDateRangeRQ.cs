/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Inventories
{
    [XmlRoot("InventoryGetByDateRangeRQ", Namespace = "http://agsw.es/peninsular/models/inventories")]
    [DataContract, Serializable]
	public class InventoryGetByDateRangeRQ
	{
		[XmlAttribute, DataMember(Name = "dateFrom", EmitDefaultValue = false)]
		public DateTime DateFrom { get; set; }

		[XmlAttribute, DataMember(Name = "dateTo", EmitDefaultValue = false)]
		public DateTime DateTo { get; set; }
	}
}
