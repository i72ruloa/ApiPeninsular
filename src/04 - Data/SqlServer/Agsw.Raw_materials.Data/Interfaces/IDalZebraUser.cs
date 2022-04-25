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
	public interface IDalZebraUser
	{
		#region Sync Methods
		IEnumerable<ZebraUser> GetAll();
		ZebraUser GetById(Guid id);
		ZebraUser GetByAccount(string account);
		int Insert(ZebraUser entity);
		int Update(ZebraUser entity);
		int Delete(Guid id);
		#endregion

		#region Async Methods
		Task<IEnumerable<ZebraUser>> GetAllAsync();
		Task<ZebraUser> GetByIdAsync(Guid id);
		Task<ZebraUser> GetByAccountAsync(string account);
		Task<int> InsertAsync(ZebraUser entity);
		Task<int> UpdateAsync(ZebraUser entity);
		Task<int> DeleteAsync(Guid id);
		#endregion
	}
}
