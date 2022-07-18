/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using Agsw.Peninsular.Models.Enums;

namespace Agsw.Peninsular.Models.Pickings
{
    [XmlRoot("PickingUpdDeviceRQ", Namespace = "http://agsw.es/peninsular/models/pickings")]
    [DataContract, Serializable]
	public class PickingUpdDeviceRQ
	{
		[XmlAttribute, DataMember(Name = "pickingId", EmitDefaultValue = false)]
		public int PickingId { get; set; }

		[XmlAttribute, DataMember(Name = "device", EmitDefaultValue = false)]
		public string Device { get; set; }
	}
}
