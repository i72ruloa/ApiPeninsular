/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Peninsular.Data.Movex.Entities
{
	public class MITMPR
	{
		/// <summary>
		/// Company
		/// </summary>
		public decimal MMCONO { get; set; }

		/// <summary>
		/// Item number
		/// </summary>
		public string MMITNO { get; set; }

		/// <summary>
		/// Supplier number
		/// </summary>
		public string MMSUNO { get; set; }

		/// <summary>
		/// Purchase price
		/// </summary>
		public decimal MMPUPR { get; set; }

		/// <summary>
		/// Purchase price quantity
		/// </summary>
		public decimal MMPUCD { get; set; }

		/// <summary>
		/// Currency
		/// </summary>
		public string MMCUCD { get; set; }

		/// <summary>
		/// Purchase price date
		/// </summary>
		public decimal MMPPDT { get; set; }

		/// <summary>
		/// Sales price
		/// </summary>
		public decimal MMSAPR { get; set; }

		/// <summary>
		/// Statistical U/M
		/// </summary>
		public string MMSTUN { get; set; }

		/// <summary>
		/// Sales price quantity
		/// </summary>
		public decimal MMSACD { get; set; }

		/// <summary>
		/// Currency - sales price
		/// </summary>
		public string MMCUCS { get; set; }

		/// <summary>
		/// Sales price date
		/// </summary>
		public decimal MMSPDT { get; set; }

		/// <summary>
		/// Discount group - item
		/// </summary>
		public string MMDIGI { get; set; }

		/// <summary>
		/// Bonus group
		/// </summary>
		public string MMBGRP { get; set; }

		/// <summary>
		/// Commission group
		/// </summary>
		public string MMPRVG { get; set; }

		/// <summary>
		/// Statistics identity 3 item
		/// </summary>
		public string MMFRE3 { get; set; }

		/// <summary>
		/// Statistics identity 4 item
		/// </summary>
		public string MMFRE4 { get; set; }

		/// <summary>
		/// EAN code
		/// </summary>
		public decimal MMEACD { get; set; }

		/// <summary>
		/// Order total discount generating
		/// </summary>
		public decimal MMOTDI { get; set; }

		/// <summary>
		/// Bonus generating
		/// </summary>
		public decimal MMBOGR { get; set; }

		/// <summary>
		/// Commission generating
		/// </summary>
		public decimal MMPRGR { get; set; }

		/// <summary>
		/// Minimum accepted contributn margin ratio
		/// </summary>
		public decimal MMLAMA { get; set; }

		/// <summary>
		/// Assortment check
		/// </summary>
		public decimal MMACHK { get; set; }

		/// <summary>
		/// Update buying pattern
		/// </summary>
		public decimal MMBPEY { get; set; }

		/// <summary>
		/// Sales price unit of measure
		/// </summary>
		public string MMSPUN { get; set; }

		/// <summary>
		/// Fixed or dynamic sales price U/M
		/// </summary>
		public decimal MMSPUC { get; set; }

		/// <summary>
		/// Alternate U/M
		/// </summary>
		public string MMALUN { get; set; }

		/// <summary>
		/// Entry date
		/// </summary>
		public decimal MMRGDT { get; set; }

		/// <summary>
		/// Entry time
		/// </summary>
		public decimal MMRGTM { get; set; }

		/// <summary>
		/// Change date
		/// </summary>
		public decimal MMLMDT { get; set; }

		/// <summary>
		/// Change number
		/// </summary>
		public decimal MMCHNO { get; set; }

		/// <summary>
		/// Changed by
		/// </summary>
		public string MMCHID { get; set; }
	}
}
