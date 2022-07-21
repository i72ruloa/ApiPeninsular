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
	[XmlRoot("OrderGetByConoWhloRQ", Namespace = "http://agsw.es/peninsular/models/pickings/orders")]
	[DataContract, Serializable]
	public class OrderGetByConoWhloRQ
	{
		[XmlAttribute, DataMember(Name = "pickingId", EmitDefaultValue = false)]
		public int PickingId { get; set; }

		[XmlAttribute, DataMember(Name = "whlo", EmitDefaultValue = false)]
		public string Whlo { get; set; }
	}
}
