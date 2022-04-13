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
		IEnumerable<ZebraPicking> GetByDate(DateTime date);
		ZebraPicking GetById(Guid id);
		int Insert(ZebraPicking entity);
		int Update(ZebraPicking entity);
		int UpdateStatus(Guid id, ZebraPickingStatus status);
		int Delete(Guid id);
		#endregion

		#region Async Methods
		Task<IEnumerable<ZebraPicking>> GetAllAsync();
		Task<IEnumerable<ZebraPicking>> GetByDateAsync(DateTime date);
		Task<ZebraPicking> GetByIdAsync(Guid id);
		Task<int> InsertAsync(ZebraPicking entity);
		Task<int> UpdateAsync(ZebraPicking entity);
		Task<int> UpdateStatusAsync(Guid id, ZebraPickingStatus status);
		Task<int> DeleteAsync(Guid id);
		#endregion
	}
}
