/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace Peninsular.Api.Client.Models.Zebra
{
	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum ZebraPickingStatus
	{
		Preparation = 0,
		Ready = 1,
		Assigned = 2,
		Completed = 3
	}

	[XmlRoot("Picking", Namespace = "http://agsw.es/peninsular/models/zebra/pickings")]
    [DataContract, Serializable]
	public class Picking
	{
		[XmlAttribute, DataMember(Name = "id", EmitDefaultValue = false)]
		public Guid Id { get; set; }

		[XmlAttribute, DataMember(Name = "id_Entry", EmitDefaultValue = false)]
		public int Id_Entry { get; set; }

		[XmlAttribute, DataMember(Name = "timestamp", EmitDefaultValue = false)]
		public DateTime Timestamp { get; set; }

		[XmlAttribute, DataMember(Name = "device", EmitDefaultValue = false)]
		public string Device { get; set; }

		[XmlAttribute, DataMember(Name = "user", EmitDefaultValue = false)]
		public string User { get; set; }

		[XmlAttribute, DataMember(Name = "status", EmitDefaultValue = false)]
		public ZebraPickingStatus Status { get; set; }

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

		[XmlAttribute, DataMember(Name = "weight", EmitDefaultValue = false)]
		public float Weight { get; set; }

		[XmlAttribute, DataMember(Name = "comment", EmitDefaultValue = false)]
		public string Comment { get; set; }

	}
}
