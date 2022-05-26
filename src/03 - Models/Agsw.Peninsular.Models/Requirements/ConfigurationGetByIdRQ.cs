/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Requirements
{
    [XmlRoot("ConfigurationGetByIdRQ", Namespace = "http://agsw.es/peninsular/models/requirements")]
    [DataContract, Serializable]
	public class ConfigurationGetByIdRQ
	{
		[XmlAttribute, DataMember(Name = "configurationId", EmitDefaultValue = false)]
		public Guid ConfigurationId { get; set; }
	}
}
