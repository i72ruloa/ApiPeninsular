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
    [XmlRoot("Delivery", Namespace = "http://agsw.es/peninsular/models/zebra/deliveries")]
    [DataContract, Serializable]
	public class Delivery
	{
		[XmlAttribute, DataMember(Name = "cono", EmitDefaultValue = false)]
		public int Cono { get; set; }

		[XmlAttribute, DataMember(Name = "divi", EmitDefaultValue = false)]
		public string Divi { get; set; }

		[XmlAttribute, DataMember(Name = "cuno", EmitDefaultValue = false)]
		public int Cuno { get; set; }

		[XmlAttribute, DataMember(Name = "cunm", EmitDefaultValue = false)]
		public string Cunm { get; set; }

		[XmlAttribute, DataMember(Name = "orno", EmitDefaultValue = false)]
		public string Orno { get; set; }

		[XmlAttribute, DataMember(Name = "dlix", EmitDefaultValue = false)]
		public int Dlix { get; set; }

		[XmlAttribute, DataMember(Name = "ponr", EmitDefaultValue = false)]
		public int Ponr { get; set; }

		[XmlAttribute, DataMember(Name = "itno", EmitDefaultValue = false)]
		public string Itno { get; set; }

		[XmlAttribute, DataMember(Name = "fuds", EmitDefaultValue = false)]
		public string Fuds { get; set; }

		[XmlAttribute, DataMember(Name = "whlo", EmitDefaultValue = false)]
		public string Whlo { get; set; }

		[XmlAttribute, DataMember(Name = "whsl", EmitDefaultValue = false)]
		public string Whsl { get; set; }

		[XmlAttribute, DataMember(Name = "bano", EmitDefaultValue = false)]
		public string Bano { get; set; }

		[XmlAttribute, DataMember(Name = "bref", EmitDefaultValue = false)]
		public string Bref { get; set; }

		[XmlAttribute, DataMember(Name = "trqt", EmitDefaultValue = false)]
		public decimal Trqt { get; set; }

		[XmlAttribute, DataMember(Name = "reportTimestamp", EmitDefaultValue = false)]
		public DateTime ReportTimestamp { get; set; }

		[XmlAttribute, DataMember(Name = "reportWeight", EmitDefaultValue = false)]
		public decimal ReportWeight { get; set; }
	}
}
