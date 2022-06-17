/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Agsw.Peninsular.Data.Entities.QRY;

namespace Agsw.Peninsular.Data.Interfaces.QRY
{
	public interface IDalUserAuthorization
	{
		#region Sync Methods
		IEnumerable<UserAuthorization> GetAll();
		IEnumerable<UserAuthorization> GetByUserId(Guid userId);
		UserAuthorization GetByUserIdFunction(Guid userId, string function);
		int Insert(UserAuthorization entity, string createdUser);
		int Delete(Guid userId, string function);
		int DeleteByUserId(Guid userId);
		#endregion

		#region Async Methods
		Task<IEnumerable<UserAuthorization>> GetAllAsync();
		Task<IEnumerable<UserAuthorization>> GetByUserIdAsync(Guid userId);
		Task<UserAuthorization> GetByUserIdFunctionAsync(Guid userId, string function);
		Task<int> InsertAsync(UserAuthorization entity, string createdUser);
		Task<int> DeleteAsync(Guid userId, string function);
		Task<int> DeleteByUserIdAsync(Guid userId);
		#endregion
	}
}
