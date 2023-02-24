/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Data.Movex.Entities;
using Agsw.Peninsular.Models.Inventories;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Utils
{
	[XmlRoot("ListItemRS", Namespace = "http://agsw.es/peninsular/models/Utils")]
	[DataContract, Serializable]
	public sealed class ListItemRS : Response
	{
		[XmlArray("Ticket"), XmlArrayItem("Ticket"), DataMember(Name = "Ticket", EmitDefaultValue = false)]
		public List<STOCK> Tickets { get; set; }
	}
}
