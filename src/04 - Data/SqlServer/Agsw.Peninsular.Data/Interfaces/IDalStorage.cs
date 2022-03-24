/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Threading.Tasks;
using Agsw.Peninsular.Data.Entities;

namespace Agsw.Peninsular.Data.Interfaces
{
	public interface IDalStorage
	{
		#region Sync Methods
		Storage Get();
		Storage IncreaseVersion();
		#endregion

		#region Async Methods
		Task<Storage> GetAsync();
		Task<Storage> IncreaseVersionAsync();
		#endregion
	}
}
