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
	[XmlRoot("User", Namespace = "http://agsw.es/findandgo/models/security")]
	[DataContract, Serializable]
	public sealed class User : Audit
	{
		[XmlAttribute, DataMember(Name = "userId", EmitDefaultValue = false)]
		public Guid UserId { get; set; }

		[XmlAttribute, DataMember(Name = "account", EmitDefaultValue = false)]
		public string Account { get; set; }

		[XmlAttribute, DataMember(Name = "name", EmitDefaultValue = false)]
		public string Name { get; set; }

		[XmlArray("Authorizations"), XmlArrayItem("Authorization"), DataMember(Name = "authorizations", EmitDefaultValue = false)]
		public List<Authorization> Authorizations { get; set; }
	}
}
