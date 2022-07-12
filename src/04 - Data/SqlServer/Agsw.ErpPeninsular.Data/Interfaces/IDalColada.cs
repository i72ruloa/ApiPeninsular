/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Agsw.ErpPeninsular.Data.Entities;

namespace Agsw.ErpPeninsular.Data.Interfaces
{
	public interface IDalColada
	{
		#region Sync Methods
		IEnumerable<Colada> GetByColada(string colada);
		#endregion

		#region Async Methods
		Task<IEnumerable<Colada>> GetByColadaAsync(string colada);
		#endregion
	}
}
