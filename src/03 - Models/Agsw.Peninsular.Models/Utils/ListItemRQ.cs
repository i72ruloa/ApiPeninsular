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
	[XmlRoot("ListItemRQ", Namespace = "http://agsw.es/peninsular/models/Utils")]
	[DataContract, Serializable]
	public class ListItemRQ
	{

		[XmlAttribute, DataMember(Name = "Company", EmitDefaultValue = false)]
		public decimal Company { get; set; }

		[XmlAttribute, DataMember(Name = "Almacen", EmitDefaultValue = false)]
		public string Almacen { get; set; }

	}
}
