/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Peninsular.Data.Movex.Entities
{
	public class TRAHED
	{
		/// <summary>
		/// Company
		/// </summary>
		public decimal THCONO { get; set; }

		/// <summary>
		/// Division
		/// </summary>
		public string THDIVI { get; set; }

		/// <summary>
		/// Status
		/// </summary>
		public string THSTAT { get; set; }

		/// <summary>
		/// No. Cuenta Transformación
		/// </summary>
		public string THTRNO { get; set; }

		/// <summary>
		/// Customer number
		/// </summary>
		public string THCUNO { get; set; }

		/// <summary>
		/// Salesperson
		/// </summary>
		public string THSMCD { get; set; }

		/// <summary>
		/// Currency
		/// </summary>
		public string THCUCD { get; set; }

		/// <summary>
		/// Exchange rate type
		/// </summary>
		public decimal THCRTP { get; set; }

		/// <summary>
		/// Precio Base                               xxx
		/// </summary>
		public decimal THPRBA { get; set; }

		/// <summary>
		/// Sales price quantity
		/// </summary>
		public decimal THSACD { get; set; }

		/// <summary>
		/// Sales price unit of measure
		/// </summary>
		public string THSPUN { get; set; }

		/// <summary>
		/// % pactado cliente
		/// </summary>
		public decimal THPACU { get; set; }

		/// <summary>
		/// Saldo anterior
		/// </summary>
		public decimal THATQT { get; set; }

		/// <summary>
		/// Fecha saldo anterior
		/// </summary>
		public decimal THATDT { get; set; }

		/// <summary>
		/// Entry date
		/// </summary>
		public decimal THRGDT { get; set; }

		/// <summary>
		/// Entry time
		/// </summary>
		public decimal THRGTM { get; set; }

		/// <summary>
		/// Change date
		/// </summary>
		public decimal THLMDT { get; set; }

		/// <summary>
		/// Change number
		/// </summary>
		public decimal THCHNO { get; set; }

		/// <summary>
		/// Changed by
		/// </summary>
		public string THCHID { get; set; }
	}
}
