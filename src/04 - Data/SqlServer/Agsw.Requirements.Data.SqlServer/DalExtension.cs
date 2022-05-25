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
using Agsw.Requirements.Data.Entities;
using Agsw.Requirements.Data.Interfaces;

namespace Agsw.Requirements.Data.SqlServer
{
	public class DalExtension : RequirementsDbDal, IDalExtension
	{
		#region Sync Methods
		public IEnumerable<Extension> GetAll()
			=> Data.SelectElements("sp_EXTENSIONS_GetAll", FillEntity);

		public Extension GetByExtensionId(Guid extensionId)
			=> Data.SelectElement("sp_EXTENSIONS_GetByExtensionId", new { ExtensionId = extensionId }, FillEntity);

		public int Insert(Extension entity, string user)
			=> Data.ExecuteNonQuery("sp_EXTENSIONS_Ins", GetParameters(entity, user, "Insert"));

		public int Update(Extension entity, string user)
			=> Data.ExecuteNonQuery("sp_EXTENSIONS_Upd", GetParameters(entity, user, "Update"));

		public int Delete(Guid extensionId)
			=> Data.ExecuteNonQuery("sp_EXTENSIONS_Del", new { ExtensionId = extensionId });
		#endregion

		#region Async Methods
		public Task<IEnumerable<Extension>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_EXTENSIONS_GetAll", FillEntity);

		public Task<Extension> GetByExtensionIdAsync(Guid extensionId)
			=> DataAsync.SelectElementAsync("sp_EXTENSIONS_GetByExtensionId", new { ExtensionId = extensionId }, FillEntity);

		public Task<int> InsertAsync(Extension entity, string user)
			=> DataAsync.ExecuteNonQueryAsync("sp_EXTENSIONS_Ins", GetParameters(entity, user, "Insert"));

		public Task<int> UpdateAsync(Extension entity, string user)
			=> DataAsync.ExecuteNonQueryAsync("sp_EXTENSIONS_Upd", GetParameters(entity, user, "Update"));

		public Task<int> DeleteAsync(Guid extensionId)
			=> DataAsync.ExecuteNonQueryAsync("sp_EXTENSIONS_Del", new { ExtensionId = extensionId });
		#endregion

		#region Private Methods
		private static Extension FillEntity(EntityBinder binder, object[] rowValues)
		{
			var extension = binder.Bind<Extension>(rowValues);
			extension.List = binder.Bind<List>(rowValues, "LISTS_%");
			return extension;
		}
		private static Dictionary<string, object> GetParameters(Extension entity, string user, string transaction)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");
			Ensure.ArgumentNotNull(user, "The list can't be null");
			Ensure.ArgumentNotNull(transaction, "The transaction can't be null");

			var param = new Dictionary<string, object>
			{
				["@ExtensionId"] = entity.ExtensionId,
				["@Sequence"] = entity.Sequence,
				["@Name"] = entity.Name,
				["@Type"] = entity.Type,
				["@ListId"] = entity.List.ListId,
				["@StringLenght"] = entity.StringLenght,
				["@IntegerFromMin"] = entity.IntegerFromMin,
				["@IntegerFromMax"] = entity.IntegerFromMax,
				["@IntegerToMin"] = entity.IntegerToMin,
				["@IntegerToMax"] = entity.IntegerToMax,
				["@DecimalMin"] = entity.DecimalMin,
				["@DecimalMax"] = entity.DecimalMax,
				["@DecimalPlaces"] = entity.DecimalPlaces,
				["@DateFromMin"] = entity.DateFromMin,
				["@DateFromMax"] = entity.DateFromMax,
				["@DateToMin"] = entity.DateToMin,
				["@DateToMax"] = entity.DateToMax,
				["@DateFormat"] = entity.DateFormat,
				["@DefaultValue1"] = entity.DefaultValue1,
				["@DefaultValue2"] = entity.DefaultValue2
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
