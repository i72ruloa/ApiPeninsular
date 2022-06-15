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
	[XmlRoot("LoginSpaRQ", Namespace = "http://agsw.es/queryanalyzer/models/security")]
    [DataContract, Serializable]
	public class LoginSpaRQ
    {
        [XmlAttribute, DataMember(Name = "account", EmitDefaultValue = false)]
		public string Account { get; set; }

        [XmlAttribute, DataMember(Name = "password", EmitDefaultValue = false)]
        public string Password { get; set; }

	}
}
