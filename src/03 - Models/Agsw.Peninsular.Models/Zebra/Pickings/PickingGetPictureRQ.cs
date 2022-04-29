/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Zebra.Pickings
{
    [XmlRoot("PickingGetPictureRQ", Namespace = "http://agsw.es/peninsular/models/zebra/pickings")]
    [DataContract, Serializable]
	public class PickingGetPictureRQ
	{
		[XmlAttribute, DataMember(Name = "id_Picking", EmitDefaultValue = false)]
		public Guid Id_Picking { get; set; }

		[XmlAttribute, DataMember(Name = "picture", EmitDefaultValue = false)]
		public string Picture { get; set; }
	}
}
