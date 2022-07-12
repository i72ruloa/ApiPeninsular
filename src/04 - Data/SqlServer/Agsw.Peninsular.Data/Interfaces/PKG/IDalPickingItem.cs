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
	public interface IDalPickingItem
	{
		#region Sync Methods
		IEnumerable<PickingItem> GetAll();
		IEnumerable<PickingItem> GetByPickingId(int pickingId);
		PickingItem GetByPickingIdTicket(int PickingId, string ticket);
		int Insert(PickingItem entity);
		int Update(PickingItem entity);
		int UpdateRead(int PickingId, string ticket, bool read);
		int Delete(int PickingId);
		#endregion

		#region Async Methods
		Task<IEnumerable<PickingItem>> GetAllAsync();
		Task<IEnumerable<PickingItem>> GetByPickingIdAsync(int pickingId);
		Task<PickingItem> GetByPickingIdTicketAsync(int PickingId, string ticket);
		Task<int> InsertAsync(PickingItem entity);
		Task<int> UpdateAsync(PickingItem entity);
		Task<int> UpdateReadAsync(int PickingId, string ticket, bool read);
		Task<int> DeleteAsync(int PickingId);
		#endregion
	}
}
