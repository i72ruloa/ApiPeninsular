/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Requirements
{
    [XmlRoot("ConfigurationGetByCustomerRS", Namespace = "http://agsw.es/peninsular/models/requirements")]
    [DataContract, Serializable]
	public class ConfigurationGetByCustomerRS : Response
	{
		[XmlArray("Configurations"), XmlArrayItem("Configuration"), DataMember(Name = "configurations", EmitDefaultValue = false)]
		public List<Configuration> Configurations { get; set; }
	}
}
