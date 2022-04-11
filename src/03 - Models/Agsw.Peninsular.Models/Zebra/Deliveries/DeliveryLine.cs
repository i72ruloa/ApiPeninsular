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
    [XmlRoot("DeliveryLine", Namespace = "http://agsw.es/queryanalyzer/models/zebra/deliveries")]
    [DataContract, Serializable]
	public class DeliveryLine
	{
		[XmlAttribute, DataMember(Name = "ponr", EmitDefaultValue = false)]
		public decimal Ponr { get; set; }

		[XmlAttribute, DataMember(Name = "itno", EmitDefaultValue = false)]
		public string Itno { get; set; }

		[XmlArray("Tickets"), XmlArrayItem("Ticket"), DataMember(Name = "tickets", EmitDefaultValue = false)]
		public List<Ticket> Tickets { get; set; }
	}
}
