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
    [XmlRoot("Item", Namespace = "http://agsw.es/peninsular/models/requirements")]
    [DataContract, Serializable]
	public class Item
	{
		[XmlAttribute, DataMember(Name = "articulo", EmitDefaultValue = false)]
		public string Articulo { get; set; }

		[XmlAttribute, DataMember(Name = "nombre", EmitDefaultValue = false)]
		public string Nombre { get; set; }

		[XmlAttribute, DataMember(Name = "descripcion", EmitDefaultValue = false)]
		public string Descripcion { get; set; }

		[XmlAttribute, DataMember(Name = "tipo", EmitDefaultValue = false)]
		public string Tipo { get; set; }

		[XmlAttribute, DataMember(Name = "forma", EmitDefaultValue = false)]
		public string Forma { get; set; }

		[XmlAttribute, DataMember(Name = "norma", EmitDefaultValue = false)]
		public string Norma { get; set; }

		[XmlAttribute, DataMember(Name = "dimension", EmitDefaultValue = false)]
		public string Dimension { get; set; }

		[XmlAttribute, DataMember(Name = "aleacionInterna", EmitDefaultValue = false)]
		public string AleacionInterna { get; set; }

		[XmlAttribute, DataMember(Name = "aleacion", EmitDefaultValue = false)]
		public string Aleacion { get; set; }

		[XmlAttribute, DataMember(Name = "largo", EmitDefaultValue = false)]
		public string Largo { get; set; }

		[XmlAttribute, DataMember(Name = "decapado", EmitDefaultValue = false)]
		public string Decapado { get; set; }

		[XmlAttribute, DataMember(Name = "revenido", EmitDefaultValue = false)]
		public string Revenido { get; set; }

		[XmlAttribute, DataMember(Name = "terminacion", EmitDefaultValue = false)]
		public string Terminacion { get; set; }

		[XmlAttribute, DataMember(Name = "familia", EmitDefaultValue = false)]
		public string Familia { get; set; }
	}
}
