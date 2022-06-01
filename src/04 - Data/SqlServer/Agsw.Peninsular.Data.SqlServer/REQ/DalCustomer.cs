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
	public class DalCustomer : BackendDbDal, IDalCustomer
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
