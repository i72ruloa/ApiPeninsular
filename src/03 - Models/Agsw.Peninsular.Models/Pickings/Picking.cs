/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using Agsw.Peninsular.Models.Enums;

namespace Agsw.Peninsular.Models.Pickings
{
	[XmlRoot("Picking", Namespace = "http://agsw.es/peninsular/models/pickings")]
	[DataContract, Serializable]
	public class Picking
	{
		[XmlAttribute, DataMember(Name = "pickingId", EmitDefaultValue = false)]
		public int PickingId { get; set; }

		[XmlAttribute, DataMember(Name = "warehouse", EmitDefaultValue = false)]
		public string Warehouse { get; set; }

		[XmlAttribute, DataMember(Name = "user", EmitDefaultValue = false)]
		public string User { get; set; }

		[XmlAttribute, DataMember(Name = "createdDate", EmitDefaultValue = false)]
		public DateTime CreatedDate { get; set; }

		[XmlAttribute, DataMember(Name = "closedDate", EmitDefaultValue = false)]
		public DateTime ClosedDate { get; set; }

		[XmlAttribute, DataMember(Name = "device", EmitDefaultValue = false)]
		public string Device { get; set; }

		[XmlAttribute, DataMember(Name = "status", EmitDefaultValue = false)]
		public PickingStatus Status { get; set; }

		[XmlAttribute, DataMember(Name = "weight", EmitDefaultValue = false)]
		public decimal Weight { get; set; }

		[XmlArray("Clientes"), XmlArrayItem("Cliente"), DataMember(Name = "clientes", EmitDefaultValue = false)]
		public List<Customer> Clientes { get; set; }
	}
}
