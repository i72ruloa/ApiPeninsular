/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.QueryAnalyzer.Users
{
    [XmlRoot("UserGroupUpdRQ", Namespace = "http://agsw.es/peninsular/models/queryanalyzer/users")]
    [DataContract, Serializable]
	public class UserGroupUpdRQ
	{
		[XmlAttribute, DataMember(Name = "userId", EmitDefaultValue = false)]
		public Guid UserId { get; set; }

		[XmlAttribute, DataMember(Name = "id", EmitDefaultValue = false)]
		public Guid Id { get; set; }

		[XmlArray("Groups"), XmlArrayItem("Group"), DataMember(Name = "groups", EmitDefaultValue = false)]
		public List<Group> Groups { get; set; }
	}
}
