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
	public interface IDalPicking2Item
	{
		#region Sync Methods
		IEnumerable<Picking2Item> GetAll();
		IEnumerable<Picking2Item> GetByPickingId(int pickingId);
		Picking2Item GetByPickingIdTicket(int PickingId, string ticket);
		decimal GetWeightByPickingIdt(int PickingId);
		int Insert(Picking2Item entity);
		int Update(Picking2Item entity);
		int UpdateRead(int PickingId, string ticket, bool read);
		int Delete(int PickingId);
		int DeleteByCustomerIndex(int PickingId, string division, string cliente, int index, int suffix);
		#endregion

		#region Async Methods
		Task<IEnumerable<Picking2Item>> GetAllAsync();
		Task<IEnumerable<Picking2Item>> GetByPickingIdAsync(int pickingId);
		Task<Picking2Item> GetByPickingIdTicketAsync(int PickingId, string ticket);
		Task<decimal> GetWeightByPickingIdAsync(int PickingId);
		Task<int> InsertAsync(Picking2Item entity);
		Task<int> UpdateAsync(Picking2Item entity);
		Task<int> UpdateReadAsync(int PickingId, string ticket, bool read);
		Task<int> DeleteAsync(int PickingId);
		Task<int> DeleteByCustomerIndexAsync(int PickingId, string division, string cliente, int index, int suffix);
		#endregion
	}
}
