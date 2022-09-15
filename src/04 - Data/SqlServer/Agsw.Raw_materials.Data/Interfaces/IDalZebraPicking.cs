/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Agsw.Peninsular.Models.Enums;
using Agsw.RawMaterials.Data.Entities;

namespace Agsw.RawMaterials.Data.Interfaces
{
	public interface IDalZebraPicking
	{
		#region Sync Methods
		IEnumerable<ZebraPicking> GetAll();
		IEnumerable<ZebraPicking> GetAvailable();
		IEnumerable<ZebraPicking> GetByDate(DateTime date);
		IEnumerable<ZebraPicking> GetByDateRange(DateTime dateFrom, DateTime dateTo);
		ZebraPicking GetById(Guid id);
		int Insert(ZebraPicking entity);
		int Update(ZebraPicking entity);
		int UpdateStatus(Guid id, ZebraPickingStatus status);
		int UpdateDevice(Guid id, string device);
		int Delete(Guid id);
		#endregion

		#region Async Methods
		Task<IEnumerable<ZebraPicking>> GetAllAsync();
		Task<IEnumerable<ZebraPicking>> GetAvailableAsync();
		Task<IEnumerable<ZebraPicking>> GetByDateAsync(DateTime date);
		Task<IEnumerable<ZebraPicking>> GetByDateRangeAsync(DateTime dateFrom, DateTime dateTo);
		Task<ZebraPicking> GetByIdAsync(Guid id);
		Task<int> InsertAsync(ZebraPicking entity);
		Task<int> UpdateAsync(ZebraPicking entity);
		Task<int> UpdateStatusAsync(Guid id, ZebraPickingStatus status);
		Task<int> UpdateDeviceAsync(Guid id, string device);
		Task<int> DeleteAsync(Guid id);
		#endregion
	}
}
