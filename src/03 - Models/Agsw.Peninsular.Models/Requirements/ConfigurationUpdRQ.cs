/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using Agsw.Peninsular.Models.Enums;

namespace Agsw.Peninsular.Models.Requirements
{
    [XmlRoot("ConfigurationUpdRQ", Namespace = "http://agsw.es/peninsular/models/requirements")]
    [DataContract, Serializable]
	public class ConfigurationUpdRQ
	{
		[XmlAttribute, DataMember(Name = "configurationId", EmitDefaultValue = false)]
		public Guid ConfigurationId { get; set; }

		[XmlAttribute, DataMember(Name = "customer", EmitDefaultValue = false)]
		public int Customer { get; set; }

		[XmlAttribute, DataMember(Name = "item", EmitDefaultValue = false)]
		public string Item { get; set; }

		[XmlAttribute, DataMember(Name = "transport", EmitDefaultValue = false)]
		public string Transport { get; set; }

		[XmlAttribute, DataMember(Name = "order", EmitDefaultValue = false)]
		public string Order { get; set; }

		[XmlAttribute, DataMember(Name = "extensionId", EmitDefaultValue = false)]
		public Guid ExtensionId { get; set; }
	}
}
