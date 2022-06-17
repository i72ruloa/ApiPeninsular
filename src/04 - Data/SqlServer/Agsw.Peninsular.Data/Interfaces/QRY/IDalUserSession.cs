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
	public interface IDalUserSession
	{
		#region Sync Methods
		IEnumerable<UserSession> GetAll();
		IEnumerable<UserSession> GetByUserId(Guid userId);
		UserSession GetByUserIdDeviceId(Guid userId, Guid deviceId);
		UserSession GetBySecurityId(Guid securityId);
		int Insert(UserSession entity);
		int Update(UserSession entity);
		int Delete(Guid userId, Guid deviceId);
		#endregion

		#region Async Methods
		Task<IEnumerable<UserSession>> GetAllAsync();
		Task<IEnumerable<UserSession>> GetByUserIdAsync(Guid userId);
		Task<UserSession> GetByUserIdDeviceIdAsync(Guid userId, Guid deviceId);
		Task<UserSession> GetBySecurityIdAsync(Guid securityId);
		Task<int> InsertAsync(UserSession entity);
		Task<int> UpdateAsync(UserSession entity);
		Task<int> DeleteAsync(Guid userId, Guid deviceId);
		#endregion
	}
}
