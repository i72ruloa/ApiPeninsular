/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Agsw.Requirements.Data.Entities.REQ;

namespace Agsw.Requirements.Data.Interfaces.REQ
{
	public interface IDalRequirement
	{
		#region Sync Methods
		IEnumerable<Requirement> GetAll();
		IEnumerable<Requirement> GetByCustomer(int customer);
		IEnumerable<Requirement> GetByCustomerConfigurationId(int customer, Guid configurationId);
		Requirement GetByCustomerConfigurationIdIndex(int customer, Guid configurationId, int index);
		int Insert(Requirement entity, string user);
		int Update(Requirement entity, string user);
		int Delete(int customer, Guid configurationId, int index);
		int DeleteByCustomerConfigurationId(int customer, Guid configurationId);
		#endregion

		#region Async Methods
		Task<IEnumerable<Requirement>> GetAllAsync();
		Task<IEnumerable<Requirement>> GetByCustomerAsync(int customer);
		Task<IEnumerable<Requirement>> GetByCustomerConfigurationIdAsync(int customer, Guid configurationId);
		Task<Requirement> GetByCustomerConfigurationIdIndexAsync(int customer, Guid configurationId, int index);
		Task<int> InsertAsync(Requirement entity, string user);
		Task<int> UpdateAsync(Requirement entity, string user);
		Task<int> DeleteAsync(int customer, Guid configurationId, int index);
		Task<int> DeleteByCustomerConfigurationIdAsync(int customer, Guid configurationId);
		#endregion
	}
}
