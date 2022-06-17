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
	public interface IDalConfiguration
	{
		#region Sync Methods
		IEnumerable<Configuration> GetAll();
		IEnumerable<Configuration> GetByCustomer(int customer);
		Configuration GetByConfigurationId(Guid configurationId);
		int Insert(Configuration entity, string user);
		int Update(Configuration entity, string user);
		int Delete(Guid configurationId);
		#endregion

		#region Async Methods
		Task<IEnumerable<Configuration>> GetAllAsync();
		Task<IEnumerable<Configuration>> GetByCustomerAsync(int customer);
		Task<Configuration> GetByConfigurationIdAsync(Guid configurationId);
		Task<int> InsertAsync(Configuration entity, string user);
		Task<int> UpdateAsync(Configuration entity, string user);
		Task<int> DeleteAsync(Guid configurationId);
		#endregion
	}
}
