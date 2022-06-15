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
	[XmlRoot("UserAuthorizationGetByIdRS", Namespace = "http://agsw.es/peninsular/models/queryanalyzer/users")]
	[DataContract, Serializable]
	public sealed class UserAuthorizationGetByIdRS : Response
	{
		[XmlArray("Authorizations"), XmlArrayItem("Authorization"), DataMember(Name = "authorizations", EmitDefaultValue = false)]
		public List<Authorization> Authorizations { get; set; }
	}
}
