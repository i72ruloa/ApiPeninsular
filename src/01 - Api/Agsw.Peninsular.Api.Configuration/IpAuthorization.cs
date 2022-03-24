/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using TWCore.Collections;
using TWCore.Serialization;

namespace Agsw.Peninsular.Api.Configuration
{
	[DataContract, Serializable]
    public class IpAuthorization : IKeyItem<string>
    {
        [XmlAttribute, DataMember]
        public string Name { get; set; }
        [XmlIgnore, DataMember, NonSerialize]
        public string Key
        {
            get => Name;
            set => Name = value;
        }
        [XmlAttribute, DataMember]
        public TransactionMode TransactionMode { get; set; }
        [XmlAttribute, DataMember]
        public int MaxRequestsPerDay { get; set; }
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
        [XmlArray("IpAddresses"), XmlArrayItem("Item"), DataMember]
        public List<IpAddressValue> IpAddresses { get; set; }
        [XmlArray("Schedules"), XmlArrayItem("Item"), DataMember]
        public List<ScheduleItem> Schedules { get; set; }

		[XmlAttribute, DataMember]
		public bool DebugInfo { get; set; }
		[XmlArray("DebugInfoClientIpAddresses"), XmlArrayItem("Item"), DataMember]
		public List<IpAddressValue> DebugInfoClientIpAddresses { get; set; }

		[XmlArray("FeaturesFlags"), XmlArrayItem("Feature"), DataMember]
		public NameCollection<FeatureFlag> FeaturesFlags { get; set; }

		[XmlElement, DataMember]
		public Notifications Notifications { get; set; }
	}
}
