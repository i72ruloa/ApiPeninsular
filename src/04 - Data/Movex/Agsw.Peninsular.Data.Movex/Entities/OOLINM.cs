/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Peninsular.Data.Movex.Entities
{
	public class OOLINM
	{
		/// <summary>
		/// Company
		/// </summary>
		public decimal OMCONO { get; set; }

		/// <summary>
		/// Customer order number
		/// </summary>
		public string OMORNO { get; set; }

		/// <summary>
		/// Line number
		/// </summary>
		public decimal OMPONR { get; set; }

		/// <summary>
		/// Line suffix
		/// </summary>
		public decimal OMPOSX { get; set; }

		/// <summary>
		/// % transformacion
		/// </summary>
		public decimal OMPOTR { get; set; }

		/// <summary>
		/// resto día expedi
		/// </summary>
		public decimal OMDIEX { get; set; }

		/// <summary>
		/// Observaciones Linea
		/// </summary>
		public string OMOBMR { get; set; }

		/// <summary>
		/// Entry date
		/// </summary>
		public decimal OMRGDT { get; set; }

		/// <summary>
		/// Entry time
		/// </summary>
		public decimal OMRGTM { get; set; }

		/// <summary>
		/// Change date
		/// </summary>
		public decimal OMLMDT { get; set; }

		/// <summary>
		/// Change number
		/// </summary>
		public decimal OMCHNO { get; set; }

		/// <summary>
		/// Changed by
		/// </summary>
		public string OMCHID { get; set; }
	}
}
