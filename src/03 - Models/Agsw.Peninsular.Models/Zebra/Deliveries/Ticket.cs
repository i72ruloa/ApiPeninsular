/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Zebra.Deliveries
{
    [XmlRoot("Ticket", Namespace = "http://agsw.es/queryanalyzer/models/zebra/deliveries")]
    [DataContract, Serializable]
	public class Ticket
	{
		[XmlAttribute, DataMember(Name = "bano", EmitDefaultValue = false)]
		public string Bano { get; set; }

		[XmlAttribute, DataMember(Name = "bref", EmitDefaultValue = false)]
		public string Bref { get; set; }

		[XmlAttribute, DataMember(Name = "trqt", EmitDefaultValue = false)]
		public decimal Trqt { get; set; }
	}
}
