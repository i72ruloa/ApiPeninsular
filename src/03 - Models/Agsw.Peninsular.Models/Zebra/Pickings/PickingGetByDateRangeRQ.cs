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
    [XmlRoot("PickingGetByDateRangeRQ", Namespace = "http://agsw.es/peninsular/models/zebra/pickings")]
    [DataContract, Serializable]
	public class PickingGetByDateRangeRQ
	{
		[XmlAttribute, DataMember(Name = "dateFrom", EmitDefaultValue = false)]
		public DateTime DateFrom { get; set; }

		[XmlAttribute, DataMember(Name = "dateTo", EmitDefaultValue = false)]
		public DateTime DateTo { get; set; }
	}
}
