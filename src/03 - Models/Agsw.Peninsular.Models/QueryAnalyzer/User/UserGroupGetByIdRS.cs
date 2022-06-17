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
	[XmlRoot("UserGroupGetByIdRS", Namespace = "http://agsw.es/peninsular/models/queryanalyzer/users")]
	[DataContract, Serializable]
	public sealed class UserGroupGetByIdRS : Response
	{
		[XmlArray("Groups"), XmlArrayItem("Group"), DataMember(Name = "groups", EmitDefaultValue = false)]
		public List<Group> Groups { get; set; }
	}
}
