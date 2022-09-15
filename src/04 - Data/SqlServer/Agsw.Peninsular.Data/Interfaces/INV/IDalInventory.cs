/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Agsw.Peninsular.Data.Entities.INV;
using Agsw.Peninsular.Models.Enums;

namespace Agsw.Peninsular.Data.Interfaces.INV
{
	public interface IDalInventory
	{
		#region Sync Methods
		IEnumerable<Inventory> GetAll();
		IEnumerable<Inventory> GetByDate(DateTime date);
		IEnumerable<Inventory> GetByDateRange(DateTime dateFrom, DateTime dateTo);
		IEnumerable<Inventory> GetAvailable();
		Inventory GetByInventoryId(int InventoryId);
		int GetNextInventoryId();
		int Insert(Inventory entity);
		int Update(Inventory entity);
		int UpdateStatus(int InventoryId, InventoryStatus status);
		int UpdateDevice(int InventoryId, string device);
		int Delete(int InventoryId);
		#endregion

		#region Async Methods
		Task<IEnumerable<Inventory>> GetAllAsync();
		Task<IEnumerable<Inventory>> GetByDateAsync(DateTime date);
		Task<IEnumerable<Inventory>> GetByDateRangeAsync(DateTime dateFrom, DateTime dateTo);
		Task<IEnumerable<Inventory>> GetAvailableAsync();
		Task<Inventory> GetByInventoryIdAsync(int InventoryId);
		Task<int> GetNextInventoryIdAsync();
		Task<int> InsertAsync(Inventory entity);
		Task<int> UpdateAsync(Inventory entity);
		Task<int> UpdateStatusAsync(int InventoryId, InventoryStatus status);
		Task<int> UpdateDeviceAsync(int InventoryId, string device);
		Task<int> DeleteAsync(int InventoryId);
		#endregion
	}
}
