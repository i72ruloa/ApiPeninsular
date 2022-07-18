/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Pickings
{
    [XmlRoot("PickingNewRQ", Namespace = "http://agsw.es/peninsular/models/pickings")]
    [DataContract, Serializable]
	public class PickingNewRQ
	{
		[XmlAttribute, DataMember(Name = "userId", EmitDefaultValue = false)]
		public Guid UserId { get; set; }

		[XmlAttribute, DataMember(Name = "warehouse", EmitDefaultValue = false)]
		public string Warehouse { get; set; }
	}
}
