/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Xml.Serialization;
using Agsw.Peninsular.Models.Enums;

namespace Agsw.Peninsular.Models.QueryAnalyzer.Users
{
    [XmlRoot("UserAddRQ", Namespace = "http://agsw.es/peninsular/models/queryanalyzer/users")]
    [DataContract, Serializable]
	public class UserAddRQ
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

		[XmlAttribute, DataMember(Name = "status", EmitDefaultValue = false), JsonConverter(typeof(JsonStringEnumConverter))]
		public UserStatus Status { get; set; }
	}
}
