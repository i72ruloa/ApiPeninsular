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
    [XmlRoot("ChangePasswordRQ", Namespace = "http://agsw.es/queryanalyzer/models/security")]
    [DataContract, Serializable]
	public class ChangePasswordRQ
	{
		[XmlAttribute, DataMember(Name = "userId", EmitDefaultValue = false)]
		public Guid UserId { get; set; }

		[XmlAttribute, DataMember(Name = "password", EmitDefaultValue = false)]
		public string Password { get; set; }

		[XmlAttribute, DataMember(Name = "newPassword", EmitDefaultValue = false)]
        public string NewPassword { get; set; }
    }
}
