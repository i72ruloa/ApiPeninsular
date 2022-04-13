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
    [XmlRoot("DeliveryDelByPickingDeliveryRQ", Namespace = "http://agsw.es/queryanalyzer/models/zebra/deliveries")]
    [DataContract, Serializable]
	public class DeliveryDelByPickingDeliveryRQ
	{
		[XmlAttribute, DataMember(Name = "Id_Picking", EmitDefaultValue = false)]
		public Guid Id_Picking { get; set; }

		[XmlAttribute, DataMember(Name = "cono", EmitDefaultValue = false)]
		public int Cono { get; set; }

		[XmlAttribute, DataMember(Name = "divi", EmitDefaultValue = false)]
		public string Divi { get; set; }

		[XmlAttribute, DataMember(Name = "cuno", EmitDefaultValue = false)]
		public int Cuno { get; set; }

		[XmlAttribute, DataMember(Name = "orno", EmitDefaultValue = false)]
		public string Orno { get; set; }

		[XmlAttribute, DataMember(Name = "dlix", EmitDefaultValue = false)]
		public int Dlix { get; set; }
	}
}
