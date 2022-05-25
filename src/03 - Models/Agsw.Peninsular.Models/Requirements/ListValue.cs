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
    [XmlRoot("ListValue", Namespace = "http://agsw.es/peninsular/models/requirements")]
    [DataContract, Serializable]
	public class ListValue
	{
		[XmlAttribute, DataMember(Name = "valueId", EmitDefaultValue = false)]
		public Guid ValueId { get; set; }

		[XmlAttribute, DataMember(Name = "sequence", EmitDefaultValue = false)]
		public int Sequence { get; set; }

		[XmlAttribute, DataMember(Name = "reference", EmitDefaultValue = false)]
		public string Reference { get; set; }

		[XmlAttribute, DataMember(Name = "description", EmitDefaultValue = false)]
		public string Description { get; set; }
	}
}
