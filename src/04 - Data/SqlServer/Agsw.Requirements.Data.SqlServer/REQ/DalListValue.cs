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
	public class DalListValue : RequirementsDbDal, IDalListValue
	{
		#region Sync Methods
		public IEnumerable<ListValue> GetAll()
			=> Data.SelectElements("sp_REQ_LISTS_VALUES_GetAll", FillEntity);

		public IEnumerable<ListValue> GetByListId(Guid listId)
			=> Data.SelectElements("sp_REQ_LISTS_VALUES_GetByListId", new { ListId = listId }, FillEntity);

		public ListValue GetByValueId(Guid valueId)
			=> Data.SelectElement("sp_REQ_LISTS_VALUES_GetByValueId", new { ValueId = valueId }, FillEntity);

		public int Insert(ListValue entity, string user)
			=> Data.ExecuteNonQuery("sp_REQ_LISTS_VALUES_Ins", GetParameters(entity, user, "Insert"));

		public int Update(ListValue entity, string user)
			=> Data.ExecuteNonQuery("sp_REQ_LISTS_VALUES_Upd", GetParameters(entity, user, "Update"));

		public int Delete(Guid valueId)
			=> Data.ExecuteNonQuery("sp_REQ_LISTS_VALUES_Del", new { ValueId = valueId });

		public int DeleteByListId(Guid listId)
			=> Data.ExecuteNonQuery("sp_REQ_LISTS_VALUES_DelByListId", new { ListId = listId });
		#endregion

		#region Async Methods
		public Task<IEnumerable<ListValue>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_REQ_LISTS_VALUES_GetAll", FillEntity);

		public Task<IEnumerable<ListValue>> GetByListIdAsync(Guid listId)
			=> DataAsync.SelectElementsAsync("sp_REQ_LISTS_VALUES_GetByListId", new { ListId = listId }, FillEntity);

		public Task<ListValue> GetByValueIdAsync(Guid valueId)
			=> DataAsync.SelectElementAsync("sp_REQ_LISTS_VALUES_GetByValueId", new { ValueId = valueId }, FillEntity);

		public Task<int> InsertAsync(ListValue entity, string user)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_LISTS_VALUES_Ins", GetParameters(entity, user, "Insert"));

		public Task<int> UpdateAsync(ListValue entity, string user)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_LISTS_VALUES_Upd", GetParameters(entity, user, "Update"));

		public Task<int> DeleteAsync(Guid valueId)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_LISTS_VALUES_Del", new { ValueId = valueId });

		public Task<int> DeleteByListIdAsync(Guid listId)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_LISTS_VALUES_DelByListId", new { ListId = listId });
		#endregion

		#region Private Methods
		private static ListValue FillEntity(EntityBinder binder, object[] rowValues)
		{
			var listValue = binder.Bind<ListValue>(rowValues);
			listValue.List = binder.Bind<List>(rowValues, "REQ_LISTS_%");
			return listValue;
		}
		private static Dictionary<string, object> GetParameters(ListValue entity, string user, string transaction)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");
			Ensure.ArgumentNotNull(user, "The list can't be null");
			Ensure.ArgumentNotNull(transaction, "The transaction can't be null");

			var param = new Dictionary<string, object>
			{
				["@ValueId"] = entity.ValueId,
				["@Sequence"] = entity.Sequence,
				["@Reference"] = entity.Reference,
				["@Description"] = entity.Description,
				["@ListId"] = entity.List.ListId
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
