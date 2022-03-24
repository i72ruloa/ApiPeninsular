/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Xml.Serialization;
using Agsw.Peninsular.Models.Enums;

namespace Agsw.Peninsular.Models
{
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
