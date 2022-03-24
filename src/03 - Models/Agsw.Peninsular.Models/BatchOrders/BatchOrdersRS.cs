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
	[XmlRoot("BatchOrdersRS", Namespace = "http://agsw.es/queryanalyzer/models/batchorders")]
	[DataContract, Serializable]
	public sealed class BatchOrdersRS : Response
	{
		[XmlAttribute, DataMember(Name = "BachtOrderNumber", EmitDefaultValue = false)]
		public string BachtOrderNumber { get; set; }

		[XmlAttribute, DataMember(Name = "BachtOrderStatus", EmitDefaultValue = false)]
		public string BachtOrderStatus { get; set; }

		[XmlAttribute, DataMember(Name = "OrderNumber", EmitDefaultValue = false)]
		public string OrderNumber { get; set; }
	}
}
