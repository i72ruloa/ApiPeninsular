/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.BatchOrders
{
	[XmlRoot("Line", Namespace = "http://agsw.es/findandgo/models/batchorders")]
	[DataContract, Serializable]
	public sealed class Line
	{
		[XmlAttribute, DataMember(Name = "Number", EmitDefaultValue = false)]
		public int Number { get; set; }

		[XmlAttribute, DataMember(Name = "Item", EmitDefaultValue = false)]
		public string Item { get; set; }

		[XmlAttribute, DataMember(Name = "Quantity", EmitDefaultValue = false)]
		public decimal Quantity { get; set; }

		[XmlAttribute, DataMember(Name = "Price", EmitDefaultValue = false)]
		public decimal Price { get; set; }

		[XmlAttribute, DataMember(Name = "Extra", EmitDefaultValue = false)]
		public decimal Extra { get; set; }

		[XmlAttribute, DataMember(Name = "SaleType", EmitDefaultValue = false)]
		public string SaleType { get; set; }

		[XmlAttribute, DataMember(Name = "OrderMetal", EmitDefaultValue = false)]
		public string OrderMetal { get; set; }

		[XmlAttribute, DataMember(Name = "TransAccount", EmitDefaultValue = false)]
		public string TransAccount { get; set; }

		[XmlAttribute, DataMember(Name = "DeliveryDate", EmitDefaultValue = false)]
		public DateTime DeliveryDate { get; set; }

		[XmlAttribute, DataMember(Name = "PlanningDate", EmitDefaultValue = false)]
		public DateTime PlanningDate { get; set; }
		
		[XmlAttribute, DataMember(Name = "Remarks", EmitDefaultValue = false)]
		public string Remarks { get; set; }

		[XmlAttribute, DataMember(Name = "Observations", EmitDefaultValue = false)]
		public string Observations { get; set; }
	}
}
