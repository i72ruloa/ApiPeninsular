/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Peninsular.Api.Client.Models.Picking2
{
	[XmlRoot("PickingGetByPickingIdRQ", Namespace = "http://agsw.es/peninsular/models/picking2/pickings")]
    [DataContract, Serializable]
	public class PickingGetByPickingIdRQ
	{
		[XmlAttribute, DataMember(Name = "pickingId", EmitDefaultValue = false)]
		public int PickingId { get; set; }
	}
}
