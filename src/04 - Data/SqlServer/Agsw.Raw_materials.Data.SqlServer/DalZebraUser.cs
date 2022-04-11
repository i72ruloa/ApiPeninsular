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
using Agsw.RawMaterials.Data.Entities;
using Agsw.RawMaterials.Data.Interfaces;

namespace Agsw.RawMaterials.Data.SqlServer
{
	public class DalZebraUser : RawMaterialsDbDal, IDalZebraUser
	{
		#region Sync Methods
		public IEnumerable<ZebraUser> GetAll()
			=> Data.SelectElements("sp_zebra_users_GetAll", FillEntity);

		public ZebraUser GetById(Guid id)
			=> Data.SelectElement("sp_zebra_users_GetById", new { Id = id }, FillEntity);

		public ZebraUser GetByAccount(string account)
			=> Data.SelectElement("sp_zebra_users_GetByAccount", new { Account = account }, FillEntity);

		public int Insert(ZebraUser entity)
			=> Data.ExecuteNonQuery("sp_zebra_users_Ins", GetParameters(entity));

		public int Update(ZebraUser entity)
			=> Data.ExecuteNonQuery("sp_zebra_users_Upd", GetParameters(entity));

		public int Delete(Guid id)
			=> Data.ExecuteNonQuery("sp_zebra_users_Del", new { Id = id });
		#endregion

		#region Async Methods
		public Task<IEnumerable<ZebraUser>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_zebra_users_GetAll", FillEntity);

		public Task<ZebraUser> GetByIdAsync(Guid id)
			=> DataAsync.SelectElementAsync("sp_zebra_users_GetById", new { Id = id }, FillEntity);

		public Task<ZebraUser> GetByAccountAsync(string account)
			=> DataAsync.SelectElementAsync("sp_zebra_users_GetByAccount", new { Account = account }, FillEntity);

		public Task<int> InsertAsync(ZebraUser entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_users_Ins", GetParameters(entity));

		public Task<int> UpdateAsync(ZebraUser entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_users_Upd", GetParameters(entity));

		public Task<int> DeleteAsync(Guid id)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_users_Del", new { Id = id });
		#endregion

		#region Private Methods
		private static ZebraUser FillEntity(EntityBinder binder, object[] rowValues)
		{
			var zebraUser = binder.Bind<ZebraUser>(rowValues);
			return zebraUser;
		}
		private static Dictionary<string, object> GetParameters(ZebraUser entity)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");

			var param = new Dictionary<string, object>
			{
				["@Id"] = entity.Id,
				["@Account"] = entity.Account,
				["@Password"] = entity.Password,
				["@Firstname"] = entity.Firstname,
				["@Lastname"] = entity.Lastname,
				["@Status"] = entity.Status
			};

			return param;
		}
		#endregion
	}
}
