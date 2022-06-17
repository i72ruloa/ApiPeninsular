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
    [XmlRoot("Group", Namespace = "http://agsw.es/peninsular/models/queryanalyzer/users")]
    [DataContract, Serializable]
	public class Authorization 
	{
        [XmlAttribute, DataMember(Name = "sequence", EmitDefaultValue = false)]
        public int Sequence { get; set; }

        [XmlAttribute, DataMember(Name = "function", EmitDefaultValue = false)]
        public string Function { get; set; }
	}
}
