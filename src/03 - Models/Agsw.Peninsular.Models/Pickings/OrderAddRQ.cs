/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Pickings
{
	[XmlRoot("OrderAddRQ", Namespace = "http://agsw.es/peninsular/models/pickings/orders")]
	[DataContract, Serializable]
	public class OrderAddRQ
	{
		[XmlAttribute, DataMember(Name = "pickingId", EmitDefaultValue = false)]
		public int PickingId { get; set; }

		[XmlArray("Clientes"), XmlArrayItem("Cliente"), DataMember(Name = "clientes", EmitDefaultValue = false)]
		public List<Customer> Clientes { get; set; }
	}
}
