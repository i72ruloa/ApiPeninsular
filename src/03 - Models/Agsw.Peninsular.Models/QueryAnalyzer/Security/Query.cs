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
	[XmlRoot("Query", Namespace = "http://agsw.es/queryanalyzer/models/security")]
    [DataContract, Serializable]
	public class Query
	{
        [XmlAttribute, DataMember(Name = "queryId", EmitDefaultValue = false)]
        public Guid QueryId { get; set; }

        [XmlAttribute, DataMember(Name = "description", EmitDefaultValue = false)]
        public string Description { get; set; }

		[XmlAttribute, DataMember(Name = "allowDownload", EmitDefaultValue = false)]
		public bool AllowDownload { get; set; }
	}
}
