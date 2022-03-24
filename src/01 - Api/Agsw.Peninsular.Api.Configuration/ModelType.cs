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
    public class ModelType : INameItem
    {
        [XmlAttribute, DataMember]
        public string Name { get; set; }
        [XmlAttribute, DataMember]
        public string MapperType { get; set; }
        [XmlAttribute, DataMember]
        public string InjectorName { get; set; }
    }
}
