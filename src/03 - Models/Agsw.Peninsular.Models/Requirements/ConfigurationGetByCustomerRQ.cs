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
    [XmlRoot("ConfigurationGetByCustomerRQ", Namespace = "http://agsw.es/peninsular/models/requirements")]
    [DataContract, Serializable]
	public class ConfigurationGetByCustomerRQ
	{
		[XmlAttribute, DataMember(Name = "customer", EmitDefaultValue = false)]
		public string Customer { get; set; }
	}
}
