/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Peninsular.Api.Common.Server.Models
{
	/// <summary>
	/// IWebClientInfo
	/// </summary>
	public interface IWebClientInfo
	{
		/// <summary>
		/// WebInfo
		/// </summary>
		WebInfo WebInfo { get; set; }

		/// <summary>
		/// ClientInfo
		/// </summary>
		ClientInfo ClientInfo { get; set; }
	}
}
