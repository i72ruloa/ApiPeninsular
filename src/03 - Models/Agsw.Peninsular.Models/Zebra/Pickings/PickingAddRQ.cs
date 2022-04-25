/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Zebra.Pickings
{
    [XmlRoot("PickingAddRQ", Namespace = "http://agsw.es/peninsular/models/zebra/pickings")]
    [DataContract, Serializable]
	public class PickingAddRQ
	{
		[XmlAttribute, DataMember(Name = "id_Entry", EmitDefaultValue = false)]
		public int Id_Entry { get; set; }

		[XmlAttribute, DataMember(Name = "user", EmitDefaultValue = false)]
		public string User { get; set; }
	}
}
