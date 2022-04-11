/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Zebra.Entries
{
    [XmlRoot("Entry", Namespace = "http://agsw.es/queryanalyzer/models/zebra/entries")]
    [DataContract, Serializable]
	public class Entry
	{
		[XmlAttribute, DataMember(Name = "id_Entry", EmitDefaultValue = false)]
		public int Id_Entry { get; set; }

		[XmlAttribute, DataMember(Name = "id_Company", EmitDefaultValue = false)]
		public int Id_Company { get; set; }

		[XmlAttribute, DataMember(Name = "id_Transporter", EmitDefaultValue = false)]
		public int Id_Transporter { get; set; }

		[XmlAttribute, DataMember(Name = "name_Transporter", EmitDefaultValue = false)]
		public string Name_Transporter { get; set; }

		[XmlAttribute, DataMember(Name = "code", EmitDefaultValue = false)]
		public string Code { get; set; }

		[XmlAttribute, DataMember(Name = "code_Number", EmitDefaultValue = false)]
		public int Code_Number { get; set; }

		[XmlAttribute, DataMember(Name = "plate_1", EmitDefaultValue = false)]
		public string Plate_1 { get; set; }

		[XmlAttribute, DataMember(Name = "plate_2", EmitDefaultValue = false)]
		public string Plate_2 { get; set; }

		[XmlAttribute, DataMember(Name = "nif", EmitDefaultValue = false)]
		public string Nif { get; set; }

		[XmlAttribute, DataMember(Name = "status", EmitDefaultValue = false)]
		public int Status { get; set; }

		[XmlAttribute, DataMember(Name = "weight", EmitDefaultValue = false)]
		public float Weight { get; set; }

		[XmlAttribute, DataMember(Name = "comment", EmitDefaultValue = false)]
		public string Comment { get; set; }
	}
}
