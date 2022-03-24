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
using Agsw.Peninsular.Models.Enums;

namespace Agsw.Peninsular.Models
{
    [XmlRoot("Response", Namespace = "http://agsw.es/findandgo/models")]
    [DataContract, Serializable]
	public class Response
	{
        [XmlAttribute, DataMember(Name = "Status", EmitDefaultValue = false), JsonConverter(typeof(JsonStringEnumConverter))]
        public ResponseStatus Status { get; set; }

        [XmlAttribute, DataMember(Name = "ResponseTime", EmitDefaultValue = false)]
        public double ResponseTime { get; set; }

		[XmlArray("Messages"), XmlArrayItem("Message"), DataMember(Name = "Messages", EmitDefaultValue = false)]
		public List<Message> Messages { get; set; }
	}
}
