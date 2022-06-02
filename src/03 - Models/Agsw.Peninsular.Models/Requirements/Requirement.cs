/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Requirements
{
    [XmlRoot("Requirement", Namespace = "http://agsw.es/peninsular/models/requirements")]
    [DataContract, Serializable]
	public class Requirement
	{
		[XmlAttribute, DataMember(Name = "customer", EmitDefaultValue = false)]
		public int Customer { get; set; }

		[XmlAttribute, DataMember(Name = "configurationId", EmitDefaultValue = false)]
		public Guid ConfigurationId { get; set; }

		[XmlElement, DataMember(Name = "item", EmitDefaultValue = false)]
		public Item Item { get; set; }

		[XmlAttribute, DataMember(Name = "transport", EmitDefaultValue = false)]
		public string Transport { get; set; }

		[XmlAttribute, DataMember(Name = "order", EmitDefaultValue = false)]
		public string Order { get; set; }

		[XmlElement, DataMember(Name = "extension", EmitDefaultValue = false)]
		public Extension Extension { get; set; }

		[XmlArray("Values"), XmlArrayItem("Value"), DataMember(Name = "values", EmitDefaultValue = false)]
		public List<RequirementValue> Values { get; set; }

		[XmlArray("ListValues"), XmlArrayItem("ListValue"), DataMember(Name = "listValues", EmitDefaultValue = false)]
		public List<ListValue> ListValues { get; set; }
	}
}
