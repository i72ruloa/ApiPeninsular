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
using Agsw.Peninsular.Data.Entities.PKG;
using Agsw.Peninsular.Data.Interfaces.PKG;
using Agsw.Peninsular.Models.Enums;

namespace Agsw.Peninsular.Data.SqlServer.INV
{
	public class DalPicking2 : BackendDbDal, IDalPicking2
	{
		#region Sync Methods
		public IEnumerable<Picking2> GetAll()
			=> Data.SelectElements("sp_PKG_PICKING2_GetAll", FillEntity);

		public IEnumerable<Picking2> GetByDate(DateTime date)
			=> Data.SelectElements("sp_PKG_PICKING2_GetByDate", new { Date = date }, FillEntity);

		public IEnumerable<Picking2> GetByDateRange(DateTime dateFrom, DateTime dateTo)
			=> Data.SelectElements("sp_PKG_PICKING2_GetByDateRange", new { DateFrom = dateFrom, DateTo = dateTo }, FillEntity);

		public IEnumerable<Picking2> GetAvailable()
			=> Data.SelectElements("sp_PKG_PICKING2_GetAvailable", FillEntity);

		public Picking2 GetByPickingId(int pickingId)
			=> Data.SelectElement("sp_PKG_PICKING2_GetByPickingId", new { PickingId = pickingId }, FillEntity);

		public int GetNextPickingId()
			=> Data.SelectScalar<int>("sp_PKG_PICKING2_GetNextPickingId");

		public int Insert(Picking2 entity)
			=> Data.ExecuteNonQuery("sp_PKG_PICKING2_Ins", GetParameters(entity));

		public int Update(Picking2 entity)
			=> Data.ExecuteNonQuery("sp_PKG_PICKING2_Upd", GetParameters(entity));

		public int UpdateStatus(int pickingId, PickingStatus status)
			=> Data.ExecuteNonQuery("sp_PKG_PICKING2_UpdStatus", new { PickingId = pickingId, Status = status });

		public int UpdateDevice(int pickingId, string device)
			=> Data.ExecuteNonQuery("sp_PKG_PICKING2_UpdDevice", new { PickingId = pickingId, Device = device });

		public int Delete(int pickingId)
			=> Data.ExecuteNonQuery("sp_PKG_PICKING2_Del", new { PickingId = pickingId });
		#endregion

		#region Async Methods
		public Task<IEnumerable<Picking2>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_PKG_PICKING2_GetAll", FillEntity);

		public Task<IEnumerable<Picking2>> GetByDateAsync(DateTime date)
			=> DataAsync.SelectElementsAsync("sp_PKG_PICKING2_GetByDate", new { Date = date }, FillEntity);

		public Task<IEnumerable<Picking2>> GetByDateRangeAsync(DateTime dateFrom, DateTime dateTo)
			=> DataAsync.SelectElementsAsync("sp_PKG_PICKING2_GetByDateRange", new { DateFrom = dateFrom, DateTo = dateTo }, FillEntity);

		public Task<IEnumerable<Picking2>> GetAvailableAsync()
			=> DataAsync.SelectElementsAsync("sp_PKG_PICKING2_GetAvailable", FillEntity);

		public Task<Picking2> GetByPickingIdAsync(int pickingId)
			=> DataAsync.SelectElementAsync("sp_PKG_PICKING2_GetByPickingId", new { PickingId = pickingId }, FillEntity);

		public Task<int> GetNextPickingIdAsync()
			=> DataAsync.SelectScalarAsync<int>("sp_PKG_PICKING2_GetNextPickingId");

		public Task<int> InsertAsync(Picking2 entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKING2_Ins", GetParameters(entity));

		public Task<int> UpdateAsync(Picking2 entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKING2_Upd", GetParameters(entity));

		public Task<int> UpdateStatusAsync(int pickingId, PickingStatus status)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKING2_UpdStatus", new { PickingId = pickingId, Status = status });

		public Task<int> UpdateDeviceAsync(int pickingId, string device)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKING2_UpdDevice", new { PickingId = pickingId, Device = device });

		public Task<int> DeleteAsync(int pickingId)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKING2_Del", new { PickingId = pickingId });
		#endregion

		#region Private Methods
		private static Picking2 FillEntity(EntityBinder binder, object[] rowValues)
		{
			var Picking2 = binder.Bind<Picking2>(rowValues);
			return Picking2;
		}
		private static Dictionary<string, object> GetParameters(Picking2 entity)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");

			var param = new Dictionary<string, object>
			{
				["@PickingId"] = entity.PickingId,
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
