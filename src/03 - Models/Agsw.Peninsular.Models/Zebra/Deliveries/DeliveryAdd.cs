/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Zebra.Deliveries
{
    [XmlRoot("DeliveryAdd", Namespace = "http://agsw.es/queryanalyzer/models/zebra/deliveries")]
    [DataContract, Serializable]
	public class DeliveryAdd
	{
		[XmlAttribute, DataMember(Name = "divi", EmitDefaultValue = false)]
		public string Divi { get; set; }

		[XmlAttribute, DataMember(Name = "cuno", EmitDefaultValue = false)]
		public int Cuno { get; set; }

		[XmlAttribute, DataMember(Name = "orno", EmitDefaultValue = false)]
		public string Orno { get; set; }

		[XmlAttribute, DataMember(Name = "dlix", EmitDefaultValue = false)]
		public int Dlix { get; set; }

		[XmlAttribute, DataMember(Name = "ponr", EmitDefaultValue = false)]
		public int Ponr { get; set; }

		[XmlAttribute, DataMember(Name = "itno", EmitDefaultValue = false)]
		public string Itno { get; set; }

		[XmlAttribute, DataMember(Name = "bono", EmitDefaultValue = false)]
		public string Bono { get; set; }

		[XmlAttribute, DataMember(Name = "bref", EmitDefaultValue = false)]
		public string Bref { get; set; }

		[XmlAttribute, DataMember(Name = "trqt", EmitDefaultValue = false)]
		public decimal Trqt { get; set; }
	}
}
