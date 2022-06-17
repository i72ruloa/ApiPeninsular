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
using Agsw.Requirements.Data.Entities.QRY;
using Agsw.Requirements.Data.Interfaces.QRY;

namespace Agsw.Requirements.Data.SqlServer.QRY
{
	public class DalUser : RequirementsDbDal, IDalUser
	{
		#region Sync Methods
		public IEnumerable<User> GetAll()
			=> Data.SelectElements("sp_REQ_USERS_GetAll", FillEntity);

		public IEnumerable<User> Search(string search)
			=> Data.SelectElements("sp_REQ_USERS_Search", new { Search = search }, FillEntity);

		public IEnumerable<User> FriendSearch(Guid userId, string search)
			=> Data.SelectElements("sp_REQ_FRIENDS_Search", new { UserId = userId, Search = search }, FillEntity);

		public User GetByUserId(Guid userId)
			=> Data.SelectElement("sp_REQ_USERS_GetByUserId", new { UserId = userId }, FillEntity);

		public User GetByAccount(string account)
			=> Data.SelectElement("sp_REQ_USERS_GetByAccount", new { Account = account }, FillEntity);

		public User GetBySecurityId(Guid securityId)
			=> Data.SelectElement("sp_REQ_USERS_GetBySecurityId", new { SecurityId = securityId }, FillEntity);

		public int Insert(User entity, string createdUser)
			=> Data.ExecuteNonQuery("sp_REQ_USERS_Ins", GetParameters(entity, createdUser, "Insert"));

		public int Update(User entity, string updatedUser)
			=> Data.ExecuteNonQuery("sp_REQ_USERS_Upd", GetParameters(entity, updatedUser, "Update"));

		public int Delete(Guid userId)
			=> Data.ExecuteNonQuery("sp_REQ_USERS_Del", new { UserId = userId });
		#endregion

		#region Async Methods
		public Task<IEnumerable<User>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_REQ_USERS_GetAll", FillEntity);

		public Task<IEnumerable<User>> SearchAsync(string search)
			=> DataAsync.SelectElementsAsync("sp_REQ_USERS_Search", new { Search = "%" + search.Trim() + "%" }, FillEntity);

		public Task<IEnumerable<User>> FriendSearchAsync(Guid userId,  string search)
			=> DataAsync.SelectElementsAsync("sp_REQ_FRIENDS_Search", new { UserId = userId, Search = "%" + search.Trim() + "%" }, FillEntity);

		public Task<User> GetByUserIdAsync(Guid userId)
			=> DataAsync.SelectElementAsync("sp_REQ_USERS_GetByUserId", new { UserId = userId }, FillEntity);

		public Task<User> GetByAccountAsync(string account)
			=> DataAsync.SelectElementAsync("sp_REQ_USERS_GetByAccount", new { Account = account }, FillEntity);

		public Task<User> GetBySecurityIdAsync(Guid securityId)
			=> DataAsync.SelectElementAsync("sp_REQ_USERS_GetBySecurityId", new { SecurityId = securityId }, FillEntity);

		public Task<int> InsertAsync(User entity, string createdUser)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_USERS_Ins", GetParameters(entity, createdUser, "Insert"));

		public Task<int> UpdateAsync(User entity, string updatedUser)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_USERS_Upd", GetParameters(entity, updatedUser, "Update"));

		public Task<int> DeleteAsync(Guid userId)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_USERS_Del", new { UserId = userId });
		#endregion

		#region Private Methods
		private static User FillEntity(EntityBinder binder, object[] rowValues)
		{
			var user = binder.Bind<User>(rowValues);
			return user;
		}
		private static Dictionary<string, object> GetParameters(User entity, string user, string transaction)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");
			Ensure.ArgumentNotNull(user, "The user can't be null");
			Ensure.ArgumentNotNull(transaction, "The transaction can't be null");

			var param = new Dictionary<string, object>
			{
				["@UserId"] = entity.UserId,
				["@Account"] = entity.Account,
				["@Password"] = entity.Password,
				["@FirstName"] = entity.FirstName,
				["@LastName"] = entity.LastName,
				["@Admin"] = entity.Admin,
				["@Status"] = entity.Status
			};

			switch (transaction)
			{
				case "Insert":
					param.Add("CreatedUser", user);
					break;
				case "Update":
					param.Add("UpdatedUser", user);
					break;
			}

			return param;
		}
		#endregion
	}
}
