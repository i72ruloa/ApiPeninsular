/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.QueryAnalyzer.Security
{
	[XmlRoot("LoginRS", Namespace = "http://agsw.es/queryanalyzer/models/security")]
	[DataContract, Serializable]
	public sealed class LoginRS : Response
	{
        [XmlElement, DataMember(Name = "user", EmitDefaultValue = false)]
		public User User { get; set; }
	}
}
