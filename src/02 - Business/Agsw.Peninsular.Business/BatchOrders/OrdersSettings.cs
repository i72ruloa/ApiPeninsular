/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using TWCore.Settings;

namespace Agsw.Peninsular.Data.Movex.Db2
{
	/// <summary>
	/// OrdersSettings
	/// </summary>
	public class OrdersSettings : SettingsBase
	{
		/// <summary>
		/// BachOrdersWait
		/// </summary>
		public bool BachOrdersWait { get; set; }

		/// <summary>
		/// Users
		/// </summary>
		public string Users { get; set; }
	}
}
