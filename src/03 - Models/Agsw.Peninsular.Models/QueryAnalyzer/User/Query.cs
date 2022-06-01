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
    [XmlRoot("Query", Namespace = "http://agsw.es/peninsular/models/queryanalyzer/users")]
    [DataContract, Serializable]
	public class Query : Audit
	{
        [XmlAttribute, DataMember(Name = "queryId", EmitDefaultValue = false)]
        public Guid QueryId { get; set; }

        [XmlAttribute, DataMember(Name = "description", EmitDefaultValue = false)]
        public string Description { get; set; }

        [XmlAttribute, DataMember(Name = "allowDownload", EmitDefaultValue = false)]
		public bool AllowDownload { get; set; }
	}
}
