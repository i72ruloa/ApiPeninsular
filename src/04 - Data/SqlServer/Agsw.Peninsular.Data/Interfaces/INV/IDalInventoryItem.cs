/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Agsw.Peninsular.Data.Entities.INV;

namespace Agsw.Peninsular.Data.Interfaces.INV
{
	public interface IDalInventoryItem
	{
		#region Sync Methods
		IEnumerable<InventoryItem> GetAll();
		IEnumerable<InventoryItem> GetByInventoryId(int inventoryId);
		InventoryItem GetByInventoryIdTicket(int InventoryId, string ticket);
		int Insert(InventoryItem entity);
		int Update(InventoryItem entity);
		int UpdateRead(int InventoryId, string ticket, bool read);
		int Delete(int InventoryId);
		#endregion

		#region Async Methods
		Task<IEnumerable<InventoryItem>> GetAllAsync();
		Task<IEnumerable<InventoryItem>> GetByInventoryIdAsync(int inventoryId);
		Task<InventoryItem> GetByInventoryIdTicketAsync(int InventoryId, string ticket);
		Task<int> InsertAsync(InventoryItem entity);
		Task<int> UpdateAsync(InventoryItem entity);
		Task<int> UpdateReadAsync(int InventoryId, string ticket, bool read);
		Task<int> DeleteAsync(int InventoryId);
		#endregion
	}
}
