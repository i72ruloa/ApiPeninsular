/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Api.Common.Server.Models
{
	/// <summary>
	/// WebInfo
	/// </summary>
	[XmlRoot(Namespace = "http://agsw.es/api/common/server")]
    [DataContract, Serializable]
	public sealed class WebInfo
    {
		/// <summary>
		/// ClientId
		/// </summary>
		[XmlAttribute, DataMember]
        public string ClientId { get; set; }

		/// <summary>
		/// SessionId
		/// </summary>
		[XmlAttribute, DataMember]
        public string SessionId { get; set; }

		/// <summary>
		/// Type
		/// </summary>
		[XmlAttribute, DataMember]
        public string Type { get; set; }

		/// <summary>
		/// IpAddress
		/// </summary>
		[XmlAttribute, DataMember]
        public string IpAddress { get; set; }

		/// <summary>
		/// UserAgent
		/// </summary>
		[XmlAttribute, DataMember]
        public string UserAgent { get; set; }

		/// <summary>
		/// Hostname
		/// </summary>
		[XmlAttribute, DataMember]
        public string Hostname { get; set; }

		/// <summary>
		/// Referer
		/// </summary>
		[XmlAttribute, DataMember]
		public string Referer { get; set; }

		/// <summary>
		/// Culture
		/// </summary>
		[XmlAttribute, DataMember]
        public string Culture { get; set; }
    }
}
