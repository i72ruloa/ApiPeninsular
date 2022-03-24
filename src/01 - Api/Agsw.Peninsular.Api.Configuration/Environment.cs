/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using TWCore.Collections;

namespace Agsw.Peninsular.Api.Configuration
{
    [DataContract, Serializable]
    public class Environment : INameItem
    {
        [XmlAttribute, DataMember]
        public string Name { get; set; }
        [XmlElement, DataMember]
        public IpAddressesCollection IpAddresses { get; set; }
		[XmlArray("FeaturesFlags"), XmlArrayItem("Feature"), DataMember]
		public NameCollection<FeatureFlag> FeaturesFlags { get; set; }
		[XmlElement("Authorizations"), DataMember]
        public Authorizations Authorizations { get; set; }
    }
}
