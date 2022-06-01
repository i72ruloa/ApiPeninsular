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
	public class DalCustomer : RequirementsDbDal, IDalCustomer
	{
		#region Sync Methods
		public IEnumerable<Customer> GetAll()
			=> Data.SelectElements("sp_REQ_CUSTOMERS_GetAll", FillEntity);
		#endregion

		#region Async Methods
		public Task<IEnumerable<Customer>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_REQ_CUSTOMERS_GetAll", FillEntity);
		#endregion

		#region Private Methods
		private static Customer FillEntity(EntityBinder binder, object[] rowValues)
		{
			var customer = binder.Bind<Customer>(rowValues);
			return customer;
		}
		#endregion
	}
}
