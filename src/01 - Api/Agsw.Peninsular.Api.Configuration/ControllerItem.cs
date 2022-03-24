/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using TWCore;
using TWCore.Collections;
using TWCore.Serialization;

namespace Agsw.Peninsular.Api.Configuration
{
    [DataContract, Serializable]
    public class ControllerItem : INameItem
    {
        [XmlAttribute, DataMember]
        public string Name { get; set; }
        [XmlIgnore, DataMember]
        public string[] Verbs { get; set; }
        [XmlAttribute, DataMember]
        public bool AuthorizationRequired { get; set; }

        //Fix for XML serializer
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), NonSerialize, XmlAttribute("Verbs")]
        public string VerbsXml
        {
            get => Verbs != null ? string.Join(", ", Verbs) : null;
            set => Verbs = value?.SplitAndTrim(',');
        }
    }
}
