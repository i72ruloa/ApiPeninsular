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
using Agsw.Peninsular.Models.Enums;
using Agsw.RawMaterials.Data.Entities;
using Agsw.RawMaterials.Data.Interfaces;

namespace Agsw.RawMaterials.Data.SqlServer
{
	public class DalZebraPicking : RawMaterialsDbDal, IDalZebraPicking
	{
		#region Sync Methods
		public IEnumerable<ZebraPicking> GetAll()
			=> Data.SelectElements("sp_zebra_pickings_GetAll", FillEntity);

		public IEnumerable<ZebraPicking> GetAvailable()
			=> Data.SelectElements("sp_zebra_pickings_GetAvailable", FillEntity);

		public IEnumerable<ZebraPicking> GetByDate(DateTime date)
			=> Data.SelectElements("sp_zebra_pickings_GetByDate", new { Date = date }, FillEntity);

		public IEnumerable<ZebraPicking> GetByDateRange(DateTime dateFrom, DateTime dateTo)
			=> Data.SelectElements("sp_zebra_pickings_GetByDateRange", new { DateFrom = dateFrom, DateTo = dateTo }, FillEntity);

		public ZebraPicking GetById(Guid id)
			=> Data.SelectElement("sp_zebra_pickings_GetById", new { Id = id }, FillEntity);

		public int Insert(ZebraPicking entity)
			=> Data.ExecuteNonQuery("sp_zebra_pickings_Ins", GetParameters(entity));

		public int Update(ZebraPicking entity)
			=> Data.ExecuteNonQuery("sp_zebra_pickings_Upd", GetParameters(entity));

		public int UpdateStatus(Guid id, ZebraPickingStatus status)
			=> Data.ExecuteNonQuery("sp_zebra_pickings_UpdStatus", new { Id = id, Status = status });

		public int UpdateDevice(Guid id, string device)
			=> Data.ExecuteNonQuery("sp_zebra_pickings_UpdDevice", new { Id = id, Device = device });

		public int Delete(Guid id)
			=> Data.ExecuteNonQuery("sp_zebra_pickings_Del", new { Id = id });
		#endregion

		#region Async Methods
		public Task<IEnumerable<ZebraPicking>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_zebra_pickings_GetAll", FillEntity);

		public Task<IEnumerable<ZebraPicking>> GetAvailableAsync()
			=> DataAsync.SelectElementsAsync("sp_zebra_pickings_GetAvailable", FillEntity);

		public Task<IEnumerable<ZebraPicking>> GetByDateAsync(DateTime date)
			=> DataAsync.SelectElementsAsync("sp_zebra_pickings_GetByDate", new { Date = date }, FillEntity);

		public Task<IEnumerable<ZebraPicking>> GetByDateRangeAsync(DateTime dateFrom, DateTime dateTo)
			=> DataAsync.SelectElementsAsync("sp_zebra_pickings_GetByDateRange", new { DateFrom = dateFrom, DateTo = dateTo }, FillEntity);

		public Task<ZebraPicking> GetByIdAsync(Guid id)
			=> DataAsync.SelectElementAsync("sp_zebra_pickings_GetById", new { Id = id }, FillEntity);

		public Task<int> InsertAsync(ZebraPicking entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_pickings_Ins", GetParameters(entity));

		public Task<int> UpdateAsync(ZebraPicking entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_pickings_Upd", GetParameters(entity));

		public Task<int> UpdateStatusAsync(Guid id, ZebraPickingStatus status)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_pickings_UpdStatus", new { Id = id, Status = status });

		public Task<int> UpdateDeviceAsync(Guid id, string device)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_pickings_UpdDevice", new { Id = id, Device = device });

		public Task<int> DeleteAsync(Guid id)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_pickings_Del", new { Id = id });
		#endregion

		#region Private Methods
		private static ZebraPicking FillEntity(EntityBinder binder, object[] rowValues)
		{
			var zebraPicking = binder.Bind<ZebraPicking>(rowValues);
			return zebraPicking;
		}
		private static Dictionary<string, object> GetParameters(ZebraPicking entity)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");

			var param = new Dictionary<string, object>
			{
				["@Id"] = entity.Id,
				["@Id_Entry"] = entity.Id_Entry,
				["@Timestamp"] = entity.Timestamp,
				["@User"] = entity.User,
				["@Device"] = entity.Device,
				["@Status"] = entity.Status
			};

			return param;
		}
		#endregion
	}
}
