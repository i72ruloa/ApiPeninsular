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
    [XmlRoot("PickingGetByDateRangeRS", Namespace = "http://agsw.es/peninsular/models/zebra/pickings")]
    [DataContract, Serializable]
	public class PickingGetByDateRangeRS : Response
	{
		[XmlArray("Pickings"), XmlArrayItem("Picking"), DataMember(Name = "pickings", EmitDefaultValue = false)]
		public List<Picking> Pickings { get; set; }
	}
}
