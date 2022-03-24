/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using TWCore.Collections;
using TWCore.Serialization;

namespace Agsw.Peninsular.Api.Configuration
{
    [DataContract, Serializable]
    public class KeyAuthorization : IKeyItem<string>
    {
        [XmlAttribute, DataMember]
        public string Name { get; set ; }
        [XmlAttribute, DataMember]
        public string Key { get; set; }
        [XmlAttribute, DataMember]
        public string Secret { get; set; }
        [XmlAttribute, DataMember]
        public TransactionMode TransactionMode { get; set; }
        [XmlIgnore, DataMember]
        public string[] Hosts { get; set; }
        [XmlAttribute, DataMember]
        public int TokenExpiration { get; set; }
        [XmlAttribute, DataMember]
        public int MaxTokenPerDay { get; set; }
        [XmlAttribute, DataMember]
        public int MaxRequestsPerToken { get; set; }
        [XmlAttribute, DataMember]
        public bool ValidateHost { get; set; }
        [XmlAttribute, DataMember]
        public bool ValidateTokenExpiration { get; set; }
        [XmlAttribute, DataMember]
        public bool ValidateMaxTokenPerDay { get; set; }
        [XmlAttribute, DataMember]
        public bool ValidateMaxRequestsPerToken { get; set; }
        [XmlAttribute, DataMember]
        public bool ValidateIpAddress { get; set; }
        [XmlAttribute, DataMember]
        public bool ValidateUserAgent { get; set; }
        [XmlAttribute, DataMember]
        public bool EnableStats { get; set; }
        [XmlAttribute, DataMember]
        public bool EnableKeepAlive { get; set; }
        [XmlAttribute, DataMember]
        public bool EnableTrace { get; set; }
        [XmlAttribute, DataMember]
        public bool Enable { get; set; }
        [XmlElement, DataMember]
        public ClientInfo ClientInfo { get; set; }
        [XmlArray("MappingsGroups"), XmlArrayItem("Item"), DataMember]
        public List<GroupReferenceItem> MappingsGroups { get; set; }
        [XmlArray("ControllersGroups"), XmlArrayItem("Item"), DataMember]
        public List<GroupReferenceItem> ControllersGroups { get; set; }
        [XmlElement, DataMember]
        public IpAddressesCollection IpAddresses { get; set; }
        [XmlArray("Schedules"), XmlArrayItem("Item"), DataMember]
        public List<ScheduleItem> Schedules { get; set; }
		[XmlAttribute, DataMember]
		public bool DebugInfo { get; set; }
        [XmlElement, DataMember]
		public IpAddressesCollection DebugInfoClientIpAddresses { get; set; }
		[XmlArray("FeaturesFlags"), XmlArrayItem("Feature"), DataMember]
		public NameCollection<FeatureFlag> FeaturesFlags { get; set; }

		//Fix for XML serializer
		[Browsable(false), EditorBrowsable(EditorBrowsableState.Never), NonSerialize, XmlAttribute("Hosts")]
        public string HostsXml
        {
            get => Hosts != null ? string.Join(", ", Hosts) : null;
            set => Hosts = value?.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        }

		[XmlElement, DataMember]
		public Notifications Notifications { get; set; }
	}
}
