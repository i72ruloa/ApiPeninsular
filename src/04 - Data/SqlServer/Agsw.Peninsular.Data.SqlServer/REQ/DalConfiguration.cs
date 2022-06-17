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
using Agsw.Peninsular.Data.Entities.REQ;
using Agsw.Peninsular.Data.Interfaces.REQ;

namespace Agsw.Peninsular.Data.SqlServer.REQ
{
	public class DalConfiguration : BackendDbDal, IDalConfiguration
	{
		#region Sync Methods
		public IEnumerable<Configuration> GetAll()
			=> Data.SelectElements("sp_REQ_CONFIGURATIONS_GetAll", FillEntity);

		public IEnumerable<Configuration> GetByCustomer(int customer)
			=> Data.SelectElements("sp_REQ_CONFIGURATIONS_GetByCustomer", new { Customer = customer }, FillEntity);

		public Configuration GetByConfigurationId(Guid configurationId)
			=> Data.SelectElement("sp_REQ_CONFIGURATIONS_GetByConfigurationId", new { ConfigurationId = configurationId }, FillEntity);

		public int Insert(Configuration entity, string user)
			=> Data.ExecuteNonQuery("sp_REQ_CONFIGURATIONS_Ins", GetParameters(entity, user, "Insert"));

		public int Update(Configuration entity, string user)
			=> Data.ExecuteNonQuery("sp_REQ_CONFIGURATIONS_Upd", GetParameters(entity, user, "Update"));

		public int Delete(Guid configurationId)
			=> Data.ExecuteNonQuery("sp_REQ_CONFIGURATIONS_Del", new { ConfigurationId = configurationId });
		#endregion

		#region Async Methods
		public Task<IEnumerable<Configuration>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_REQ_CONFIGURATIONS_GetAll", FillEntity);

		public Task<IEnumerable<Configuration>> GetByCustomerAsync(int customer)
			=> DataAsync.SelectElementsAsync("sp_REQ_CONFIGURATIONS_GetByCustomer", new { Customer = customer }, FillEntity);

		public Task<Configuration> GetByConfigurationIdAsync(Guid configurationId)
			=> DataAsync.SelectElementAsync("sp_REQ_CONFIGURATIONS_GetByConfigurationId", new { ConfigurationId = configurationId }, FillEntity);

		public Task<int> InsertAsync(Configuration entity, string user)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_CONFIGURATIONS_Ins", GetParameters(entity, user, "Insert"));

		public Task<int> UpdateAsync(Configuration entity, string user)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_CONFIGURATIONS_Upd", GetParameters(entity, user, "Update"));

		public Task<int> DeleteAsync(Guid configurationId)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_CONFIGURATIONS_Del", new { ConfigurationId = configurationId });
		#endregion

		#region Private Methods
		private static Configuration FillEntity(EntityBinder binder, object[] rowValues)
		{
			var configuration = binder.Bind<Configuration>(rowValues);
			configuration.Item = binder.Bind<Item>(rowValues, "REQ_ITEMS_%");
			configuration.Extension = binder.Bind<Extension>(rowValues, "REQ_EXTENSIONS_%");
			configuration.Extension.List = binder.Bind<List>(rowValues, "REQ_LISTS_%");
			return configuration;
		}
		private static Dictionary<string, object> GetParameters(Configuration entity, string user, string transaction)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");
			Ensure.ArgumentNotNull(user, "The list can't be null");
			Ensure.ArgumentNotNull(transaction, "The transaction can't be null");

			var param = new Dictionary<string, object>
			{
				["@ConfigurationId"] = entity.ConfigurationId,
				["@Customer"] = entity.Customer,
				["@Item"] = entity.Item.Articulo,
				["@Transport"] = entity.Transport,
				["@Order"] = entity.Order,
				["@ExtensionId"] = entity.Extension.ExtensionId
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
