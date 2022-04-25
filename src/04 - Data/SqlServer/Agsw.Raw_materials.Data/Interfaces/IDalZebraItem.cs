/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Agsw.RawMaterials.Data.Entities;

namespace Agsw.RawMaterials.Data.Interfaces
{
	public interface IDalZebraItem
	{
		#region Sync Methods
		IEnumerable<ZebraItem> GetAll();
		ZebraItem GetByItno(string itno);
		int Insert(ZebraItem entity);
		int Update(ZebraItem entity);
		int Delete(string itno);
		#endregion

		#region Async Methods
		Task<IEnumerable<ZebraItem>> GetAllAsync();
		Task<ZebraItem> GetByItnoAsync(string itno);
		Task<int> InsertAsync(ZebraItem entity);
		Task<int> UpdateAsync(ZebraItem entity);
		Task<int> DeleteAsync(string itno);
		#endregion
	}
}
