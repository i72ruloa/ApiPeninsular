/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Pickings.Orders
{
	[XmlRoot("OrderGetByConoWhloRQ", Namespace = "http://agsw.es/peninsular/models/zebra/deliveries")]
    [DataContract, Serializable]
	public class OrderGetByConoWhloRQ
	{
		[XmlAttribute, DataMember(Name = "cono", EmitDefaultValue = false)]
		public decimal Cono { get; set; }

		[XmlAttribute, DataMember(Name = "whlo", EmitDefaultValue = false)]
		public string Whlo { get; set; }
	}
}
