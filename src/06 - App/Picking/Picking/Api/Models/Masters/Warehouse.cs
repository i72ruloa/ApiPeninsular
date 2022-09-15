/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Peninsular.Api.Client.Models.Masters
{
	[XmlRoot("Warehouse", Namespace = "http://agsw.es/peninsular/models/masters")]
	[DataContract, Serializable]
	public class Warehouse
	{
		[XmlAttribute, DataMember(Name = "reference", EmitDefaultValue = false)]
		public string Reference { get; set; }

		[XmlAttribute, DataMember(Name = "name", EmitDefaultValue = false)]
		public string Name { get; set; }
	}
}
