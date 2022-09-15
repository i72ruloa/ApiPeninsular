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
	public interface IDalPicking
	{
		#region Sync Methods
		IEnumerable<Picking> GetAll();
		IEnumerable<Picking> GetByDate(DateTime date);
		IEnumerable<Picking> GetByDateRange(DateTime dateFrom, DateTime dateTo);
		IEnumerable<Picking> GetAvailable();
		Picking GetByPickingId(int PickingId);
		int GetNextPickingId();
		int Insert(Picking entity);
		int Update(Picking entity);
		int UpdateStatus(int PickingId, PickingStatus status);
		int UpdateDevice(int PickingId, string device);
		int Delete(int PickingId);
		#endregion

		#region Async Methods
		Task<IEnumerable<Picking>> GetAllAsync();
		Task<IEnumerable<Picking>> GetByDateAsync(DateTime date);
		Task<IEnumerable<Picking>> GetByDateRangeAsync(DateTime dateFrom, DateTime dateTo);
		Task<IEnumerable<Picking>> GetAvailableAsync();
		Task<Picking> GetByPickingIdAsync(int PickingId);
		Task<int> GetNextPickingIdAsync();
		Task<int> InsertAsync(Picking entity);
		Task<int> UpdateAsync(Picking entity);
		Task<int> UpdateStatusAsync(int PickingId, PickingStatus status);
		Task<int> UpdateDeviceAsync(int PickingId, string device);
		Task<int> DeleteAsync(int PickingId);
		#endregion
	}
}
