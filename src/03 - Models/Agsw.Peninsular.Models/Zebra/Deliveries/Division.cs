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
    [XmlRoot("Division", Namespace = "http://agsw.es/queryanalyzer/models/zebra/deliveries")]
    [DataContract, Serializable]
	public class Division
	{
		[XmlAttribute, DataMember(Name = "divi", EmitDefaultValue = false)]
		public string Divi { get; set; }

		[XmlAttribute, DataMember(Name = "conm", EmitDefaultValue = false)]
		public string Conm { get; set; }

		[XmlArray("Customers"), XmlArrayItem("Customer"), DataMember(Name = "customers", EmitDefaultValue = false)]
		public List<Customer> Customers { get; set; }
	}
}
