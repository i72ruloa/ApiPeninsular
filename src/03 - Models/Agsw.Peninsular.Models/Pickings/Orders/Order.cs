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
    [XmlRoot("Order", Namespace = "http://agsw.es/peninsular/models/pickings/orders")]
    [DataContract, Serializable]
	public class Order
	{
		[XmlAttribute, DataMember(Name = "pedido", EmitDefaultValue = false)]
		public string Pedido { get; set; }

		[XmlArray("Lineas"), XmlArrayItem("Linea"), DataMember(Name = "lineas", EmitDefaultValue = false)]
		public List<OrderLine> Lineas { get; set; }
	}
}
