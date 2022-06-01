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
    [XmlRoot("List", Namespace = "http://agsw.es/peninsular/models/requirements")]
    [DataContract, Serializable]
	public class List
	{
		[XmlAttribute, DataMember(Name = "listId", EmitDefaultValue = false)]
		public Guid ListId { get; set; }

		[XmlAttribute, DataMember(Name = "description", EmitDefaultValue = false)]
		public string Description { get; set; }
	}
}
