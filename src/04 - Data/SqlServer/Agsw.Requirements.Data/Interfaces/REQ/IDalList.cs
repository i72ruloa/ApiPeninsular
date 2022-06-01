/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Agsw.Requirements.Data.Entities.REQ;

namespace Agsw.Requirements.Data.Interfaces.REQ
{
	public interface IDalList
	{
		#region Sync Methods
		IEnumerable<List> GetAll();
		List GetByListId(Guid listId);
		int Insert(List entity, string user);
		int Update(List entity, string user);
		int Delete(Guid listId);
		#endregion

		#region Async Methods
		Task<IEnumerable<List>> GetAllAsync();
		Task<List> GetByListIdAsync(Guid listId);
		Task<int> InsertAsync(List entity, string user);
		Task<int> UpdateAsync(List entity, string user);
		Task<int> DeleteAsync(Guid listId);
		#endregion
	}
}
