/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Requirements
{
    [XmlRoot("Customer", Namespace = "http://agsw.es/peninsular/models/requirements")]
    [DataContract, Serializable]
	public class Customer
	{
		[XmlAttribute, DataMember(Name = "movexId", EmitDefaultValue = false)]
		public int MovexId { get; set; }

		[XmlAttribute, DataMember(Name = "name", EmitDefaultValue = false)]
		public string Name { get; set; }

		[XmlAttribute, DataMember(Name = "country", EmitDefaultValue = false)]
		public string Country { get; set; }

		[XmlAttribute, DataMember(Name = "nif", EmitDefaultValue = false)]
		public string Nif { get; set; }

		[XmlAttribute, DataMember(Name = "status", EmitDefaultValue = false)]
		public string Status { get; set; }
	}
}
