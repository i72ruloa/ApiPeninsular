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
    [XmlRoot("ListValueUpdRQ", Namespace = "http://agsw.es/peninsular/models/requirements")]
    [DataContract, Serializable]
	public class ListValueUpdRQ
	{
		[XmlAttribute, DataMember(Name = "listId", EmitDefaultValue = false)]
		public Guid ListId { get; set; }

		[XmlArray("Values"), XmlArrayItem("Value"), DataMember(Name = "values", EmitDefaultValue = false)]
		public List<ListValue> Values { get; set; }
	}
}
