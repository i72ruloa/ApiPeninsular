/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Agsw.Requirements.Data.Entities.QRY;

namespace Agsw.Requirements.Data.Interfaces.QRY
{
	public interface IDalUser
	{
		#region Sync Methods
		IEnumerable<User> GetAll();
		IEnumerable<User> Search(string search);
		IEnumerable<User> FriendSearch(Guid userId, string search);
		User GetByUserId(Guid userId);
		User GetByAccount(string account);
		User GetBySecurityId(Guid securityId);
		int Insert(User entity, string createdUser);
		int Update(User entity, string updatedUser);
		int Delete(Guid userId);
		#endregion

		#region Async Methods
		Task<IEnumerable<User>> GetAllAsync();
		Task<IEnumerable<User>> SearchAsync(string search);
		Task<IEnumerable<User>> FriendSearchAsync(Guid userId, string search);
		Task<User> GetByUserIdAsync(Guid userId);
		Task<User> GetByAccountAsync(string account);
		Task<User> GetBySecurityIdAsync(Guid securityId);
		Task<int> InsertAsync(User entity, string createdUser);
		Task<int> UpdateAsync(User entity, string updatedUser);
		Task<int> DeleteAsync(Guid userId);
		#endregion
	}
}
