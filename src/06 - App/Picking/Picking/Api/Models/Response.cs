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

namespace Peninsular.Api.Client.Models
{
	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum ResponseStatus
	{
		Success = 0,
		Warning = 1,
		Error = 2
	}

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
