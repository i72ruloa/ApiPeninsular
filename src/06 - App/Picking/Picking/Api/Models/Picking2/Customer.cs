/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Peninsular.Api.Client.Models.Picking2
{
	[XmlRoot("Customer", Namespace = "http://agsw.es/peninsular/models/picking2/pickings")]
    [DataContract, Serializable]
	public class Customer
    {
        [XmlAttribute, DataMember(Name = "division", EmitDefaultValue = false)]
        public string Division { get; set; }

        [XmlAttribute, DataMember(Name = "cliente", EmitDefaultValue = false)]
        public string Cliente { get; set; }

        [XmlAttribute, DataMember(Name = "nombre", EmitDefaultValue = false)]
        public string Nombre { get; set; }

        [XmlAttribute, DataMember(Name = "index", EmitDefaultValue = false)]
        public decimal Index { get; set; }

        [XmlAttribute, DataMember(Name = "suffix", EmitDefaultValue = false)]
        public decimal Suffix { get; set; }

        [XmlArray("Pedidos"), XmlArrayItem("Pedido"), DataMember(Name = "pedidos", EmitDefaultValue = false)]
        public List<Order> Pedidos { get; set; }
    }
}
