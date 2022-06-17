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
	[XmlRoot("InventoryGetTicketRQ", Namespace = "http://agsw.es/peninsular/models/inventories")]
    [DataContract, Serializable]
	public class InventoryGetTicketRQ
	{
		[XmlAttribute, DataMember(Name = "warehouse", EmitDefaultValue = false)]
		public string Warehouse { get; set; }

		[XmlAttribute, DataMember(Name = "ticket", EmitDefaultValue = false)]
		public string Ticket { get; set; }
	}
}
