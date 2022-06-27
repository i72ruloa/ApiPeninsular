/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Utils
{
	[XmlRoot("UpdateOOlineRQ", Namespace = "http://agsw.es/peninsular/models/Utils")]
	[DataContract, Serializable]
	public class UpdateOOlineRQ
	{
		[XmlAttribute, DataMember(Name = "User", EmitDefaultValue = false)]
		public string User { get; set; }

		[XmlAttribute, DataMember(Name = "Company", EmitDefaultValue = false)]
		public decimal Company { get; set; }

		[XmlAttribute, DataMember(Name = "Division", EmitDefaultValue = false)]
		public string Division { get; set; }

		[XmlAttribute, DataMember(Name = "OrderNumber", EmitDefaultValue = false)]
		public string OrderNumber { get; set; }

	}
}
