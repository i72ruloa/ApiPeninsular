/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Xml.Serialization;
using Agsw.Peninsular.Models.Enums;

namespace Agsw.Peninsular.Models.Zebra.Pickings
{
    [XmlRoot("PickingUpdStatusRQ", Namespace = "http://agsw.es/peninsular/models/zebra/pickings")]
    [DataContract, Serializable]
	public class PickingUpdStatusRQ
	{
		[XmlAttribute, DataMember(Name = "id_Picking", EmitDefaultValue = false)]
		public Guid Id_Picking { get; set; }

		[XmlAttribute, DataMember(Name = "status", EmitDefaultValue = false), JsonConverter(typeof(JsonStringEnumConverter))]
		public ZebraPickingStatus Status { get; set; }
	}
}
