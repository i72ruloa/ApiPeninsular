/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Peninsular.Data.Movex.Entities
{
	public class OXHEAD
	{
		/// <summary>
		/// Company
		/// </summary>
		public decimal OACONO { get; set; }

		/// <summary>
		/// Division
		/// </summary>
		public string OADIVI { get; set; }

		/// <summary>
		/// Customer order number
		/// </summary>
		public string OAORNO { get; set; }

		/// <summary>
		/// Delivery index
		/// </summary>
		public decimal OADLIX { get; set; }

		/// <summary>
		/// Customer order type
		/// </summary>
		public string OAORTP { get; set; }

		/// <summary>
		/// Facility
		/// </summary>
		public string OAFACI { get; set; }

		/// <summary>
		/// Warehouse
		/// </summary>
		public string OAWHLO { get; set; }

		/// <summary>
		/// Highest status - customer order
		/// </summary>
		public string OAORST { get; set; }

		/// <summary>
		/// Lowest status - customer order
		/// </summary>
		public string OAORSL { get; set; }

		/// <summary>
		/// Business chain - level 1
		/// </summary>
		public string OACHL1 { get; set; }

		/// <summary>
		/// Business chain - level 2
		/// </summary>
		public string OACHL2 { get; set; }

		/// <summary>
		/// Business chain - level 3
		/// </summary>
		public string OACHL3 { get; set; }

		/// <summary>
		/// Business chain - level 4
		/// </summary>
		public string OACHL4 { get; set; }

		/// <summary>
		/// Customer number
		/// </summary>
		public string OACUNO { get; set; }

		/// <summary>
		/// Order date
		/// </summary>
		public decimal OAORDT { get; set; }

		/// <summary>
		/// Customer´s purchase order date
		/// </summary>
		public decimal OACUDT { get; set; }

		/// <summary>
		/// Requested delivery date
		/// </summary>
		public decimal OARLDT { get; set; }

		/// <summary>
		/// Requested delivery time
		/// </summary>
		public decimal OARLHM { get; set; }

		/// <summary>
		/// Requested delivery date
		/// </summary>
		public decimal OARLDZ { get; set; }

		/// <summary>
		/// Requested delivery time
		/// </summary>
		public decimal OARLHZ { get; set; }

		/// <summary>
		/// Time zone
		/// </summary>
		public string OATIZO { get; set; }

		/// <summary>
		/// Transaction time
		/// </summary>
		public decimal OATRTM { get; set; }

		/// <summary>
		/// Released for allocation
		/// </summary>
		public decimal OARLFA { get; set; }

		/// <summary>
		/// Released for print of picking list
		/// </summary>
		public decimal OARLTD { get; set; }

		/// <summary>
		/// Manual due date
		/// </summary>
		public decimal OADMDT { get; set; }

		/// <summary>
		/// Value date
		/// </summary>
		public decimal OACURD { get; set; }

		/// <summary>
		/// Earliest delivery date
		/// </summary>
		public decimal OAFDDT { get; set; }

		/// <summary>
		/// Priority
		/// </summary>
		public decimal OAOPRI { get; set; }

		/// <summary>
		/// Summary invoice
		/// </summary>
		public decimal OAAICD { get; set; }

		/// <summary>
		/// Customer order stop
		/// </summary>
		public decimal OAOBLC { get; set; }

		/// <summary>
		/// Allocation check method
		/// </summary>
		public decimal OAALCM { get; set; }

		/// <summary>
		/// EU triangular trade
		/// </summary>
		public decimal OAECTT { get; set; }

		/// <summary>
		/// Transportation planning interface
		/// </summary>
		public decimal OATSIN { get; set; }

		/// <summary>
		/// Update order received statistics
		/// </summary>
		public decimal OAOT38 { get; set; }

		/// <summary>
		/// Language
		/// </summary>
		public string OALNCD { get; set; }

		/// <summary>
		/// Payment terms
		/// </summary>
		public string OATEPY { get; set; }

		/// <summary>
		/// Cash discount term
		/// </summary>
		public string OATECD { get; set; }

		/// <summary>
		/// Delivery method
		/// </summary>
		public string OAMODL { get; set; }

		/// <summary>
		/// Delivery terms
		/// </summary>
		public string OATEDL { get; set; }

		/// <summary>
		/// Terms text
		/// </summary>
		public string OATEL2 { get; set; }

		/// <summary>
		/// Packaging terms
		/// </summary>
		public string OATEPA { get; set; }

		/// <summary>
		/// Address number
		/// </summary>
		public string OAADID { get; set; }

		/// <summary>
		/// Salesperson
		/// </summary>
		public string OASMCD { get; set; }

		/// <summary>
		/// Quotation number
		/// </summary>
		public string OAOFNO { get; set; }

		/// <summary>
		/// Our reference
		/// </summary>
		public string OAOREF { get; set; }

		/// <summary>
		/// Your reference 1
		/// </summary>
		public string OAYREF { get; set; }

		/// <summary>
		/// Customer´s order number
		/// </summary>
		public string OACUOR { get; set; }

		/// <summary>
		/// Project number
		/// </summary>
		public string OAPROJ { get; set; }

		/// <summary>
		/// Project element
		/// </summary>
		public string OAELNO { get; set; }

		/// <summary>
		/// Contact method
		/// </summary>
		public string OAWCON { get; set; }

		/// <summary>
		/// Business type - trade statistics (TST)
		/// </summary>
		public string OAVRCD { get; set; }

		/// <summary>
		/// Statistics identity 1 customer
		/// </summary>
		public string OAFRE1 { get; set; }

		/// <summary>
		/// Payer
		/// </summary>
		public string OAPYNO { get; set; }

		/// <summary>
		/// Invoice recipient
		/// </summary>
		public string OAINRC { get; set; }

		/// <summary>
		/// Blanket agreement number
		/// </summary>
		public string OAAGNO { get; set; }

		/// <summary>
		/// Customer - blanket agreement
		/// </summary>
		public string OABAGC { get; set; }

		/// <summary>
		/// Start date - blanket agreement
		/// </summary>
		public decimal OABAGD { get; set; }

		/// <summary>
		/// Price list
		/// </summary>
		public string OAPRRF { get; set; }

		/// <summary>
		/// Discount model
		/// </summary>
		public string OADISY { get; set; }

		/// <summary>
		/// Service charge
		/// </summary>
		public string OAEXCD { get; set; }

		/// <summary>
		/// VAT included
		/// </summary>
		public decimal OATINC { get; set; }

		/// <summary>
		/// VAT code
		/// </summary>
		public decimal OAVTCD { get; set; }

		/// <summary>
		/// VAT duty
		/// </summary>
		public string OAVTTP { get; set; }

		/// <summary>
		/// Local currency
		/// </summary>
		public string OALOCD { get; set; }

		/// <summary>
		/// Currency
		/// </summary>
		public string OACUCD { get; set; }

		/// <summary>
		/// Number of decimal places
		/// </summary>
		public decimal OADCCD { get; set; }

		/// <summary>
		/// Exchange rate type
		/// </summary>
		public decimal OACRTP { get; set; }

		/// <summary>
		/// Future rate agreement number
		/// </summary>
		public string OAFECN { get; set; }

		/// <summary>
		/// Exchange rate
		/// </summary>
		public decimal OAARAT { get; set; }

		/// <summary>
		/// Currency conversion method
		/// </summary>
		public decimal OADMCU { get; set; }

		/// <summary>
		/// Recipient agreement type 9 - bonus
		/// </summary>
		public string OABREC { get; set; }

		/// <summary>
		/// Recipient agreement type 1 - commission
		/// </summary>
		public string OAAGNT { get; set; }

		/// <summary>
		/// Gross weight
		/// </summary>
		public decimal OAGRWE { get; set; }

		/// <summary>
		/// Net weight
		/// </summary>
		public decimal OANEWE { get; set; }

		/// <summary>
		/// Volume
		/// </summary>
		public decimal OAVOL3 { get; set; }

		/// <summary>
		/// Total order cost
		/// </summary>
		public decimal OACOAM { get; set; }

		/// <summary>
		/// Order value gross
		/// </summary>
		public decimal OABRAM { get; set; }

		/// <summary>
		/// Total order value gross
		/// </summary>
		public decimal OABRLA { get; set; }

		/// <summary>
		/// Net order value
		/// </summary>
		public decimal OANTAM { get; set; }

		/// <summary>
		/// Total order value net
		/// </summary>
		public decimal OANTLA { get; set; }

		/// <summary>
		/// Remains to invoice in advance
		/// </summary>
		public decimal OARPIV { get; set; }

		/// <summary>
		/// Advance invoiced
		/// </summary>
		public decimal OAIPIV { get; set; }

		/// <summary>
		/// Order total discount generating amount
		/// </summary>
		public decimal OAOTBA { get; set; }

		/// <summary>
		/// Order total discount - percentage
		/// </summary>
		public decimal OAOTDP { get; set; }

		/// <summary>
		/// Discount origin
		/// </summary>
		public decimal OADICD { get; set; }

		/// <summary>
		/// Discount campaign
		/// </summary>
		public string OACMPN { get; set; }

		/// <summary>
		/// Total price
		/// </summary>
		public decimal OATOPR { get; set; }

		/// <summary>
		/// Number of noninventory order lines
		/// </summary>
		public decimal OANBNS { get; set; }

		/// <summary>
		/// Order entry in progress
		/// </summary>
		public decimal OAHOCD { get; set; }

		/// <summary>
		/// Charge model
		/// </summary>
		public string OACHSY { get; set; }

		/// <summary>
		/// Labor code - trade statistics (TST)
		/// </summary>
		public string OAECLC { get; set; }

		/// <summary>
		/// Customs procedure - export
		/// </summary>
		public string OACPRE { get; set; }

		/// <summary>
		/// Harbor or airport
		/// </summary>
		public string OAHAFE { get; set; }

		/// <summary>
		/// Tax code
		/// </summary>
		public string OATAXC { get; set; }

		/// <summary>
		/// Job name
		/// </summary>
		public string OAJNA { get; set; }

		/// <summary>
		/// Job number
		/// </summary>
		public decimal OAJNU { get; set; }

		/// <summary>
		/// Text identity
		/// </summary>
		public decimal OATXID { get; set; }

		/// <summary>
		/// Text identity
		/// </summary>
		public decimal OAPRTX { get; set; }

		/// <summary>
		/// Text identity
		/// </summary>
		public decimal OAPOTX { get; set; }

		/// <summary>
		/// Data identity
		/// </summary>
		public decimal OADTID { get; set; }

		/// <summary>
		/// Route
		/// </summary>
		public string OAROUT { get; set; }

		/// <summary>
		/// Route departure
		/// </summary>
		public decimal OARODN { get; set; }

		/// <summary>
		/// Delivery specification
		/// </summary>
		public string OADLSP { get; set; }

		/// <summary>
		/// Description
		/// </summary>
		public string OADSTX { get; set; }

		/// <summary>
		/// Entry date
		/// </summary>
		public decimal OARGDT { get; set; }

		/// <summary>
		/// Entry time
		/// </summary>
		public decimal OARGTM { get; set; }

		/// <summary>
		/// Change date
		/// </summary>
		public decimal OALMDT { get; set; }

		/// <summary>
		/// Change number
		/// </summary>
		public decimal OACHNO { get; set; }

		/// <summary>
		/// Changed by
		/// </summary>
		public string OACHID { get; set; }
	}
}
