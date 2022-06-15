/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TWCore;
using TWCore.Data;
using Agsw.Peninsular.Data.Entities.QRY;
using Agsw.Peninsular.Data.Interfaces.QRY;

namespace Agsw.Peninsular.Data.SqlServer.QRY
{
	public class DalUserSession : BackendDbDal, IDalUserSession
	{
		#region Sync Methods
		public IEnumerable<UserSession> GetAll()
			=> Data.SelectElements("sp_QRY_USERS_SESSIONS_GetAll", FillEntity);

		public IEnumerable<UserSession> GetByUserId(Guid userId)
			=> Data.SelectElements("sp_QRY_USERS_SESSIONS_GetByUserId", new { UserId = userId }, FillEntity);

		public UserSession GetByUserIdDeviceId(Guid userId, Guid deviceId)
			=> Data.SelectElement("sp_QRY_USERS_SESSIONS_GetByUserIdDeviceId", new { UserId = userId, DeviceId = deviceId }, FillEntity);

		public UserSession GetBySecurityId(Guid securityId)
			=> Data.SelectElement("sp_QRY_USERS_SESSIONS_GetBySecurityId", new { SecurityId = securityId }, FillEntity);

		public int Insert(UserSession entity)
			=> Data.ExecuteNonQuery("sp_QRY_USERS_SESSIONS_Ins", GetParameters(entity));

		public int Update(UserSession entity)
			=> Data.ExecuteNonQuery("sp_QRY_USERS_SESSIONS_Upd", GetParameters(entity));

		public int Delete(Guid userId, Guid deviceId)
			=> Data.ExecuteNonQuery("sp_QRY_USERS_SESSIONS_Del", new { UserId = userId, DeviceId = deviceId });
		#endregion

		#region Async Methods
		public Task<IEnumerable<UserSession>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_QRY_USERS_SESSIONS_GetAll", FillEntity);

		public Task<IEnumerable<UserSession>> GetByUserIdAsync(Guid userId)
			=> DataAsync.SelectElementsAsync("sp_QRY_USERS_SESSIONS_GetByUserId", new { UserId = userId }, FillEntity);

		public Task<UserSession> GetByUserIdDeviceIdAsync(Guid userId, Guid deviceId)
			=> DataAsync.SelectElementAsync("sp_QRY_USERS_SESSIONS_GetByUserIdDeviceId", new { UserId = userId, DeviceId = deviceId }, FillEntity);

		public Task<UserSession> GetBySecurityIdAsync(Guid securityId)
			=> DataAsync.SelectElementAsync("sp_QRY_USERS_SESSIONS_GetBySecurityId", new { SecurityId = securityId }, FillEntity);

		public Task<int> InsertAsync(UserSession entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_QRY_USERS_SESSIONS_Ins", GetParameters(entity));

		public Task<int> UpdateAsync(UserSession entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_QRY_USERS_SESSIONS_Upd", GetParameters(entity));

		public Task<int> DeleteAsync(Guid userId, Guid deviceId)
			=> DataAsync.ExecuteNonQueryAsync("sp_QRY_USERS_SESSIONS_Del", new { UserId = userId, DeviceId = deviceId });
		#endregion

		#region Private Methods
		private static UserSession FillEntity(EntityBinder binder, object[] rowValues)
		{
			var userSession = binder.Bind<UserSession>(rowValues);
			userSession.User = binder.Bind<User>(rowValues, "QRY_USERS_%");
			return userSession;
		}
		private static Dictionary<string, object> GetParameters(UserSession entity)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");

			var param = new Dictionary<string, object>
			{
				["@UserId"] = entity.User.UserId,
				["@DeviceId"] = entity.DeviceId,
				["@SecurityId"] = entity.SecurityId,
				["@Description"] = entity.Description,
				["@LastLogin"] = entity.LastLogin,
				["@LastTransaction"] = entity.LastTransaction,
				["@LastTransactionTime"] = entity.LastTransactionTime
			};

			return param;
		}
		#endregion
	}
}
