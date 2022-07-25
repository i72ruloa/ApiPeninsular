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
	[XmlRoot("Order", Namespace = "http://agsw.es/peninsular/models/picking2/pickings")]
    [DataContract, Serializable]
	public class Order
    {
        [XmlAttribute, DataMember(Name = "pedido", EmitDefaultValue = false)]
        public string Pedido { get; set; }

        [XmlAttribute, DataMember(Name = "linea", EmitDefaultValue = false)]
        public int Linea { get; set; }

        [XmlAttribute, DataMember(Name = "articulo", EmitDefaultValue = false)]
        public string Articulo { get; set; }

        [XmlAttribute, DataMember(Name = "articuloDescripcion", EmitDefaultValue = false)]
        public string ArticuloDescripcion { get; set; }

        [XmlAttribute, DataMember(Name = "medida", EmitDefaultValue = false)]
        public decimal Medida { get; set; }

        [XmlAttribute, DataMember(Name = "almacen", EmitDefaultValue = false)]
        public string Almacen { get; set; }

        [XmlAttribute, DataMember(Name = "ubicacion", EmitDefaultValue = false)]
        public string Ubicacion { get; set; }

        [XmlAttribute, DataMember(Name = "ticket", EmitDefaultValue = false)]
        public string Ticket { get; set; }

        [XmlAttribute, DataMember(Name = "colada", EmitDefaultValue = false)]
        public string Colada { get; set; }

        [XmlAttribute, DataMember(Name = "kilos", EmitDefaultValue = false)]
        public decimal Kilos { get; set; }

        [XmlArray("Requerimientos"), XmlArrayItem("Requerimiento"), DataMember(Name = "requerimientos", EmitDefaultValue = false)]
        public List<Requirement> Requerimientos { get; set; }
    }
}
