/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Peninsular.Api.Client.Models.Picking2
{
	[XmlRoot("PickingGetAvailableRS", Namespace = "http://agsw.es/peninsular/models/picking2/pickings")]
    [DataContract, Serializable]
	public class PickingGetAvailableRS : Response
	{
		[XmlArray("Pickings"), XmlArrayItem("Picking"), DataMember(Name = "pickings", EmitDefaultValue = false)]
		public List<Picking> Pickings { get; set; }
	}
}
