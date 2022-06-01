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
	public interface IDalCustomer
	{
		#region Sync Methods
		IEnumerable<Customer> GetAll();
		#endregion

		#region Async Methods
		Task<IEnumerable<Customer>> GetAllAsync();
		#endregion
	}
}
