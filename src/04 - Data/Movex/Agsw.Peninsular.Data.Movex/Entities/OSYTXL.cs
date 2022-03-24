/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Peninsular.Data.Movex.Entities
{
	public class OSYTXL
	{
		/// <summary>
		/// Company
		/// </summary>
		public decimal TLCONO { get; set; }

		/// <summary>
		/// Division
		/// </summary>
		public string TLDIVI { get; set; }

		/// <summary>
		/// Text identity
		/// </summary>
		public decimal TLTXID { get; set; }

		/// <summary>
		/// Text block
		/// </summary>
		public string TLTXVR { get; set; }

		/// <summary>
		/// Language
		/// </summary>
		public string TLLNCD { get; set; }

		/// <summary>
		/// Line number
		/// </summary>
		public decimal TLLINO { get; set; }

		/// <summary>
		/// Text
		/// </summary>
		public string TLTX60 { get; set; }
	}
}
