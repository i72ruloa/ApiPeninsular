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
	[XmlRoot("UserGetAllRS", Namespace = "http://agsw.es/peninsular/models/queryanalyzer/users")]
	[DataContract, Serializable]
	public sealed class UserGetAllRS : Response
	{
		[XmlArray("Users"), XmlArrayItem("User"), DataMember(Name = "users", EmitDefaultValue = false)]
		public List<User> Users { get; set; }
	}
}
