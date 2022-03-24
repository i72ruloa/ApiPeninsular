/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/
using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models
{
	[XmlRoot("Audit", Namespace = "http://agsw.es/findandgo/models")]
	[DataContract, Serializable]
	public class Audit
    {
        [XmlAttribute, DataMember(Name = "CreatedDate", EmitDefaultValue = false)]
		public DateTime CreatedDate { get; set; }

        [XmlAttribute, DataMember(Name = "CreatedUser", EmitDefaultValue = false)]
		public string CreatedUser { get; set; }

        [XmlAttribute, DataMember(Name = "UpdatedDate", EmitDefaultValue = false)]
		public DateTime? UpdatedDate { get; set; }

        [XmlAttribute, DataMember(Name = "UpdatedUser", EmitDefaultValue = false)]
		public string UpdatedUser { get; set; }
    }
}
