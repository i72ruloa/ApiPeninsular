/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Peninsular.Data.Movex.Entities
{
	public class HEDGIN
	{
		/// <summary>
		/// Company
		/// </summary>
		public decimal HGCONO { get; set; }

		/// <summary>
		/// Division
		/// </summary>
		public string HGDIVI { get; set; }

		/// <summary>
		/// Status
		/// </summary>
		public string HGSTAT { get; set; }

		/// <summary>
		/// No. Pedido Metal Ventas
		/// </summary>
		public string HGBONO { get; set; }

		/// <summary>
		/// Num. Cobertura
		/// </summary>
		public decimal HGCBNO { get; set; }

		/// <summary>
		/// Tipo pedido metal
		/// </summary>
		public string HGCOTY { get; set; }

		/// <summary>
		/// Customer number
		/// </summary>
		public string HGCUNO { get; set; }

		/// <summary>
		/// Salesperson
		/// </summary>
		public string HGSMCD { get; set; }

		/// <summary>
		/// Supplier number
		/// </summary>
		public string HGSUNO { get; set; }

		/// <summary>
		/// Codigo de calculo cobertura
		/// </summary>
		public string HGCLCD { get; set; }

		/// <summary>
		/// Fecha fijacion cobertura
		/// </summary>
		public decimal HGFIDT { get; set; }

		/// <summary>
		/// Fecha vto. cobertura
		/// </summary>
		public decimal HGVCDT { get; set; }

		/// <summary>
		/// Mes fijacion cobertura                     xx
		/// </summary>
		public decimal HGFMDT { get; set; }

		/// <summary>
		/// Fecha desde cobertura                     xxx
		/// </summary>
		public decimal HGFDDT { get; set; }

		/// <summary>
		/// Fecha hasta cobertura                     xxx
		/// </summary>
		public decimal HGFHDT { get; set; }

		/// <summary>
		/// Dias media corta                          xxx
		/// </summary>
		public decimal HGMEDI { get; set; }

		/// <summary>
		/// Item type
		/// </summary>
		public string HGITTY { get; set; }

		/// <summary>
		/// Cantidad Cobertura
		/// </summary>
		public decimal HGCOQT { get; set; }

		/// <summary>
		/// Requested delivery date
		/// </summary>
		public decimal HGDWDT { get; set; }

		/// <summary>
		/// Incremento cobre cobertura                 xx
		/// </summary>
		public decimal HGMECU { get; set; }

		/// <summary>
		/// Incremento zinc cobertura
		/// </summary>
		public decimal HGMEZN { get; set; }

		/// <summary>
		/// Cobre cubierto
		/// </summary>
		public decimal HGCOCU { get; set; }

		/// <summary>
		/// Zinc cubierto
		/// </summary>
		public decimal HGCOZN { get; set; }

		/// <summary>
		/// Cant. cubierta de media
		/// </summary>
		public decimal HGCBMQ { get; set; }

		/// <summary>
		/// Dias media corta vencidos
		/// </summary>
		public decimal HGMEVC { get; set; }

		/// <summary>
		/// Cotizacion Cobre                          xxx
		/// </summary>
		public decimal HGLMCU { get; set; }

		/// <summary>
		/// Cotizacion Zinc                           xxx
		/// </summary>
		public decimal HGLMZN { get; set; }

		/// <summary>
		/// Cotizacion Plomo                          xxx
		/// </summary>
		public decimal HGLMPB { get; set; }

		/// <summary>
		/// Cambio Dolar                              xxx
		/// </summary>
		public decimal HGLMDL { get; set; }

		/// <summary>
		/// Currency
		/// </summary>
		public string HGCUCD { get; set; }

		/// <summary>
		/// Exchange rate type
		/// </summary>
		public decimal HGCRTP { get; set; }

		/// <summary>
		/// Exchange rate
		/// </summary>
		public decimal HGARAT { get; set; }

		/// <summary>
		/// Precio Metal                              xxx
		/// </summary>
		public decimal HGPRMT { get; set; }

		/// <summary>
		/// Numero Tarifa                             xxx
		/// </summary>
		public decimal HGNOTA { get; set; }

		/// <summary>
		/// Precio Tarifa                             xxx
		/// </summary>
		public decimal HGPRTA { get; set; }

		/// <summary>
		/// Descuento Tarifa                          xxx
		/// </summary>
		public decimal HGDTTA { get; set; }

		/// <summary>
		/// Descuento VP
		/// </summary>
		public decimal HGDIVP { get; set; }

		/// <summary>
		/// Precio Base                               xxx
		/// </summary>
		public decimal HGPRBA { get; set; }

		/// <summary>
		/// Sales price quantity
		/// </summary>
		public decimal HGSACD { get; set; }

		/// <summary>
		/// Sales price unit of measure
		/// </summary>
		public string HGSPUN { get; set; }

		/// <summary>
		/// Payment terms
		/// </summary>
		public string HGTEPY { get; set; }

		/// <summary>
		/// Cantidad Especificada
		/// </summary>
		public decimal HGESQT { get; set; }

		/// <summary>
		/// Cantidad Facturada
		/// </summary>
		public decimal HGIVQT { get; set; }

		/// <summary>
		/// Cobre Facturado
		/// </summary>
		public decimal HGIVCU { get; set; }

		/// <summary>
		/// Zinc Facturado
		/// </summary>
		public decimal HGIVZN { get; set; }

		/// <summary>
		/// Plomo Facturado
		/// </summary>
		public decimal HGIVPB { get; set; }

		/// <summary>
		/// Resto Cobre
		/// </summary>
		public decimal HGRTCU { get; set; }

		/// <summary>
		/// Resto Zinc
		/// </summary>
		public decimal HGRTZN { get; set; }

		/// <summary>
		/// Pedido Metal saldo Cobre
		/// </summary>
		public string HGBOCU { get; set; }

		/// <summary>
		/// Pedido Metal saldo Zinc
		/// </summary>
		public string HGBOZN { get; set; }

		/// <summary>
		/// Entry date
		/// </summary>
		public decimal HGRGDT { get; set; }

		/// <summary>
		/// Entry time
		/// </summary>
		public decimal HGRGTM { get; set; }

		/// <summary>
		/// Change date
		/// </summary>
		public decimal HGLMDT { get; set; }

		/// <summary>
		/// Change number
		/// </summary>
		public decimal HGCHNO { get; set; }

		/// <summary>
		/// Changed by
		/// </summary>
		public string HGCHID { get; set; }
	}
}
