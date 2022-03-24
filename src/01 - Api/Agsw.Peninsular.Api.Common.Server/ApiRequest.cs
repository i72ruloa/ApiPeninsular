/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Api.Common.Server.Token;
using Agsw.Peninsular.Api.Configuration;
using Microsoft.AspNetCore.Http;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using TWCore.Collections;
using TWCore.Serialization;

namespace Agsw.Peninsular.Api.Common.Server
{
    /// <inheritdoc />
    /// <summary>
    /// Api Request
    /// </summary>
    [DataContract, Serializable]
    public class ApiRequest : IApiRequest
    {
        /// <inheritdoc />
        [XmlAttribute, DataMember]
        public DateTime RequestDate { get; set; }
        /// <inheritdoc />
        [XmlAttribute, DataMember, NonSerialize]
        public double RequestTime
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => DateTime.UtcNow.Subtract(RequestDate).TotalMilliseconds;
            set { }
        }
        /// <inheritdoc />
        [XmlAttribute, DataMember]
        public string AuthName { get; set; }
        /// <inheritdoc />
        [XmlAttribute, DataMember]
        public string ApiKey { get; set; }
        /// <inheritdoc />
        [XmlAttribute, DataMember]
        public string CurrentIpAddress { get; set; }
		/// <inheritdoc />
		[XmlAttribute, DataMember]
		public string ClientIpAddress { get; set; }
		/// <inheritdoc />
		[XmlElement, DataMember]
        public TokenTicket Token { get; set; }
        /// <inheritdoc />
        [XmlElement, DataMember]
        public ClientInfo ClientInfo { get; set; }
        /// <inheritdoc />
        [XmlArray("Controllers"), XmlArrayItem("Item"), DataMember]
        public NameCollection<ControllerItem> Controllers { get; set; }
        /// <inheritdoc />
        [XmlElement, DataMember]
        public ErrorInfo Error { get; set; }
        /// <inheritdoc />
        [XmlAttribute, DataMember]
        public bool TraceEnabled { get; set; }
        /// <inheritdoc />
        [XmlAttribute, DataMember]
        public bool StatsEnabled { get; set; }
        /// <inheritdoc />
        [XmlElement, DataMember]
        public MappingGroup MappingGroup { get; set; }
        /// <inheritdoc />
        [XmlElement, DataMember]
        public KeyAuthorization KeyAuthorization { get; set; }
        /// <inheritdoc />
        [XmlElement, DataMember]
        public IpAuthorization IpAuthorization { get; set; }
        /// <inheritdoc />
        [XmlIgnore]
        public HttpRequest Request { get; set; }
        /// <inheritdoc />
        [XmlAttribute, DataMember]
        public TransactionMode TransactionMode { get; set; }
        /// <inheritdoc />
        [XmlAttribute, DataMember]
        public TimeSpan CacheTime { get; set; }
		/// <inheritdoc />
		[XmlAttribute, DataMember]
		public string DiagnosticsGroup { get; set; }
		/// <inheritdoc />
		[DataMember]
		public string[] DiagnosticsTags { get; set; }
		/// <inheritdoc />
		[XmlAttribute, DataMember]
		public bool DebugInfoEnabled { get; set; }
		/// <inheritdoc />
		[XmlElement, DataMember]
		public Notifications Notifications { get; set; }
		/// <inheritdoc />
        [XmlArray("ProviderHooks"), XmlArrayItem("Hook"), DataMember]
		public NameCollection<HookItem> ProviderHooks { get; set; }

		/// <summary>
		/// Requests Features Flags
		/// </summary>
		[XmlArray("FeaturesFlags"), XmlArrayItem("Feature"), DataMember]
		public NameCollection<FeatureFlag> FeaturesFlags { get; set; }

		/// <inheritdoc />
		public bool IsFeatureEnabled(string name)
		{
			if (FeaturesFlags == null) return false;
			if (FeaturesFlags.TryGet(name, out var flag))
				return flag.Enabled;
			return false;
		}
		/// <inheritdoc />
		public bool TryGetFeature(string name, out bool enabled)
		{
			enabled = false;
			if (FeaturesFlags == null) return false;
			if (FeaturesFlags.TryGet(name, out var flag))
			{
				enabled = flag.Enabled;
				return true;
			}
			return false;
		}
	}
}
