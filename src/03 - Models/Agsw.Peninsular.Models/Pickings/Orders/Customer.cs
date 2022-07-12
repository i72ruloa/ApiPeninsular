/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Pickings.Orders
{
    [XmlRoot("Customer", Namespace = "http://agsw.es/peninsular/models/pickings/orders")]
    [DataContract, Serializable]
	public class Customer
	{
		[XmlAttribute, DataMember(Name = "cliente", EmitDefaultValue = false)]
		public string Cliente { get; set; }

		[XmlAttribute, DataMember(Name = "nombre", EmitDefaultValue = false)]
		public string Nombre { get; set; }

		[XmlArray("Pedidos"), XmlArrayItem("Pedido"), DataMember(Name = "pedidos", EmitDefaultValue = false)]
		public List<Order> Pedidos { get; set; }
	}
}
