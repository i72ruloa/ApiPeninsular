/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Zebra.Deliveries
{
    [XmlRoot("Delivery", Namespace = "http://agsw.es/queryanalyzer/models/zebra/deliveries")]
    [DataContract, Serializable]
	public class Delivery
	{
		[XmlAttribute, DataMember(Name = "orno", EmitDefaultValue = false)]
		public string Orno { get; set; }

		[XmlAttribute, DataMember(Name = "dlix", EmitDefaultValue = false)]
		public decimal Dlix { get; set; }

		[XmlArray("DeliveryLines"), XmlArrayItem("DeliveryLine"), DataMember(Name = "deliveryLines", EmitDefaultValue = false)]
		public List<DeliveryLine> DeliveryLines { get; set; }
	}
}
