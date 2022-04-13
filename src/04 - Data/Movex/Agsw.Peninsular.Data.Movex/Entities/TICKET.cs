/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Peninsular.Data.Movex.Entities
{
	public class TICKET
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
		/// Delivey
		/// </summary>
		public decimal DLIX { get; set; }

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
		/// Lot reference 1
		/// </summary>
		public string BREF { get; set; }

		/// <summary>
		/// Transaction quantity
		/// </summary>
		public decimal TRQT { get; set; }
	}
}
