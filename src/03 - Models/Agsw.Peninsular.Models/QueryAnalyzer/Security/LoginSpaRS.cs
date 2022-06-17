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
	[XmlRoot("LoginSpaRS", Namespace = "http://agsw.es/queryanalyzer/models/security")]
	[DataContract, Serializable]
	public sealed class LoginSpaRS : Response
	{
        [XmlElement, DataMember(Name = "user", EmitDefaultValue = false)]
		public User User { get; set; }

		[XmlArray("Groups"), XmlArrayItem("Group"), DataMember(Name = "groups", EmitDefaultValue = false)]
		public List<Group> Groups { get; set; }
	}
}
