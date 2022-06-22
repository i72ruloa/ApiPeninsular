/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Peninsular.Data.Movex.Entities
{
	public class OOLINE
	{
		/// <summary>
		/// Company
		/// </summary>
		public decimal OBCONO { get; set; }

		/// <summary>
		/// Division
		/// </summary>
		public string OBDIVI { get; set; }

		/// <summary>
		/// Customer order number
		/// </summary>
		public string OBORNO { get; set; }

		/// <summary>
		/// Line number
		/// </summary>
		public decimal OBPONR { get; set; }

		/// <summary>
		/// Line suffix
		/// </summary>
		public decimal OBPOSX { get; set; }

		/// <summary>
		/// Line type
		/// </summary>
		public string OBLTYP { get; set; }

		/// <summary>
		/// Highest status - customer order
		/// </summary>
		public string OBORST { get; set; }

		/// <summary>
		/// Facility
		/// </summary>
		public string OBFACI { get; set; }

		/// <summary>
		/// Warehouse
		/// </summary>
		public string OBWHLO { get; set; }

		/// <summary>
		/// Item number
		/// </summary>
		public string OBITNO { get; set; }

		/// <summary>
		/// Replaced item number
		/// </summary>
		public string OBREPI { get; set; }

		/// <summary>
		/// Name
		/// </summary>
		public string OBITDS { get; set; }

		/// <summary>
		/// Description 1
		/// </summary>
		public string OBTEDS { get; set; }

		/// <summary>
		/// Ordered quantity - basic U/M
		/// </summary>
		public decimal OBORQT { get; set; }

		/// <summary>
		/// Ordered quantity - alternate U/M
		/// </summary>
		public decimal OBORQA { get; set; }

		/// <summary>
		/// Remaining quantity - basic U/M
		/// </summary>
		public decimal OBRNQT { get; set; }

		/// <summary>
		/// Remaining quantity - alternate U/M
		/// </summary>
		public decimal OBRNQA { get; set; }

		/// <summary>
		/// Allocated quantity - basic U/M
		/// </summary>
		public decimal OBALQT { get; set; }

		/// <summary>
		/// Allocated quantity - alternate U/M
		/// </summary>
		public decimal OBALQA { get; set; }

		/// <summary>
		/// Picking list quantity - basic U/M
		/// </summary>
		public decimal OBPLQT { get; set; }

		/// <summary>
		/// Picking list quantity - alternate U/M
		/// </summary>
		public decimal OBPLQA { get; set; }

		/// <summary>
		/// Delivered quantity - basic U/M
		/// </summary>
		public decimal OBDLQT { get; set; }

		/// <summary>
		/// Delivered quantity - alternate U/M
		/// </summary>
		public decimal OBDLQA { get; set; }

		/// <summary>
		/// Invoiced quantity - basic U/M
		/// </summary>
		public decimal OBIVQT { get; set; }

		/// <summary>
		/// Invoiced quantity - alternate U/M
		/// </summary>
		public decimal OBIVQA { get; set; }

		/// <summary>
		/// Number of decimal places
		/// </summary>
		public decimal OBDCCD { get; set; }

		/// <summary>
		/// Alternate U/M
		/// </summary>
		public string OBALUN { get; set; }

		/// <summary>
		/// Number of decimal places - alternate U/M
		/// </summary>
		public decimal OBDCCA { get; set; }

		/// <summary>
		/// Conversion factor
		/// </summary>
		public decimal OBCOFA { get; set; }

		/// <summary>
		/// Conversion form
		/// </summary>
		public decimal OBDMCF { get; set; }

		/// <summary>
		/// Sales price unit of measure
		/// </summary>
		public string OBSPUN { get; set; }

		/// <summary>
		/// Price adjustment factor
		/// </summary>
		public decimal OBPCOF { get; set; }

		/// <summary>
		/// Number of decimal places - sales prc U/M
		/// </summary>
		public decimal OBDCCS { get; set; }

		/// <summary>
		/// Conversion factor - sales price U/M
		/// </summary>
		public decimal OBCOFS { get; set; }

		/// <summary>
		/// Conversion method - sales price U/M
		/// </summary>
		public decimal OBDMCS { get; set; }

		/// <summary>
		/// Alias number
		/// </summary>
		public string OBPOPN { get; set; }

		/// <summary>
		/// Alias type
		/// </summary>
		public decimal OBALWT { get; set; }

		/// <summary>
		/// Alias qualifier
		/// </summary>
		public string OBALWQ { get; set; }

		/// <summary>
		/// Sales price
		/// </summary>
		public decimal OBSAPR { get; set; }

		/// <summary>
		/// Sales price quantity
		/// </summary>
		public decimal OBSACD { get; set; }

		/// <summary>
		/// Price origin
		/// </summary>
		public string OBPRMO { get; set; }

		/// <summary>
		/// Status - discount
		/// </summary>
		public decimal OBDIC1 { get; set; }

		/// <summary>
		/// Status - discount
		/// </summary>
		public decimal OBDIC2 { get; set; }

		/// <summary>
		/// Status - discount
		/// </summary>
		public decimal OBDIC3 { get; set; }

		/// <summary>
		/// Status - discount
		/// </summary>
		public decimal OBDIC4 { get; set; }

		/// <summary>
		/// Status - discount
		/// </summary>
		public decimal OBDIC5 { get; set; }

		/// <summary>
		/// Status - discount
		/// </summary>
		public decimal OBDIC6 { get; set; }

		/// <summary>
		/// Discount 1
		/// </summary>
		public decimal OBDIP1 { get; set; }

		/// <summary>
		/// Discount 2
		/// </summary>
		public decimal OBDIP2 { get; set; }

		/// <summary>
		/// Discount 3
		/// </summary>
		public decimal OBDIP3 { get; set; }

		/// <summary>
		/// Discount 4
		/// </summary>
		public decimal OBDIP4 { get; set; }

		/// <summary>
		/// Discount 5
		/// </summary>
		public decimal OBDIP5 { get; set; }

		/// <summary>
		/// Discount 6
		/// </summary>
		public decimal OBDIP6 { get; set; }

		/// <summary>
		/// Discount amount 1
		/// </summary>
		public decimal OBDIA1 { get; set; }

		/// <summary>
		/// Discount amount 2
		/// </summary>
		public decimal OBDIA2 { get; set; }

		/// <summary>
		/// Discount amount 3
		/// </summary>
		public decimal OBDIA3 { get; set; }

		/// <summary>
		/// Discount amount 4
		/// </summary>
		public decimal OBDIA4 { get; set; }

		/// <summary>
		/// Discount amount 5
		/// </summary>
		public decimal OBDIA5 { get; set; }

		/// <summary>
		/// Discount amount 6
		/// </summary>
		public decimal OBDIA6 { get; set; }

		/// <summary>
		/// Statistics identity - discount 1
		/// </summary>
		public string OBCMP1 { get; set; }

		/// <summary>
		/// Statistics identity - discount 2
		/// </summary>
		public string OBCMP2 { get; set; }

		/// <summary>
		/// Statistics identity - discount 3
		/// </summary>
		public string OBCMP3 { get; set; }

		/// <summary>
		/// Statistics identity - discount 4
		/// </summary>
		public string OBCMP4 { get; set; }

		/// <summary>
		/// Statistics identity - discount 5
		/// </summary>
		public string OBCMP5 { get; set; }

		/// <summary>
		/// Statistics identity - discount 6
		/// </summary>
		public string OBCMP6 { get; set; }

		/// <summary>
		/// Discount base
		/// </summary>
		public string OBDIBE { get; set; }

		/// <summary>
		/// Discount relation
		/// </summary>
		public string OBDIRE { get; set; }

		/// <summary>
		/// Manually changeable discount
		/// </summary>
		public decimal OBDCHA { get; set; }

		/// <summary>
		/// Statistics field for discount
		/// </summary>
		public decimal OBDPST { get; set; }

		/// <summary>
		/// Discount presentation
		/// </summary>
		public decimal OBDDSU { get; set; }

		/// <summary>
		/// Internal discount
		/// </summary>
		public decimal OBIDSC { get; set; }

		/// <summary>
		/// User-defined accounting control object
		/// </summary>
		public string OBACRF { get; set; }

		/// <summary>
		/// Order total discount generating
		/// </summary>
		public decimal OBOTDI { get; set; }

		/// <summary>
		/// Requested delivery date
		/// </summary>
		public decimal OBDWDT { get; set; }

		/// <summary>
		/// Requested delivery time
		/// </summary>
		public decimal OBDWHM { get; set; }

		/// <summary>
		/// Confirmed delivery date
		/// </summary>
		public decimal OBCODT { get; set; }

		/// <summary>
		/// Confirmed delivery time
		/// </summary>
		public decimal OBCOHM { get; set; }

		/// <summary>
		/// Requested delivery date
		/// </summary>
		public decimal OBDWDZ { get; set; }

		/// <summary>
		/// Requested delivery time
		/// </summary>
		public decimal OBDWHZ { get; set; }

		/// <summary>
		/// Confirmed delivery date
		/// </summary>
		public decimal OBCODZ { get; set; }

		/// <summary>
		/// Confirmed delivery time
		/// </summary>
		public decimal OBCOHZ { get; set; }

		/// <summary>
		/// Time zone
		/// </summary>
		public string OBTIZO { get; set; }

		/// <summary>
		/// Delivery time slot
		/// </summary>
		public decimal OBDLTS { get; set; }

		/// <summary>
		/// Inventory accounting
		/// </summary>
		public decimal OBSTCD { get; set; }

		/// <summary>
		/// Price adjustment line
		/// </summary>
		public decimal OBPRCH { get; set; }

		/// <summary>
		/// Reference order category
		/// </summary>
		public decimal OBRORC { get; set; }

		/// <summary>
		/// Reference order number
		/// </summary>
		public string OBRORN { get; set; }

		/// <summary>
		/// Reference order line
		/// </summary>
		public decimal OBRORL { get; set; }

		/// <summary>
		/// Cost price
		/// </summary>
		public decimal OBUCOS { get; set; }

		/// <summary>
		/// Costing price quantity
		/// </summary>
		public decimal OBCOCD { get; set; }

		/// <summary>
		/// Standard cost code
		/// </summary>
		public decimal OBUCCD { get; set; }

		/// <summary>
		/// Sales campaign
		/// </summary>
		public string OBCMNO { get; set; }

		/// <summary>
		/// Main product
		/// </summary>
		public string OBHDPR { get; set; }

		/// <summary>
		/// Configuration number
		/// </summary>
		public decimal OBCFIN { get; set; }

		/// <summary>
		/// Simulation round
		/// </summary>
		public decimal OBECVS { get; set; }

		/// <summary>
		/// VAT code
		/// </summary>
		public decimal OBVTCD { get; set; }

		/// <summary>
		/// Joint delivery
		/// </summary>
		public string OBJDCD { get; set; }

		/// <summary>
		/// Delivery specification
		/// </summary>
		public string OBDLSP { get; set; }

		/// <summary>
		/// Line amount - order currency
		/// </summary>
		public decimal OBLNAM { get; set; }

		/// <summary>
		/// Line amount 2
		/// </summary>
		public decimal OBLNA2 { get; set; }

		/// <summary>
		/// Discount in kind line
		/// </summary>
		public decimal OBDINR { get; set; }

		/// <summary>
		/// Discount in kind line suffix
		/// </summary>
		public decimal OBDISX { get; set; }

		/// <summary>
		/// Blanket agreement number
		/// </summary>
		public string OBAGNO { get; set; }

		/// <summary>
		/// Customer - blanket agreement
		/// </summary>
		public string OBBAGC { get; set; }

		/// <summary>
		/// Start date - blanket agreement
		/// </summary>
		public decimal OBBAGD { get; set; }

		/// <summary>
		/// Price list
		/// </summary>
		public string OBPRRF { get; set; }

		/// <summary>
		/// Net price used
		/// </summary>
		public decimal OBNTCD { get; set; }

		/// <summary>
		/// Quantity
		/// </summary>
		public decimal OBCNQT { get; set; }

		/// <summary>
		/// EDIFACT price
		/// </summary>
		public decimal OBEDFP { get; set; }

		/// <summary>
		/// Salesperson
		/// </summary>
		public string OBSMCD { get; set; }

		/// <summary>
		/// Bonus generating
		/// </summary>
		public decimal OBBNCD { get; set; }

		/// <summary>
		/// Commission generating
		/// </summary>
		public decimal OBPRAC { get; set; }

		/// <summary>
		/// Business type - trade statistics (TST)
		/// </summary>
		public string OBVRCD { get; set; }

		/// <summary>
		/// Labor code - trade statistics (TST)
		/// </summary>
		public string OBECLC { get; set; }

		/// <summary>
		/// Country of origin
		/// </summary>
		public string OBORCO { get; set; }

		/// <summary>
		/// Text identity
		/// </summary>
		public decimal OBPRTX { get; set; }

		/// <summary>
		/// Text identity
		/// </summary>
		public decimal OBPOTX { get; set; }

		/// <summary>
		/// Data identity
		/// </summary>
		public decimal OBDTID { get; set; }

		/// <summary>
		/// Delivery schedule order
		/// </summary>
		public decimal OBDELS { get; set; }

		/// <summary>
		/// Partner
		/// </summary>
		public string OBE0PA { get; set; }

		/// <summary>
		/// Delivery schedule group
		/// </summary>
		public string OBDSGP { get; set; }

		/// <summary>
		/// Model/year
		/// </summary>
		public string OBMOYE { get; set; }

		/// <summary>
		/// Delivery note reference
		/// </summary>
		public string OBPUSN { get; set; }

		/// <summary>
		/// Delivery note reference qualifier
		/// </summary>
		public decimal OBPUTP { get; set; }

		/// <summary>
		/// Quantity qualifier
		/// </summary>
		public decimal OBQTQL { get; set; }

		/// <summary>
		/// Packaging terms
		/// </summary>
		public string OBTEPA { get; set; }

		/// <summary>
		/// Packaging
		/// </summary>
		public string OBPACT { get; set; }

		/// <summary>
		/// Customer´s packaging
		/// </summary>
		public string OBCUPA { get; set; }

		/// <summary>
		/// Standard quantity
		/// </summary>
		public decimal OBD1QT { get; set; }

		/// <summary>
		/// Customer number
		/// </summary>
		public string OBCUNO { get; set; }

		/// <summary>
		/// Customer´s order number
		/// </summary>
		public string OBCUOR { get; set; }

		/// <summary>
		/// Line number
		/// </summary>
		public decimal OBCUPO { get; set; }

		/// <summary>
		/// Line suffix
		/// </summary>
		public decimal OBCUSX { get; set; }

		/// <summary>
		/// Contribution margin check
		/// </summary>
		public decimal OBSMCC { get; set; }

		/// <summary>
		/// Transaction reason
		/// </summary>
		public string OBRSCD { get; set; }

		/// <summary>
		/// MUC trigger
		/// </summary>
		public decimal OBMUFT { get; set; }

		/// <summary>
		/// Internal transfer price
		/// </summary>
		public decimal OBINPR { get; set; }

		/// <summary>
		/// Internal transfer currency
		/// </summary>
		public string OBCUCT { get; set; }

		/// <summary>
		/// Abnormal demand
		/// </summary>
		public decimal OBABNO { get; set; }

		/// <summary>
		/// Project number
		/// </summary>
		public string OBPROJ { get; set; }

		/// <summary>
		/// Project element
		/// </summary>
		public string OBELNO { get; set; }

		/// <summary>
		/// Buying pattern
		/// </summary>
		public string OBBPAT { get; set; }

		/// <summary>
		/// Status - buying pattern
		/// </summary>
		public decimal OBBPST { get; set; }

		/// <summary>
		/// Overriding allocation method
		/// </summary>
		public decimal OBNOAA { get; set; }

		/// <summary>
		/// Customs procedure - export
		/// </summary>
		public string OBCPRE { get; set; }

		/// <summary>
		/// Harbor or airport
		/// </summary>
		public string OBHAFE { get; set; }

		/// <summary>
		/// Catch weight
		/// </summary>
		public decimal OBCAWE { get; set; }

		/// <summary>
		/// Location
		/// </summary>
		public string OBWHSL { get; set; }

		/// <summary>
		/// Lot number
		/// </summary>
		public string OBBANO { get; set; }

		/// <summary>
		/// Container
		/// </summary>
		public string OBCAMU { get; set; }

		/// <summary>
		/// Season
		/// </summary>
		public string OBSEA1 { get; set; }

		/// <summary>
		/// Address number
		/// </summary>
		public string OBADID { get; set; }

		/// <summary>
		/// Route
		/// </summary>
		public string OBROUT { get; set; }

		/// <summary>
		/// Route departure
		/// </summary>
		public decimal OBRODN { get; set; }

		/// <summary>
		/// Departure date
		/// </summary>
		public decimal OBDSDT { get; set; }

		/// <summary>
		/// Departure time
		/// </summary>
		public decimal OBDSHM { get; set; }

		/// <summary>
		/// Description
		/// </summary>
		public string OBDSTX { get; set; }

		/// <summary>
		/// Demand factor
		/// </summary>
		public decimal OBDEFC { get; set; }

		/// <summary>
		/// Planning date
		/// </summary>
		public decimal OBPLDT { get; set; }

		/// <summary>
		/// Planning time
		/// </summary>
		public decimal OBPLHM { get; set; }

		/// <summary>
		/// Reservation level
		/// </summary>
		public decimal OBSRCD { get; set; }

		/// <summary>
		/// Delivery split rule
		/// </summary>
		public string OBSPLC { get; set; }

		/// <summary>
		/// Shipping period
		/// </summary>
		public decimal OBDLBU { get; set; }

		/// <summary>
		/// Line number
		/// </summary>
		public decimal OBSPOS { get; set; }

		/// <summary>
		/// Entry date
		/// </summary>
		public decimal OBRGDT { get; set; }

		/// <summary>
		/// Entry time
		/// </summary>
		public decimal OBRGTM { get; set; }

		/// <summary>
		/// Change date
		/// </summary>
		public decimal OBLMDT { get; set; }

		/// <summary>
		/// Change number
		/// </summary>
		public decimal OBCHNO { get; set; }

		/// <summary>
		/// Changed by
		/// </summary>
		public string OBCHID { get; set; }
	}
}
