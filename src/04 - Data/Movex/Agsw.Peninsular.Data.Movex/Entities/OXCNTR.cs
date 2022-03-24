/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Peninsular.Data.Movex.Entities
{
	public class OXCNTR
	{
		/// <summary>
		/// Company
		/// </summary>
		public decimal EVCONO { get; set; }

		/// <summary>
		/// Facility
		/// </summary>
		public string EVFACI { get; set; }

		/// <summary>
		/// Customer order number
		/// </summary>
		public string EVORNO { get; set; }

		/// <summary>
		/// Line number
		/// </summary>
		public decimal EVPONR { get; set; }

		/// <summary>
		/// Line suffix
		/// </summary>
		public decimal EVPOSX { get; set; }

		/// <summary>
		/// Customer order number
		/// </summary>
		public string EVORNR { get; set; }

		/// <summary>
		/// Customer number
		/// </summary>
		public string EVCUNO { get; set; }

		/// <summary>
		/// Option
		/// </summary>
		public string EVOPT1 { get; set; }

		/// <summary>
		/// Status
		/// </summary>
		public string EVSTAT { get; set; }

		/// <summary>
		/// Reference ID1
		/// </summary>
		public string EVE0TB { get; set; }

		/// <summary>
		/// Identity 1
		/// </summary>
		public string EVE0IA { get; set; }

		/// <summary>
		/// Reference ID2
		/// </summary>
		public string EVE0TC { get; set; }

		/// <summary>
		/// Identity 2
		/// </summary>
		public string EVE0IB { get; set; }

		/// <summary>
		/// Message type
		/// </summary>
		public string EVE065 { get; set; }

		/// <summary>
		/// Message identity 1
		/// </summary>
		public string EVID01 { get; set; }

		/// <summary>
		/// Message identity 2
		/// </summary>
		public string EVID02 { get; set; }

		/// <summary>
		/// Message identity 3
		/// </summary>
		public string EVID03 { get; set; }

		/// <summary>
		/// Message identity 4
		/// </summary>
		public string EVID04 { get; set; }

		/// <summary>
		/// Message identity 5
		/// </summary>
		public string EVID05 { get; set; }

		/// <summary>
		/// Entry date
		/// </summary>
		public decimal EVRGDT { get; set; }

		/// <summary>
		/// Entry time
		/// </summary>
		public decimal EVRGTM { get; set; }

		/// <summary>
		/// Change date
		/// </summary>
		public decimal EVLMDT { get; set; }

		/// <summary>
		/// Change number
		/// </summary>
		public decimal EVCHNO { get; set; }

		/// <summary>
		/// Changed by
		/// </summary>
		public string EVCHID { get; set; }
	}
}
