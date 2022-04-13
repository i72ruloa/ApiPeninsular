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
    [XmlRoot("DeliveryGetByPickingRS", Namespace = "http://agsw.es/queryanalyzer/models/zebra/deliveries")]
    [DataContract, Serializable]
	public class DeliveryGetByPickingRS : Response
	{
		[XmlArray("Deliveries"), XmlArrayItem("Delivery"), DataMember(Name = "deliveries", EmitDefaultValue = false)]
		public List<Delivery> Deliveries { get; set; }
	}
}
