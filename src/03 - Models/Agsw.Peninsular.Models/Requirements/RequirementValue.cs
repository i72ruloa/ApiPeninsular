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
    [XmlRoot("RequirementValue", Namespace = "http://agsw.es/peninsular/models/requirements")]
    [DataContract, Serializable]
	public class RequirementValue
	{
		[XmlAttribute, DataMember(Name = "index", EmitDefaultValue = false)]
		public int Index { get; set; }

		[XmlAttribute, DataMember(Name = "value1", EmitDefaultValue = false)]
		public string Value1 { get; set; }

		[XmlAttribute, DataMember(Name = "value2", EmitDefaultValue = false)]
		public string Value2 { get; set; }
	}
}
