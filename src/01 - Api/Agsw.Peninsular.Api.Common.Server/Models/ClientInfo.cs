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
	/// ClientInfo
	/// </summary>
	[XmlRoot(Namespace = "http://agsw.es/api/common/server")]
    [DataContract, Serializable]
    public sealed class ClientInfo
    {
		/// <summary>
		/// Company
		/// </summary>
		[XmlAttribute, DataMember]
        public string Company { get; set; }

		/// <summary>
		/// Division
		/// </summary>
		[XmlAttribute, DataMember]
        public string Division { get; set; }

		/// <summary>
		/// Currency
		/// </summary>
		[XmlAttribute, DataMember]
        public string Currency { get; set; }

		/// <summary>
		/// Culture
		/// </summary>
		[XmlAttribute, DataMember]
        public string Culture { get; set; }

		/// <summary>
		/// NotificationsUrl
		/// </summary>
		[XmlAttribute, DataMember]
		public string NotificationsUrl { get; set; }
    }
}
