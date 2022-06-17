/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Xml.Serialization;
using Agsw.Peninsular.Models.Enums;

namespace Agsw.Peninsular.Models.QueryAnalyzer.Users
{
	[XmlRoot("User", Namespace = "http://agsw.es/findandgo/models/users")]
	[DataContract, Serializable]
	public sealed class User : Audit
	{
		[XmlAttribute, DataMember(Name = "userId", EmitDefaultValue = false)]
		public Guid UserId { get; set; }

		[XmlAttribute, DataMember(Name = "account", EmitDefaultValue = false)]
		public string Account { get; set; }

		[XmlAttribute, DataMember(Name = "firstName", EmitDefaultValue = false)]
		public string FirstName { get; set; }

		[XmlAttribute, DataMember(Name = "lastName", EmitDefaultValue = false)]
		public string LastName { get; set; }

		[XmlAttribute, DataMember(Name = "admin", EmitDefaultValue = false)]
		public bool Admin { get; set; }

		[XmlAttribute, DataMember(Name = "password", EmitDefaultValue = false)]
		public bool Password { get; set; }

		[XmlAttribute, DataMember(Name = "status", EmitDefaultValue = false), JsonConverter(typeof(JsonStringEnumConverter))]
		public UserStatus Status { get; set; }

		[XmlArray("Groups"), XmlArrayItem("Group"), DataMember(Name = "groups", EmitDefaultValue = false)]
		public List<Group> Groups { get; set; }

		[XmlArray("Queries"), XmlArrayItem("Query"), DataMember(Name = "queries", EmitDefaultValue = false)]
		public List<Query> Queries { get; set; }
	}
}
