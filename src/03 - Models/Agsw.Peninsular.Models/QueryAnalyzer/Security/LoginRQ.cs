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
	[XmlRoot("LoginRQ", Namespace = "http://agsw.es/queryanalyzer/models/security")]
    [DataContract, Serializable]
	public class LoginRQ
    {
        [XmlAttribute, DataMember(Name = "account", EmitDefaultValue = false)]
		public string Account { get; set; }

        [XmlAttribute, DataMember(Name = "password", EmitDefaultValue = false)]
        public string Password { get; set; }

        [XmlAttribute, DataMember(Name = "deviceId", EmitDefaultValue = false)]
		public Guid DeviceId { get; set; }

        [XmlAttribute, DataMember(Name = "description", EmitDefaultValue = false)]
		public string Description { get; set; }
	}
}
