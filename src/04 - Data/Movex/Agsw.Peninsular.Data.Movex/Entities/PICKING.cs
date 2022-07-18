/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Peninsular.Data.Movex.Entities
{
	public class PICKING
	{
		/// <summary>
		/// Company
		/// </summary>
		public decimal CONO { get; set; }

		/// <summary>
		/// Division
		/// </summary>
		public string DIVI { get; set; }

		/// <summary>
		/// Customer Number
		/// </summary>
		public string CUNO { get; set; }

		/// <summary>
		/// Customer Name
		/// </summary>
		public string CUNM { get; set; }

		/// <summary>
		/// Order Number
		/// </summary>
		public string ORNO { get; set; }

		/// <summary>
		/// Order index
		/// </summary>
		public decimal RIDI { get; set; }

		/// <summary>
		/// Picking list suffix
		/// </summary>
		public decimal PLSX { get; set; }

		/// <summary>
		/// Order line
		/// </summary>
		public decimal PONR { get; set; }

		/// <summary>
		/// Item Number
		/// </summary>
		public string ITNO { get; set; }

		/// <summary>
		/// Item Name
		/// </summary>
		public string FUDS { get; set; }

		/// <summary>
		/// Measure
		/// </summary>
		public decimal MEDI { get; set; }

		/// <summary>
		/// Warehouse
		/// </summary>
		public string WHLO { get; set; }

		/// <summary>
		/// Location
		/// </summary>
		public string WHSL { get; set; }

		/// <summary>
		/// Lot number
		/// </summary>
		public string BANO { get; set; }

		/// <summary>
		/// Colada
		/// </summary>
		public string COLA { get; set; }

		/// <summary>
		/// Allocated quantity
		/// </summary>
		public decimal ALQT { get; set; }
	}
}
