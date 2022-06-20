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
    [XmlRoot("InventoryGetByDateRQ", Namespace = "http://agsw.es/peninsular/models/inventories")]
    [DataContract, Serializable]
	public class InventoryGetByDateRQ
	{
		[XmlAttribute, DataMember(Name = "date", EmitDefaultValue = false)]
		public DateTime Date { get; set; }
	}
}
