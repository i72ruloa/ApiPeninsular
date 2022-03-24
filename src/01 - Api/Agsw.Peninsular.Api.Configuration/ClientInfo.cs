/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Api.Configuration
{
    [DataContract, Serializable]
    public class ClientInfo
    {
        [XmlAttribute, DataMember]
        public string Company { get; set; }
        [XmlAttribute, DataMember]
        public string Division { get; set; }
        [XmlAttribute, DataMember]
        public string Culture { get; set; }
        [XmlAttribute, DataMember]
        public string Currency { get; set; }
    }
}
