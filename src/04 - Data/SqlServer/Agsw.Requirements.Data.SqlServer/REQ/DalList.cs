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
using Agsw.Requirements.Data.Entities.REQ;
using Agsw.Requirements.Data.Interfaces.REQ;

namespace Agsw.Requirements.Data.SqlServer.REQ
{
	public class DalList : RequirementsDbDal, IDalList
	{
		#region Sync Methods
		public IEnumerable<List> GetAll()
			=> Data.SelectElements("sp_REQ_LISTS_GetAll", FillEntity);

		public List GetByListId(Guid listId)
			=> Data.SelectElement("sp_REQ_LISTS_GetByListId", new { ListId = listId }, FillEntity);

		public int Insert(List entity, string user)
			=> Data.ExecuteNonQuery("sp_REQ_LISTS_Ins", GetParameters(entity, user, "Insert"));

		public int Update(List entity, string user)
			=> Data.ExecuteNonQuery("sp_REQ_LISTS_Upd", GetParameters(entity, user, "Update"));

		public int Delete(Guid listId)
			=> Data.ExecuteNonQuery("sp_REQ_LISTS_Del", new { ListId = listId });
		#endregion

		#region Async Methods
		public Task<IEnumerable<List>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_REQ_LISTS_GetAll", FillEntity);

		public Task<List> GetByListIdAsync(Guid listId)
			=> DataAsync.SelectElementAsync("sp_REQ_LISTS_GetByListId", new { ListId = listId }, FillEntity);

		public Task<int> InsertAsync(List entity, string user)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_LISTS_Ins", GetParameters(entity, user, "Insert"));

		public Task<int> UpdateAsync(List entity, string user)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_LISTS_Upd", GetParameters(entity, user, "Update"));

		public Task<int> DeleteAsync(Guid listId)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_LISTS_Del", new { ListId = listId });
		#endregion

		#region Private Methods
		private static List FillEntity(EntityBinder binder, object[] rowValues)
		{
			var list = binder.Bind<List>(rowValues);
			return list;
		}
		private static Dictionary<string, object> GetParameters(List entity, string user, string transaction)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");
			Ensure.ArgumentNotNull(user, "The list can't be null");
			Ensure.ArgumentNotNull(transaction, "The transaction can't be null");

			var param = new Dictionary<string, object>
			{
				["@ListId"] = entity.ListId,
				["@Description"] = entity.Description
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
