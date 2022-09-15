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

namespace Agsw.Peninsular.Data.SqlServer.PKG
{
	public class DalPicking : BackendDbDal, IDalPicking
	{
		#region Sync Methods
		public IEnumerable<Picking> GetAll()
			=> Data.SelectElements("sp_PKG_PICKINGS_GetAll", FillEntity);

		public IEnumerable<Picking> GetByDate(DateTime date)
			=> Data.SelectElements("sp_PKG_PICKINGS_GetByDate", new { Date = date }, FillEntity);

		public IEnumerable<Picking> GetByDateRange(DateTime dateFrom, DateTime dateTo)
			=> Data.SelectElements("sp_PKG_PICKINGS_GetByDateRange", new { DateFrom = dateFrom, DateTo = dateTo }, FillEntity);

		public IEnumerable<Picking> GetAvailable()
			=> Data.SelectElements("sp_PKG_PICKINGS_GetAvailable", FillEntity);

		public Picking GetByPickingId(int PickingId)
			=> Data.SelectElement("sp_PKG_PICKINGS_GetByPickingId", new { PickingId = PickingId }, FillEntity);

		public int GetNextPickingId()
			=> Data.SelectScalar<int>("sp_PKG_PICKINGS_GetNextPickingId");

		public int Insert(Picking entity)
			=> Data.ExecuteNonQuery("sp_PKG_PICKINGS_Ins", GetParameters(entity));

		public int Update(Picking entity)
			=> Data.ExecuteNonQuery("sp_PKG_PICKINGS_Upd", GetParameters(entity));

		public int UpdateStatus(int PickingId, PickingStatus status)
			=> Data.ExecuteNonQuery("sp_PKG_PICKINGS_UpdStatus", new { PickingId = PickingId, Status = status });

		public int UpdateDevice(int PickingId, string device)
			=> Data.ExecuteNonQuery("sp_PKG_PICKINGS_UpdDevice", new { PickingId = PickingId, Device = device });

		public int Delete(int PickingId)
			=> Data.ExecuteNonQuery("sp_PKG_PICKINGS_Del", new { PickingId = PickingId });
		#endregion

		#region Async Methods
		public Task<IEnumerable<Picking>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_PKG_PICKINGS_GetAll", FillEntity);

		public Task<IEnumerable<Picking>> GetByDateAsync(DateTime date)
			=> DataAsync.SelectElementsAsync("sp_PKG_PICKINGS_GetByDate", new { Date = date }, FillEntity);

		public Task<IEnumerable<Picking>> GetByDateRangeAsync(DateTime dateFrom, DateTime dateTo)
			=> DataAsync.SelectElementsAsync("sp_PKG_PICKINGS_GetByDateRange", new { DateFrom = dateFrom, DateTo = dateTo }, FillEntity);

		public Task<IEnumerable<Picking>> GetAvailableAsync()
			=> DataAsync.SelectElementsAsync("sp_PKG_PICKINGS_GetAvailable", FillEntity);

		public Task<Picking> GetByPickingIdAsync(int PickingId)
			=> DataAsync.SelectElementAsync("sp_PKG_PICKINGS_GetByPickingId", new { PickingId = PickingId }, FillEntity);

		public Task<int> GetNextPickingIdAsync()
			=> DataAsync.SelectScalarAsync<int>("sp_PKG_PICKINGS_GetNextPickingId");

		public Task<int> InsertAsync(Picking entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKINGS_Ins", GetParameters(entity));

		public Task<int> UpdateAsync(Picking entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKINGS_Upd", GetParameters(entity));

		public Task<int> UpdateStatusAsync(int PickingId, PickingStatus status)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKINGS_UpdStatus", new { PickingId = PickingId, Status = status });

		public Task<int> UpdateDeviceAsync(int PickingId, string device)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKINGS_UpdDevice", new { PickingId = PickingId, Device = device });

		public Task<int> DeleteAsync(int PickingId)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKINGS_Del", new { PickingId = PickingId });
		#endregion

		#region Private Methods
		private static Picking FillEntity(EntityBinder binder, object[] rowValues)
		{
			var Picking = binder.Bind<Picking>(rowValues);
			return Picking;
		}
		private static Dictionary<string, object> GetParameters(Picking entity)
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
