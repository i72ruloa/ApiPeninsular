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
    [XmlRoot("DeliveryAddRQ", Namespace = "http://agsw.es/queryanalyzer/models/zebra/deliveries")]
    [DataContract, Serializable]
	public class DeliveryAddRQ
	{
		[XmlAttribute, DataMember(Name = "Id_Picking", EmitDefaultValue = false)]
		public Guid Id_Picking { get; set; }

		[XmlArray("Deliveries"), XmlArrayItem("Delivery"), DataMember(Name = "deliveries", EmitDefaultValue = false)]
		public List<DeliveryAdd> Deliveries { get; set; }
	}
}
