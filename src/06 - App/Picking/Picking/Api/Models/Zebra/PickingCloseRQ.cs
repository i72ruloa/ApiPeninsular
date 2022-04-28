/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace Peninsular.Api.Client.Models.Zebra
{
    [XmlRoot("PickingCloseRQ", Namespace = "http://agsw.es/peninsular/models/zebra/pickings")]
    [DataContract, Serializable]
	public class PickingCloseRQ
    {
		[XmlAttribute, DataMember(Name = "id_Picking", EmitDefaultValue = false)]
		public Guid Id_Picking { get; set; }

        [XmlArray("Pictures"), XmlArrayItem("Picture"), DataMember(Name = "pictures", EmitDefaultValue = false)]
        public List<byte[]> Pictures { get; set; }

        [XmlArray("Logs"), XmlArrayItem("Log"), DataMember(Name = "logs", EmitDefaultValue = false)]
        public List<PickingLog> Logs { get; set; }

        [XmlArray("Reports"), XmlArrayItem("Report"), DataMember(Name = "reports", EmitDefaultValue = false)]
        public List<Report> Reports { get; set; }
    }
}
