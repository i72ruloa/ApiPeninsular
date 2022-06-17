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
	public interface IDalItem
	{
		#region Sync Methods
		IEnumerable<Item> GetAll();
		Item GetByArticulo(string articulo);
		int Insert(Item entity, string user);
		int Update(Item entity, string user);
		int Delete(string articulo);
		#endregion

		#region Async Methods
		Task<IEnumerable<Item>> GetAllAsync();
		Task<Item> GetByArticuloAsync(string articulo);
		Task<int> InsertAsync(Item entity, string user);
		Task<int> UpdateAsync(Item entity, string user);
		Task<int> DeleteAsync(string articulo);
		#endregion
	}
}
