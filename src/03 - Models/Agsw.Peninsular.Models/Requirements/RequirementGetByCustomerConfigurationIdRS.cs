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
    [XmlRoot("RequirementGetByCustomerConfigurationIdRS", Namespace = "http://agsw.es/peninsular/models/requirements")]
    [DataContract, Serializable]
	public class RequirementGetByCustomerConfigurationIdRS : Response
	{
		[XmlElement, DataMember(Name = "extension", EmitDefaultValue = false)]
		public Extension Extension { get; set; }

		[XmlArray("Values"), XmlArrayItem("Value"), DataMember(Name = "values", EmitDefaultValue = false)]
		public List<RequirementValue> Values { get; set; }

		[XmlArray("ListValues"), XmlArrayItem("ListValue"), DataMember(Name = "listValues", EmitDefaultValue = false)]
		public List<ListValue> ListValues { get; set; }
	}
}
