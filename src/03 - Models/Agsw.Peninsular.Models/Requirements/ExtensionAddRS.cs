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
    [XmlRoot("ExtensionAddRS", Namespace = "http://agsw.es/peninsular/models/requirements")]
    [DataContract, Serializable]
	public class ExtensionAddRS : Response
	{
		[XmlAttribute, DataMember(Name = "extensionId", EmitDefaultValue = false)]
		public Guid ExtensionId { get; set; }
	}
}
