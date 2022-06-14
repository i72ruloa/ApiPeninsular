/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Peninsular.Api.Client.Models.Inventories
{
	public enum InventoryOrigin
	{
		Movex = 0,
		Device = 1
	}

	[XmlRoot("Items", Namespace = "http://agsw.es/peninsular/models/inventories")]
    [DataContract, Serializable]
	public class Item
	{
		[XmlAttribute, DataMember(Name = "ticket", EmitDefaultValue = false)]
		public string Ticket { get; set; }

		[XmlAttribute, DataMember(Name = "origin", EmitDefaultValue = false)]
		public InventoryOrigin Origin { get; set; }

		[XmlElement, DataMember(Name = "articulo", EmitDefaultValue = false)]
		public string Articulo { get; set; }

		[XmlAttribute, DataMember(Name = "articuloDescripcion", EmitDefaultValue = false)]
		public string ArticuloDescripcion { get; set; }

		[XmlAttribute, DataMember(Name = "medida", EmitDefaultValue = false)]
		public decimal Medida { get; set; }

		[XmlAttribute, DataMember(Name = "aleacionI", EmitDefaultValue = false)]
		public string AleacionI { get; set; }

		[XmlAttribute, DataMember(Name = "aleacionE", EmitDefaultValue = false)]
		public string AleacionE { get; set; }

		[XmlAttribute, DataMember(Name = "kilos", EmitDefaultValue = false)]
		public decimal Kilos { get; set; }

		[XmlAttribute, DataMember(Name = "colada", EmitDefaultValue = false)]
		public string Colada { get; set; }

		[XmlAttribute, DataMember(Name = "pedido", EmitDefaultValue = false)]
		public string Pedido { get; set; }

		[XmlAttribute, DataMember(Name = "linea", EmitDefaultValue = false)]
		public int Linea { get; set; }

		[XmlAttribute, DataMember(Name = "fecha", EmitDefaultValue = false)]
		public DateTime Fecha { get; set; }

		[XmlAttribute, DataMember(Name = "cliente", EmitDefaultValue = false)]
		public string Cliente { get; set; }

		[XmlAttribute, DataMember(Name = "clienteNombre", EmitDefaultValue = false)]
		public string ClienteNombre { get; set; }

		[XmlAttribute, DataMember(Name = "clienteFinal", EmitDefaultValue = false)]
		public string ClienteFinal { get; set; }

		[XmlAttribute, DataMember(Name = "clienteFinalNombre", EmitDefaultValue = false)]
		public string ClienteFinalNombre { get; set; }

		[XmlAttribute, DataMember(Name = "read", EmitDefaultValue = false)]
		public DateTime Read { get; set; }
	}
}
