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
    public class ApiConfiguration
    {
        [XmlArray("Environments"), XmlArrayItem("Environment"), DataMember]
        public NameCollection<Environment> Environments { get; set; }
        [XmlArray("MappingsGroups"), XmlArrayItem("Group"), DataMember]
        public NameCollection<MappingGroup> MappingsGroups { get; set; }
        [XmlArray("ControllersGroups"), XmlArrayItem("Group"), DataMember]
        public NameCollection<ControllerGroup> ControllersGroups { get; set; }
		[XmlArray("ProviderHooks"), XmlArrayItem("Hook"), DataMember]
		public NameCollection<HookItem> ProviderHooks { get; set; }
		[XmlArray("FeaturesFlags"), XmlArrayItem("Feature"), DataMember]
		public NameCollection<FeatureFlag> FeaturesFlags { get; set; }
	}
}
