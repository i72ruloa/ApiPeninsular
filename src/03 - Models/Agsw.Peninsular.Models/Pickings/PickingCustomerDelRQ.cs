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
    [XmlRoot("PickingCustomerDelRQ", Namespace = "http://agsw.es/peninsular/models/pickings")]
    [DataContract, Serializable]
	public class PickingCustomerDelRQ
	{
		[XmlAttribute, DataMember(Name = "pickingId", EmitDefaultValue = false)]
		public int PickingId { get; set; }

		[XmlAttribute, DataMember(Name = "division", EmitDefaultValue = false)]
		public string Division { get; set; }

		[XmlAttribute, DataMember(Name = "cliente", EmitDefaultValue = false)]
		public string Cliente { get; set; }

		[XmlAttribute, DataMember(Name = "index", EmitDefaultValue = false)]
		public decimal Index { get; set; }

		[XmlAttribute, DataMember(Name = "suffix", EmitDefaultValue = false)]
		public decimal Suffix { get; set; }
	}
}
