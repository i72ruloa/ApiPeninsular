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
    public class ControllerGroup : INameItem
    {
		private string _name;
		[XmlAttribute, DataMember]
		public string Name
		{
			get => _name;
			set => _name = value?.ToUpperInvariant();
		}
		[XmlElement("Controller"), DataMember]
        public NameCollection<ControllerItem> Controllers { get; set; }
    }
}
