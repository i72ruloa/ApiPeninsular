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
    public class Authorizations
    {
        [XmlElement("KeyAuthorization"), DataMember]
        public KeyCollection<KeyAuthorization> KeyAuthorizations { get; set; }
        [XmlElement("IpAuthorization"), DataMember]
        public KeyCollection<IpAuthorization> IpAuthorizations { get; set; }
    }
}
