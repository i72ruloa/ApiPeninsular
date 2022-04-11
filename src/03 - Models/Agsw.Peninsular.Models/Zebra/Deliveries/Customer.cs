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
    [XmlRoot("Customer", Namespace = "http://agsw.es/queryanalyzer/models/zebra/deliveries")]
    [DataContract, Serializable]
	public class Customer
	{
		[XmlAttribute, DataMember(Name = "cuno", EmitDefaultValue = false)]
		public string Cuno { get; set; }

		[XmlAttribute, DataMember(Name = "cunm", EmitDefaultValue = false)]
		public string Cunm { get; set; }

		[XmlArray("Deliveries"), XmlArrayItem("Delivery"), DataMember(Name = "deliveries", EmitDefaultValue = false)]
		public List<Delivery> Deliveries { get; set; }
	}
}
