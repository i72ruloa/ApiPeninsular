/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Agsw.Peninsular.Data.Entities.PKG;

namespace Agsw.Peninsular.Data.Interfaces.PKG
{
	public interface IDalPicking2ItemRequirement
	{
		#region Sync Methods
		IEnumerable<Picking2ItemRequirement> GetAll();
		IEnumerable<Picking2ItemRequirement> GetByPickingIdTicket(int pickingId, string ticket);
		int Insert(Picking2ItemRequirement entity);
		int Delete(int PickingId, string ticket);
		#endregion

		#region Async Methods
		Task<IEnumerable<Picking2ItemRequirement>> GetAllAsync();
		Task<IEnumerable<Picking2ItemRequirement>> GetByPickingIdTicketAsync(int pickingId, string ticket);
		Task<int> InsertAsync(Picking2ItemRequirement entity);
		Task<int> DeleteAsync(int PickingId, string ticket);
		#endregion
	}
}
