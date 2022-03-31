/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.BatchOrders
{
    [XmlRoot("BatchOrdersRQ", Namespace = "http://agsw.es/queryanalyzer/models/batchorders")]
    [DataContract, Serializable]
	public class BatchOrdersRQ
	{
		[XmlAttribute, DataMember(Name = "User", EmitDefaultValue = false)]
		public string User { get; set; }

		[XmlAttribute, DataMember(Name = "Company", EmitDefaultValue = false)]
		public decimal Company { get; set; }

		[XmlAttribute, DataMember(Name = "Division", EmitDefaultValue = false)]
		public string Division { get; set; }

		[XmlAttribute, DataMember(Name = "Facility", EmitDefaultValue = false)]
		public string Facility { get; set; }

		[XmlAttribute, DataMember(Name = "Customer", EmitDefaultValue = false)]
		public string Customer { get; set; }

		[XmlAttribute, DataMember(Name = "OrderDate", EmitDefaultValue = false)]
		public DateTime OrderDate { get; set; }

		[XmlAttribute, DataMember(Name = "DeliveryAddress", EmitDefaultValue = false)]
		public string DeliveryAddress { get; set; }

		[XmlAttribute, DataMember(Name = "DeliveryDate", EmitDefaultValue = false)]
		public DateTime DeliveryDate { get; set; }

		[XmlAttribute, DataMember(Name = "OrderType", EmitDefaultValue = false)]
		public string OrderType { get; set; }

		[XmlAttribute, DataMember(Name = "Warehouse", EmitDefaultValue = false)]
		public string Warehouse { get; set; }

		[XmlAttribute, DataMember(Name = "CustomerOrder", EmitDefaultValue = false)]
		public string CustomerOrder { get; set; }

		[XmlArray("Lines"), XmlArrayItem("Line"), DataMember(Name = "Lines", EmitDefaultValue = false)]
		public List<Line> Lines { get; set; }
	}
}
