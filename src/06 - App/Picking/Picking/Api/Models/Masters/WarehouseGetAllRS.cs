/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Peninsular.Api.Client.Models.Masters
{
	[XmlRoot("WarehouseGetAllRS", Namespace = "http://agsw.es/peninsular/models/masters")]
	[DataContract, Serializable]
	public class WarehouseGetAllRS : Response
	{
		[XmlArray("Warehouses"), XmlArrayItem("Warehouse"), DataMember(Name = "warehouses", EmitDefaultValue = false)]
		public List<Warehouse> Warehouses { get; set; }
	}
}
