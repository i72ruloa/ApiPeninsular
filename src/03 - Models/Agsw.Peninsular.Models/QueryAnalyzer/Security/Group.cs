/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.QueryAnalyzer.Security
{
	[XmlRoot("Group", Namespace = "http://agsw.es/findandgo/models/security")]
	[DataContract, Serializable]
	public sealed class Group
	{
		[XmlAttribute, DataMember(Name = "groupId", EmitDefaultValue = false)]
		public Guid GroupId { get; set; }

		[XmlAttribute, DataMember(Name = "name", EmitDefaultValue = false)]
		public string Name { get; set; }

		[XmlArray("Queries"), XmlArrayItem("Query"), DataMember(Name = "queries", EmitDefaultValue = false)]
		public List<Query> Queries { get; set; }
	}
}
