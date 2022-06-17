/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.QueryAnalyzer.Users
{
    [XmlRoot("Group", Namespace = "http://agsw.es/peninsular/models/queryanalyzer/users")]
    [DataContract, Serializable]
	public class Group : Audit
	{
        [XmlAttribute, DataMember(Name = "groupId", EmitDefaultValue = false)]
        public Guid GroupId { get; set; }

        [XmlAttribute, DataMember(Name = "name", EmitDefaultValue = false)]
        public string Name { get; set; }
	}
}
