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
	public class DalUserAuthorization : BackendDbDal, IDalUserAuthorization
	{
		#region Sync Methods
		public IEnumerable<UserAuthorization> GetAll()
			=> Data.SelectElements("sp_QRY_USERS_AUTHORIZATIONS_GetAll", FillEntity);

		public IEnumerable<UserAuthorization> GetByUserId(Guid userId)
			=> Data.SelectElements("sp_QRY_USERS_AUTHORIZATIONS_GetByUserId", new { UserId = userId }, FillEntity);

		public UserAuthorization GetByUserIdFunction(Guid userId, string function)
			=> Data.SelectElement("sp_QRY_USERS_AUTHORIZATIONS_GetByUserIdFunction", new { UserId = userId, Function = function }, FillEntity);

		public int Insert(UserAuthorization entity, string createdUser)
			=> Data.ExecuteNonQuery("sp_QRY_USERS_AUTHORIZATIONS_Ins", GetParameters(entity, createdUser));

		public int Delete(Guid userId, string function)
			=> Data.ExecuteNonQuery("sp_QRY_USERS_AUTHORIZATIONS_Del", new { UserId = userId, Function = function });

		public int DeleteByUserId(Guid userId)
			=> Data.ExecuteNonQuery("sp_QRY_USERS_AUTHORIZATIONS_DelByUserId", new { UserId = userId });
		#endregion

		#region Async Methods
		public Task<IEnumerable<UserAuthorization>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_QRY_USERS_AUTHORIZATIONS_GetAll", FillEntity);

		public Task<IEnumerable<UserAuthorization>> GetByUserIdAsync(Guid userId)
			=> DataAsync.SelectElementsAsync("sp_QRY_USERS_AUTHORIZATIONS_GetByUserId", new { UserId = userId }, FillEntity);

		public Task<UserAuthorization> GetByUserIdFunctionAsync(Guid userId, string function)
			=> DataAsync.SelectElementAsync("sp_QRY_USERS_AUTHORIZATIONS_GetByUserIdFunction", new { UserId = userId, Function = function }, FillEntity);

		public Task<int> InsertAsync(UserAuthorization entity, string createdUser)
			=> DataAsync.ExecuteNonQueryAsync("sp_QRY_USERS_AUTHORIZATIONS_Ins", GetParameters(entity, createdUser));

		public Task<int> DeleteAsync(Guid userId, string function)
			=> DataAsync.ExecuteNonQueryAsync("sp_QRY_USERS_AUTHORIZATIONS_Del", new { UserId = userId, Function = function });

		public Task<int> DeleteByUserIdAsync(Guid userId)
			=> DataAsync.ExecuteNonQueryAsync("sp_QRY_USERS_AUTHORIZATIONS_DelByUserId", new { UserId = userId });
		#endregion

		#region Private Methods
		private static UserAuthorization FillEntity(EntityBinder binder, object[] rowValues)
		{
			var userAuthorization = binder.Bind<UserAuthorization>(rowValues);
			userAuthorization.User = binder.Bind<User>(rowValues, "QRY_USERS_%");
			return userAuthorization;
		}
		private static Dictionary<string, object> GetParameters(UserAuthorization entity, string user)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");
			Ensure.ArgumentNotNull(user, "The user can't be null");

			var param = new Dictionary<string, object>
			{
				["@UserId"] = entity.User.UserId,
				["@Function"] = entity.Function,
				["@CreatedUser"] = user
			};

			return param;
		}
		#endregion
	}
}
