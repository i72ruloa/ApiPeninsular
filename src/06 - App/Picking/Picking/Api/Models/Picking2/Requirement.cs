/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Peninsular.Api.Client.Models.Picking2
{
	[XmlRoot("Requirement", Namespace = "http://agsw.es/peninsular/models/picking2/pickings")]
    [DataContract, Serializable]
	public class Requirement
    {
        [XmlAttribute, DataMember(Name = "name", EmitDefaultValue = false)]
        public string Name { get; set; }

        [XmlAttribute, DataMember(Name = "value", EmitDefaultValue = false)]
        public string Value { get; set; }

    }
}
