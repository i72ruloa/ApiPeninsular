/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Agsw.Peninsular.Data.Entities.PKG;
using Agsw.Peninsular.Models.Enums;

namespace Agsw.Peninsular.Data.Interfaces.PKG
{
	public interface IDalPicking2
	{
		#region Sync Methods
		IEnumerable<Picking2> GetAll();
		IEnumerable<Picking2> GetByDate(DateTime date);
		IEnumerable<Picking2> GetByDateRange(DateTime dateFrom, DateTime dateTo);
		IEnumerable<Picking2> GetAvailable();
		Picking2 GetByPickingId(int pickingId);
		int GetNextPickingId();
		int Insert(Picking2 entity);
		int Update(Picking2 entity);
		int UpdateStatus(int pickingId, PickingStatus status);
		int UpdateDevice(int pickingId, string device);
		int Delete(int pickingId);
		#endregion

		#region Async Methods
		Task<IEnumerable<Picking2>> GetAllAsync();
		Task<IEnumerable<Picking2>> GetByDateAsync(DateTime date);
		Task<IEnumerable<Picking2>> GetByDateRangeAsync(DateTime dateFrom, DateTime dateTo);
		Task<IEnumerable<Picking2>> GetAvailableAsync();
		Task<Picking2> GetByPickingIdAsync(int pickingId);
		Task<int> GetNextPickingIdAsync();
		Task<int> InsertAsync(Picking2 entity);
		Task<int> UpdateAsync(Picking2 entity);
		Task<int> UpdateStatusAsync(int pickingId, PickingStatus status);
		Task<int> UpdateDeviceAsync(int pickingId, string device);
		Task<int> DeleteAsync(int pickingId);
		#endregion
	}
}
