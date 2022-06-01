/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.QueryAnalyzer.Users
{
	[XmlRoot("UserSetPasswordRQ", Namespace = "http://agsw.es/peninsular/models/queryanalyzer/users")]
    [DataContract, Serializable]
	public class UserSetPasswordRQ
	{
		[XmlAttribute, DataMember(Name = "userId", EmitDefaultValue = false)]
		public Guid UserId { get; set; }

		[XmlAttribute, DataMember(Name = "id", EmitDefaultValue = false)]
		public Guid Id { get; set; }

		[XmlAttribute, DataMember(Name = "password", EmitDefaultValue = false)]
		public string Password { get; set; }
	}
}
