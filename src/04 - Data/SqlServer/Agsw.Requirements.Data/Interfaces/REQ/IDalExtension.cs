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
	public interface IDalExtension
	{
		#region Sync Methods
		IEnumerable<Extension> GetAll();
		Extension GetByExtensionId(Guid extensionId);
		int Insert(Extension entity, string user);
		int Update(Extension entity, string user);
		int Delete(Guid extensionId);
		#endregion

		#region Async Methods
		Task<IEnumerable<Extension>> GetAllAsync();
		Task<Extension> GetByExtensionIdAsync(Guid extensionId);
		Task<int> InsertAsync(Extension entity, string user);
		Task<int> UpdateAsync(Extension entity, string user);
		Task<int> DeleteAsync(Guid extensionId);
		#endregion
	}
}
