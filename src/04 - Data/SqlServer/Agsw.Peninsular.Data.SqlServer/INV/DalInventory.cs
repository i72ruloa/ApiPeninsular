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
using Agsw.Peninsular.Data.Entities.INV;
using Agsw.Peninsular.Data.Interfaces.INV;
using Agsw.Peninsular.Models.Enums;

namespace Agsw.Peninsular.Data.SqlServer.INV
{
	public class DalInventory : BackendDbDal, IDalInventory
	{
		#region Sync Methods
		public IEnumerable<Inventory> GetAll()
			=> Data.SelectElements("sp_INV_INVENTORIES_GetAll", FillEntity);

		public IEnumerable<Inventory> GetByDate(DateTime date)
			=> Data.SelectElements("sp_INV_INVENTORIES_GetByDate", new { Date = date }, FillEntity);

		public IEnumerable<Inventory> GetByDateRange(DateTime dateFrom, DateTime dateTo)
			=> Data.SelectElements("sp_INV_INVENTORIES_GetByDateRange", new { DateFrom = dateFrom, DateTo = dateTo }, FillEntity);

		public IEnumerable<Inventory> GetAvailable()
			=> Data.SelectElements("sp_INV_INVENTORIES_GetAvailable", FillEntity);

		public Inventory GetByInventoryId(int InventoryId)
			=> Data.SelectElement("sp_INV_INVENTORIES_GetByInventoryId", new { InventoryId = InventoryId }, FillEntity);

		public int GetNextInventoryId()
			=> Data.SelectScalar<int>("sp_INV_INVENTORIES_GetNextInventoryId");

		public int Insert(Inventory entity)
			=> Data.ExecuteNonQuery("sp_INV_INVENTORIES_Ins", GetParameters(entity));

		public int Update(Inventory entity)
			=> Data.ExecuteNonQuery("sp_INV_INVENTORIES_Upd", GetParameters(entity));

		public int UpdateStatus(int InventoryId, InventoryStatus status)
			=> Data.ExecuteNonQuery("sp_INV_INVENTORIES_UpdStatus", new { InventoryId = InventoryId, Status = status });

		public int UpdateDevice(int InventoryId, string device)
			=> Data.ExecuteNonQuery("sp_INV_INVENTORIES_UpdDevice", new { InventoryId = InventoryId, Device = device });

		public int Delete(int InventoryId)
			=> Data.ExecuteNonQuery("sp_INV_INVENTORIES_Del", new { InventoryId = InventoryId });
		#endregion

		#region Async Methods
		public Task<IEnumerable<Inventory>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_INV_INVENTORIES_GetAll", FillEntity);

		public Task<IEnumerable<Inventory>> GetByDateAsync(DateTime date)
			=> DataAsync.SelectElementsAsync("sp_INV_INVENTORIES_GetByDate", new { Date = date }, FillEntity);

		public Task<IEnumerable<Inventory>> GetByDateRangeAsync(DateTime dateFrom, DateTime dateTo)
			=> DataAsync.SelectElementsAsync("sp_INV_INVENTORIES_GetByDateRange", new { DateFrom = dateFrom, DateTo = dateTo }, FillEntity);

		public Task<IEnumerable<Inventory>> GetAvailableAsync()
			=> DataAsync.SelectElementsAsync("sp_INV_INVENTORIES_GetAvailable", FillEntity);

		public Task<Inventory> GetByInventoryIdAsync(int InventoryId)
			=> DataAsync.SelectElementAsync("sp_INV_INVENTORIES_GetByInventoryId", new { InventoryId = InventoryId }, FillEntity);

		public Task<int> GetNextInventoryIdAsync()
			=> DataAsync.SelectScalarAsync<int>("sp_INV_INVENTORIES_GetNextInventoryId");

		public Task<int> InsertAsync(Inventory entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_INV_INVENTORIES_Ins", GetParameters(entity));

		public Task<int> UpdateAsync(Inventory entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_INV_INVENTORIES_Upd", GetParameters(entity));

		public Task<int> UpdateStatusAsync(int InventoryId, InventoryStatus status)
			=> DataAsync.ExecuteNonQueryAsync("sp_INV_INVENTORIES_UpdStatus", new { InventoryId = InventoryId, Status = status });

		public Task<int> UpdateDeviceAsync(int InventoryId, string device)
			=> DataAsync.ExecuteNonQueryAsync("sp_INV_INVENTORIES_UpdDevice", new { InventoryId = InventoryId, Device = device });

		public Task<int> DeleteAsync(int InventoryId)
			=> DataAsync.ExecuteNonQueryAsync("sp_INV_INVENTORIES_Del", new { InventoryId = InventoryId });
		#endregion

		#region Private Methods
		private static Inventory FillEntity(EntityBinder binder, object[] rowValues)
		{
			var Inventory = binder.Bind<Inventory>(rowValues);
			return Inventory;
		}
		private static Dictionary<string, object> GetParameters(Inventory entity)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");

			var param = new Dictionary<string, object>
			{
				["@InventoryId"] = entity.InventoryId,
				["@Warehouse"] = entity.Warehouse,
				["@User"] = entity.User,
				["@CreatedDate"] = entity.CreatedDate,
				["@ClosedDate"] = entity.ClosedDate != DateTime.MinValue ? entity.ClosedDate : (DateTime?)null,
				["@Device"] = entity.Device,
				["@Status"] = entity.Status
			};

			return param;
		}
		#endregion
	}
}
