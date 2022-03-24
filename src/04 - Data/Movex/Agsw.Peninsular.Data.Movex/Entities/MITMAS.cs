/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Peninsular.Data.Movex.Entities
{
	public class MITMAS
	{
		/// <summary>
		/// Company
		/// </summary>
		public decimal MMCONO { get; set; }

		/// <summary>
		/// Status
		/// </summary>
		public string MMSTAT { get; set; }

		/// <summary>
		/// Item number
		/// </summary>
		public string MMITNO { get; set; }

		/// <summary>
		/// Name
		/// </summary>
		public string MMITDS { get; set; }

		/// <summary>
		/// Description 2
		/// </summary>
		public string MMFUDS { get; set; }

		/// <summary>
		/// Drawing number
		/// </summary>
		public string MMDWNO { get; set; }

		/// <summary>
		/// Responsible
		/// </summary>
		public string MMRESP { get; set; }

		/// <summary>
		/// Number of decimal places
		/// </summary>
		public decimal MMDCCD { get; set; }

		/// <summary>
		/// Basic unit of measure
		/// </summary>
		public string MMUNMS { get; set; }

		/// <summary>
		/// Item group
		/// </summary>
		public string MMITGR { get; set; }

		/// <summary>
		/// Product group
		/// </summary>
		public string MMITCL { get; set; }

		/// <summary>
		/// Business area
		/// </summary>
		public string MMBUAR { get; set; }

		/// <summary>
		/// Environment group
		/// </summary>
		public string MMEVGR { get; set; }

		/// <summary>
		/// Item type
		/// </summary>
		public string MMITTY { get; set; }

		/// <summary>
		/// Item category
		/// </summary>
		public decimal MMTPCD { get; set; }

		/// <summary>
		/// Make/buy code
		/// </summary>
		public decimal MMMABU { get; set; }

		/// <summary>
		/// Configuration code
		/// </summary>
		public decimal MMCHCD { get; set; }

		/// <summary>
		/// Inventory accounting
		/// </summary>
		public decimal MMSTCD { get; set; }

		/// <summary>
		/// Lot numbering method
		/// </summary>
		public decimal MMBACD { get; set; }

		/// <summary>
		/// Inventory accounting method
		/// </summary>
		public decimal MMVAMT { get; set; }

		/// <summary>
		/// VAT code
		/// </summary>
		public decimal MMVTCD { get; set; }

		/// <summary>
		/// Volume
		/// </summary>
		public decimal MMVOL3 { get; set; }

		/// <summary>
		/// Net weight
		/// </summary>
		public decimal MMNEWE { get; set; }

		/// <summary>
		/// Gross weight
		/// </summary>
		public decimal MMGRWE { get; set; }

		/// <summary>
		/// Purchase price U/M
		/// </summary>
		public string MMPPUN { get; set; }

		/// <summary>
		/// By/co-product code
		/// </summary>
		public decimal MMBYPR { get; set; }

		/// <summary>
		/// Normal waste percentage
		/// </summary>
		public decimal MMWAPC { get; set; }

		/// <summary>
		/// Costing price quantity
		/// </summary>
		public decimal MMCOCD { get; set; }

		/// <summary>
		/// Inspection code
		/// </summary>
		public decimal MMQACD { get; set; }

		/// <summary>
		/// Yield calculation
		/// </summary>
		public decimal MMEPCD { get; set; }

		/// <summary>
		/// Normal potency
		/// </summary>
		public decimal MMPOCY { get; set; }

		/// <summary>
		/// Active or catch weight item
		/// </summary>
		public decimal MMACTI { get; set; }

		/// <summary>
		/// User-defined field 1 - item
		/// </summary>
		public string MMCFI1 { get; set; }

		/// <summary>
		/// User-defined field 2 - item
		/// </summary>
		public decimal MMCFI2 { get; set; }

		/// <summary>
		/// User-defined field 3 - item
		/// </summary>
		public string MMCFI3 { get; set; }

		/// <summary>
		/// User-defined field 4 - item
		/// </summary>
		public string MMCFI4 { get; set; }

		/// <summary>
		/// User-defined field 5 - item
		/// </summary>
		public string MMCFI5 { get; set; }

		/// <summary>
		/// Consumption code - trade stat (TST)
		/// </summary>
		public string MMECCC { get; set; }

		/// <summary>
		/// Text identity
		/// </summary>
		public decimal MMTXID { get; set; }

		/// <summary>
		/// Data identity
		/// </summary>
		public decimal MMDTID { get; set; }

		/// <summary>
		/// Revision number
		/// </summary>
		public string MMECVE { get; set; }

		/// <summary>
		/// Engineering change order type
		/// </summary>
		public string MMECAC { get; set; }

		/// <summary>
		/// ECO managed
		/// </summary>
		public decimal MMECMA { get; set; }

		/// <summary>
		/// Active engineering changes
		/// </summary>
		public decimal MMECFL { get; set; }

		/// <summary>
		/// Costing model - purchasing
		/// </summary>
		public string MMWSCA { get; set; }

		/// <summary>
		/// Procurement group
		/// </summary>
		public string MMPRGP { get; set; }

		/// <summary>
		/// External instruction
		/// </summary>
		public string MMETRF { get; set; }

		/// <summary>
		/// User-defined accounting control object
		/// </summary>
		public string MMACRF { get; set; }

		/// <summary>
		/// Lot control method
		/// </summary>
		public decimal MMINDI { get; set; }

		/// <summary>
		/// Purchase order U/M
		/// </summary>
		public string MMPUUN { get; set; }

		/// <summary>
		/// Issue message
		/// </summary>
		public decimal MMAUTC { get; set; }

		/// <summary>
		/// Alternate U/M in use
		/// </summary>
		public decimal MMALUC { get; set; }

		/// <summary>
		/// Number of price decimal places
		/// </summary>
		public decimal MMPDCC { get; set; }

		/// <summary>
		/// Costing decimal places
		/// </summary>
		public decimal MMCPDC { get; set; }

		/// <summary>
		/// Item exists as alias identity
		/// </summary>
		public decimal MMIEAA { get; set; }

		/// <summary>
		/// Reference identity
		/// </summary>
		public string MMRIDE { get; set; }

		/// <summary>
		/// Reference identity code
		/// </summary>
		public decimal MMRIDC { get; set; }

		/// <summary>
		/// Group technology class
		/// </summary>
		public string MMGRTI { get; set; }

		/// <summary>
		/// Distribution group technology
		/// </summary>
		public string MMGRTS { get; set; }

		/// <summary>
		/// Expiration date method
		/// </summary>
		public decimal MMEXPD { get; set; }

		/// <summary>
		/// Internal instruction
		/// </summary>
		public string MMITRF { get; set; }

		/// <summary>
		/// Costing model - product costing
		/// </summary>
		public string MMPRCM { get; set; }

		/// <summary>
		/// Goods receiving method
		/// </summary>
		public string MMGRMT { get; set; }

		/// <summary>
		/// Danger indicator
		/// </summary>
		public decimal MMHAZI { get; set; }

		/// <summary>
		/// Sales item
		/// </summary>
		public decimal MMSALE { get; set; }

		/// <summary>
		/// Fragility
		/// </summary>
		public decimal MMFRAG { get; set; }

		/// <summary>
		/// Tax code
		/// </summary>
		public string MMTAXC { get; set; }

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
