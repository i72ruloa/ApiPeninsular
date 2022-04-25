/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace Peninsular.Api.Client.Models
{
	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum MessageCategory
	{
		Information = 0,
		Warning = 1,
		Error = 2
	}

	[XmlRoot("Message", Namespace = "http://agsw.es/findandgo/models")]
    [DataContract, Serializable]
	public class Message
	{
        [XmlAttribute, DataMember(Name = "Category", EmitDefaultValue = false), JsonConverter(typeof(JsonStringEnumConverter))]
        public MessageCategory Category { get; set; }

        [XmlAttribute, DataMember(Name = "Text", EmitDefaultValue = false)]
        public string Text { get; set; }
    }
}
