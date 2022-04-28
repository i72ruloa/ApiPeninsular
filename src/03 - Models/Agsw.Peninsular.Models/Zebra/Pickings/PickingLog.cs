/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Models.Enums;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Zebra.Pickings
{
    [XmlRoot("PickingLog", Namespace = "http://agsw.es/peninsular/models/zebra/pickings")]
    [DataContract, Serializable]
	public class PickingLog
	{
		[XmlAttribute, DataMember(Name = "Timestamp", EmitDefaultValue = false)]
		public DateTime Timestamp { get; set; }

		[XmlAttribute, DataMember(Name = "Category", EmitDefaultValue = false), JsonConverter(typeof(JsonStringEnumConverter))]
		public MessageCategory Category { get; set; }

		[XmlAttribute, DataMember(Name = "Text", EmitDefaultValue = false)]
		public string Text { get; set; }
	}
}
