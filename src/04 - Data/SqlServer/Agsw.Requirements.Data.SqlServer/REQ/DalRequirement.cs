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
	public class DalRequirement : RequirementsDbDal, IDalRequirement
	{
		#region Sync Methods
		public IEnumerable<Requirement> GetAll()
			=> Data.SelectElements("sp_REQ_REQUIREMENTS_GetAll", FillEntity);

		public IEnumerable<Requirement> GetByCustomer(int customer)
			=> Data.SelectElements("sp_REQ_REQUIREMENTS_GetByCustomer", new { Customer = customer }, FillEntity);

		public IEnumerable<Requirement> GetByCustomerConfigurationId(int customer, Guid configurationId)
			=> Data.SelectElements("sp_REQ_REQUIREMENTS_GetByCustomerConfigurationId", new { Customer = customer, ConfigurationId = configurationId }, FillEntity);

		public Requirement GetByCustomerConfigurationIdIndex(int customer, Guid configurationId, int index)
			=> Data.SelectElement("sp_REQ_REQUIREMENTS_GetByCustomerConfigurationIdIndex", new { Customer = customer, ConfigurationId = configurationId, Index = index }, FillEntity);

		public int Insert(Requirement entity, string user)
			=> Data.ExecuteNonQuery("sp_REQ_REQUIREMENTS_Ins", GetParameters(entity, user, "Insert"));

		public int Update(Requirement entity, string user)
			=> Data.ExecuteNonQuery("sp_REQ_REQUIREMENTS_Upd", GetParameters(entity, user, "Update"));

		public int Delete(int customer, Guid configurationId, int index)
			=> Data.ExecuteNonQuery("sp_REQ_REQUIREMENTS_Del", new { Customer = customer, ConfigurationId = configurationId, Index = index });

		public int DeleteByCustomerConfigurationId(int customer, Guid configurationId)
			=> Data.ExecuteNonQuery("sp_REQ_REQUIREMENTS_DelByCustomerConfigurationId", new { Customer = customer, ConfigurationId = configurationId });
		#endregion

		#region Async Methods
		public Task<IEnumerable<Requirement>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_REQ_REQUIREMENTS_GetAll", FillEntity);

		public Task<IEnumerable<Requirement>> GetByCustomerAsync(int customer)
			=> DataAsync.SelectElementsAsync("sp_REQ_REQUIREMENTS_GetByCustomer", new { Customer = customer }, FillEntity);

		public Task<IEnumerable<Requirement>> GetByCustomerConfigurationIdAsync(int customer, Guid configurationId)
			=> DataAsync.SelectElementsAsync("sp_REQ_REQUIREMENTS_GetByCustomerConfigurationId", new { Customer = customer, ConfigurationId = configurationId }, FillEntity);

		public Task<Requirement> GetByCustomerConfigurationIdIndexAsync(int customer, Guid configurationId, int index)
			=> DataAsync.SelectElementAsync("sp_REQ_REQUIREMENTS_GetByCustomerConfigurationIdIndex", new { Customer = customer, ConfigurationId = configurationId, Index = index }, FillEntity);

		public Task<int> InsertAsync(Requirement entity, string user)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_REQUIREMENTS_Ins", GetParameters(entity, user, "Insert"));

		public Task<int> UpdateAsync(Requirement entity, string user)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_REQUIREMENTS_Upd", GetParameters(entity, user, "Update"));

		public Task<int> DeleteAsync(int customer, Guid configurationId, int index)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_REQUIREMENTS_Del", new { Customer = customer, ConfigurationId = configurationId, Index = index });

		public Task<int> DeleteByCustomerConfigurationIdAsync(int customer, Guid configurationId)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_REQUIREMENTS_DelByCustomerConfigurationId", new { Customer = customer, ConfigurationId = configurationId });
		#endregion

		#region Private Methods
		private static Requirement FillEntity(EntityBinder binder, object[] rowValues)
		{
			var requirement = binder.Bind<Requirement>(rowValues);
			requirement.Configuration = binder.Bind<Configuration>(rowValues, "REQ_CONFIGURATION%");
			requirement.Configuration.Item = binder.Bind<Item>(rowValues, "REQ_ITEMS_%");
			requirement.Configuration.Extension = binder.Bind<Extension>(rowValues, "REQ_EXTENSIONS_%");
			requirement.Configuration.Extension.List = binder.Bind<List>(rowValues, "REQ_LISTS_%");
			return requirement;
		}
		private static Dictionary<string, object> GetParameters(Requirement entity, string user, string transaction)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");
			Ensure.ArgumentNotNull(user, "The list can't be null");
			Ensure.ArgumentNotNull(transaction, "The transaction can't be null");

			var param = new Dictionary<string, object>
			{
				["@Customer"] = entity.Customer,
				["@ConfigurationId"] = entity.Configuration.ConfigurationId,
				["@Index"] = entity.Index,
				["@Value1"] = entity.Value1,
				["@Value2"] = entity.Value2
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
