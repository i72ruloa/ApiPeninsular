/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using TWCore.Settings;

namespace Agsw.Peninsular.Business.Zebra
{
	/// <summary>
	/// OrdersSettings
	/// </summary>
	public class ZebraSettings : SettingsBase
	{
		/// <summary>
		/// Pictures Path
		/// </summary>
		public string PicturesPath { get; set; }

		/// <summary>
		/// Logs Path
		/// </summary>
		public string LogsPath { get; set; }
	}
}
