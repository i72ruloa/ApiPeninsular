/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Zebra.Pickings
{
    [XmlRoot("PickingGetByDateRQ", Namespace = "http://agsw.es/queryanalyzer/models/zebra/pickings")]
    [DataContract, Serializable]
	public class PickingGetByDateRQ
	{
		[XmlAttribute, DataMember(Name = "date", EmitDefaultValue = false)]
		public DateTime Date { get; set; }
	}
}
