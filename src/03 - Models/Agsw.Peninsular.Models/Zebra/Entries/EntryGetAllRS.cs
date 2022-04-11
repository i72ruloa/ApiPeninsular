/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Zebra.Entries
{
    [XmlRoot("EntryGetAllRS", Namespace = "http://agsw.es/queryanalyzer/models/zebra/entries")]
    [DataContract, Serializable]
	public class EntryGetAllRS : Response
	{
		[XmlArray("Entries"), XmlArrayItem("Entry"), DataMember(Name = "entries", EmitDefaultValue = false)]
		public List<Entry> Entries { get; set; }
	}
}
