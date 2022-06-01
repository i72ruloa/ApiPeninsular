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
    [XmlRoot("RequirementUpdRQ", Namespace = "http://agsw.es/peninsular/models/requirements")]
    [DataContract, Serializable]
	public class RequirementUpdRQ
	{
		[XmlAttribute, DataMember(Name = "customer", EmitDefaultValue = false)]
		public int Customer { get; set; }

		[XmlAttribute, DataMember(Name = "configurationId", EmitDefaultValue = false)]
		public Guid ConfigurationId { get; set; }

		[XmlArray("Values"), XmlArrayItem("Value"), DataMember(Name = "values", EmitDefaultValue = false)]
		public List<RequirementValue> Values { get; set; }
	}
}
