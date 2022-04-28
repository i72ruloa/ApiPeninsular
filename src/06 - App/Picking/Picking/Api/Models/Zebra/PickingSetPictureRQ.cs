/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace Peninsular.Api.Client.Models.Zebra
{
    [XmlRoot("PickingSetPictureRQ", Namespace = "http://agsw.es/peninsular/models/zebra/pickings")]
    [DataContract, Serializable]
	public class PickingSetPictureRQ
	{
		[XmlAttribute, DataMember(Name = "id_Picking", EmitDefaultValue = false)]
		public Guid Id_Picking { get; set; }

		[XmlAttribute, DataMember(Name = "picture", EmitDefaultValue = false)]
		public byte[] Picture { get; set; }
    }
}
