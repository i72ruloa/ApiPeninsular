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
	public interface IDalZebraPickingTicket
	{
		#region Sync Methods
		IEnumerable<ZebraPickingTicket> GetAll();
		IEnumerable<ZebraPickingTicket> GetByIdPicking(Guid idPicking);
		ZebraPickingTicket GetByIdPickingProposedTicket(Guid idPicking, string proposedTicket);
		int Insert(ZebraPickingTicket entity);
		int Update(ZebraPickingTicket entity);
		int Delete(Guid idPicking, string proposedTicket);
		#endregion

		#region Async Methods
		Task<IEnumerable<ZebraPickingTicket>> GetAllAsync();
		Task<IEnumerable<ZebraPickingTicket>> GetByIdPickingAsync(Guid idPicking);
		Task<ZebraPickingTicket> GetByIdPickingProposedTicketIdAsync(Guid idPicking, string proposedTicket);
		Task<int> InsertAsync(ZebraPickingTicket entity);
		Task<int> UpdateAsync(ZebraPickingTicket entity);
		Task<int> DeleteAsync(Guid idPicking, string proposedTicket);
		#endregion
	}
}
