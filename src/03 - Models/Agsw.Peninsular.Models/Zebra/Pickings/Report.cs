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
    [XmlRoot("Report", Namespace = "http://agsw.es/peninsular/models/zebra/pickings")]
    [DataContract, Serializable]
	public class Report
	{

		[XmlAttribute, DataMember(Name = "ticket", EmitDefaultValue = false)]
		public string Ticket { get; set; }

		[XmlAttribute, DataMember(Name = "reportTimestamp", EmitDefaultValue = false)]
		public DateTime ReportTimestamp { get; set; }

		[XmlAttribute, DataMember(Name = "reportWeight", EmitDefaultValue = false)]
		public decimal ReportWeight { get; set; }
	}
}
