/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.QueryAnalyzer.Users
{
	[XmlRoot("UserQueryGetByIdRS", Namespace = "http://agsw.es/peninsular/models/queryanalyzer/users")]
	[DataContract, Serializable]
	public sealed class UserQueryGetByIdRS : Response
	{
		[XmlArray("Queries"), XmlArrayItem("Query"), DataMember(Name = "queries", EmitDefaultValue = false)]
		public List<Query> Queries { get; set; }
	}
}
