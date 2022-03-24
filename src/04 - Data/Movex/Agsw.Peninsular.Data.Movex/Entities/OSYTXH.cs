/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Peninsular.Data.Movex.Entities
{
	public class OSYTXH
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
		/// Text identity
		/// </summary>
		public decimal THTXID { get; set; }

		/// <summary>
		/// Text block
		/// </summary>
		public string THTXVR { get; set; }

		/// <summary>
		/// Language
		/// </summary>
		public string THLNCD { get; set; }

		/// <summary>
		/// Description
		/// </summary>
		public string THTX40 { get; set; }

		/// <summary>
		/// Text control code
		/// </summary>
		public string THTXCC { get; set; }

		/// <summary>
		/// External/internal text
		/// </summary>
		public decimal THTXEI { get; set; }

		/// <summary>
		/// File
		/// </summary>
		public string THFILE { get; set; }

		/// <summary>
		/// File key
		/// </summary>
		public string THKFLD { get; set; }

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
