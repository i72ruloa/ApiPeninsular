/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Zebra.Entries
{
    [XmlRoot("EntryGetAllRQ", Namespace = "http://agsw.es/queryanalyzer/models/zebra/entries")]
    [DataContract, Serializable]
	public class EntryGetAllRQ
	{
	}
}
