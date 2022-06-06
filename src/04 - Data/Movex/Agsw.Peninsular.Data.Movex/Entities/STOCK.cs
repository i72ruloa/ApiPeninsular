/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Peninsular.Data.Movex.Entities
{
	public class STOCK
	{
		public string TICKET { get; set; }
		public string ARTICULO { get; set; }
		public string DES_ARTICULO { get; set; }
		public decimal MEDIDA { get; set; }
		public string ALEACION_I { get; set; }
		public string ALEACION_E { get; set; }
		public decimal KILOS { get; set; }
		public string COLADA { get; set; }
		public string PEDIDO { get; set; }
		public decimal LINEA { get; set; }
		public decimal FECHA { get; set; }
		public string CLIENTE { get; set; }
		public string CLIENTE_NOMBRE { get; set; }
		public string CLIENTE_FINAL { get; set; }
		public string CLIENTE_FINAL_NOMBRE { get; set; }
	}
}
