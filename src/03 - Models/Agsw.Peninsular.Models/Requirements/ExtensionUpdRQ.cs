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
    [XmlRoot("ExtensionUpdRQ", Namespace = "http://agsw.es/peninsular/models/requirements")]
    [DataContract, Serializable]
	public class ExtensionUpdRQ
	{
		[XmlAttribute, DataMember(Name = "extensionId", EmitDefaultValue = false)]
		public Guid ExtensionId { get; set; }

		[XmlAttribute, DataMember(Name = "name", EmitDefaultValue = false)]
		public string Name { get; set; }

		[XmlAttribute, DataMember(Name = "selection", EmitDefaultValue = false)]
		public RequirementsExtensionSelection Selection { get; set; }

		[XmlAttribute, DataMember(Name = "type", EmitDefaultValue = false)]
		public RequirementsExtensionType Type { get; set; }

		[XmlAttribute, DataMember(Name = "listId", EmitDefaultValue = false)]
		public Guid ListId { get; set; }

		[XmlAttribute, DataMember(Name = "stringLenght", EmitDefaultValue = false)]
		public int StringLenght { get; set; }

		[XmlAttribute, DataMember(Name = "integerFromMin", EmitDefaultValue = false)]
		public int IntegerFromMin { get; set; }

		[XmlAttribute, DataMember(Name = "integerFromMax", EmitDefaultValue = false)]
		public int IntegerFromMax { get; set; }

		[XmlAttribute, DataMember(Name = "integerToMin", EmitDefaultValue = false)]
		public int IntegerToMin { get; set; }

		[XmlAttribute, DataMember(Name = "integerToMax", EmitDefaultValue = false)]
		public int IntegerToMax { get; set; }

		[XmlAttribute, DataMember(Name = "decimalFromMin", EmitDefaultValue = false)]
		public decimal DecimalFromMin { get; set; }

		[XmlAttribute, DataMember(Name = "decimalFromMax", EmitDefaultValue = false)]
		public decimal DecimalFromMax { get; set; }

		[XmlAttribute, DataMember(Name = "decimalToMin", EmitDefaultValue = false)]
		public decimal DecimalToMin { get; set; }

		[XmlAttribute, DataMember(Name = "decimalToMax", EmitDefaultValue = false)]
		public decimal DecimalToMax { get; set; }

		[XmlAttribute, DataMember(Name = "decimalPlaces", EmitDefaultValue = false)]
		public int DecimalPlaces { get; set; }

		[XmlAttribute, DataMember(Name = "defaultValue1", EmitDefaultValue = false)]
		public string DefaultValue1 { get; set; }

		[XmlAttribute, DataMember(Name = "defaultValue2", EmitDefaultValue = false)]
		public string DefaultValue2 { get; set; }
	}
}
