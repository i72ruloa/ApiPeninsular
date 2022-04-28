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
    [XmlRoot("PickingGetPicturesRS", Namespace = "http://agsw.es/peninsular/models/zebra/pickings")]
    [DataContract, Serializable]
	public class PickingGetPicturesRS : Response
	{
		[XmlArray("Pictures"), XmlArrayItem("Picture"), DataMember(Name = "pictures", EmitDefaultValue = false)]
		public List<byte[]> Pictures { get; set; }
	}
}
