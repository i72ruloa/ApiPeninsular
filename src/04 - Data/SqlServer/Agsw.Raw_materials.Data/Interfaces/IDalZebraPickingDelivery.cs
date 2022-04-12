/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Agsw.RawMaterials.Data.Entities;

namespace Agsw.RawMaterials.Data.Interfaces
{
	public interface IDalZebraPickingDelivery
	{
		#region Sync Methods
		IEnumerable<ZebraPickingDelivery> GetAll();
		IEnumerable<ZebraPickingDelivery> GetByIdPicking(Guid idPicking);
		ZebraPickingDelivery GetByIdPickingTicket(Guid idPicking, string ticket);
		int Insert(ZebraPickingDelivery entity);
		int Update(ZebraPickingDelivery entity);
		int Delete(Guid idPicking, string ticket);
		#endregion

		#region Async Methods
		Task<IEnumerable<ZebraPickingDelivery>> GetAllAsync();
		Task<IEnumerable<ZebraPickingDelivery>> GetByIdPickingAsync(Guid idPicking);
		Task<ZebraPickingDelivery> GetByIdPickingTicketIdAsync(Guid idPicking, string ticket);
		Task<int> InsertAsync(ZebraPickingDelivery entity);
		Task<int> UpdateAsync(ZebraPickingDelivery entity);
		Task<int> DeleteAsync(Guid idPicking, string ticket);
		#endregion
	}
}
