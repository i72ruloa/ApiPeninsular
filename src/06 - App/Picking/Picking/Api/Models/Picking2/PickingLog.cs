/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace Peninsular.Api.Client.Models.Picking2
{
	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum MessageCategory
	{
		Information = 0,
		Warning = 1,
		Error = 2
	}

	[XmlRoot("PickingLog", Namespace = "http://agsw.es/peninsular/models/picking2/pickings")]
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
