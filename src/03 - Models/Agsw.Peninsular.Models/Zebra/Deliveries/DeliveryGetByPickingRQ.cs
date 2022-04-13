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
    [XmlRoot("DeliveryGetByPickingRQ", Namespace = "http://agsw.es/queryanalyzer/models/zebra/deliveries")]
    [DataContract, Serializable]
	public class DeliveryGetByPickingRQ
	{
		[XmlAttribute, DataMember(Name = "id_Picking", EmitDefaultValue = false)]
		public Guid Id_Picking { get; set; }
	}
}
