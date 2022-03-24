/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Api.Configuration
{
	[DataContract, Serializable]
    public class IpAddressesCollection
    {
        [XmlElement("Accept"), DataMember]
        public List<IpAddressValue> Acceptances { get; set; }
        [XmlElement("Deny"), DataMember]
        public List<IpAddressValue> Denials { get; set; }
    }
}
