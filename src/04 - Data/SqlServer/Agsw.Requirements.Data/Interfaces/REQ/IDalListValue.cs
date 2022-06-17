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
	public interface IDalListValue
	{
		#region Sync Methods
		IEnumerable<ListValue> GetAll();
		IEnumerable<ListValue> GetByListId(Guid listId);
		ListValue GetByValueId(Guid valueId);
		int Insert(ListValue entity, string user);
		int Update(ListValue entity, string user);
		int Delete(Guid valueId);
		int DeleteByListId(Guid listId);
		#endregion

		#region Async Methods
		Task<IEnumerable<ListValue>> GetAllAsync();
		Task<IEnumerable<ListValue>> GetByListIdAsync(Guid listId);
		Task<ListValue> GetByValueIdAsync(Guid valueId);
		Task<int> InsertAsync(ListValue entity, string user);
		Task<int> UpdateAsync(ListValue entity, string user);
		Task<int> DeleteAsync(Guid valueId);
		Task<int> DeleteByListIdAsync(Guid listId);
		#endregion
	}
}
