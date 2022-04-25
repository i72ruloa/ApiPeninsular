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
		ZebraPickingDelivery GetById(Guid idPicking, int cono, string divi, int cuno, string orno, int dlix, int ponr, string itno, string whlo, string whsl, string bono);
		ZebraPickingDelivery GetByDelivery(int cono, string divi, int cuno, string orno, int dlix);
		int Insert(ZebraPickingDelivery entity);
		int Update(ZebraPickingDelivery entity);
		int Delete(Guid idPicking, int cono, string divi, int cuno, string orno, int dlix, int ponr, string itno, string whlo, string whsl, string bono);
		int DeleteByPickingDelivery(Guid idPicking, int cono, string divi, int cuno, string orno, int dlix);
		#endregion

		#region Async Methods
		Task<IEnumerable<ZebraPickingDelivery>> GetAllAsync();
		Task<IEnumerable<ZebraPickingDelivery>> GetByIdPickingAsync(Guid idPicking);
		Task<ZebraPickingDelivery> GetByIdAsync(Guid idPicking, int cono, string divi, int cuno, string orno, int dlix, int ponr, string itno, string whlo, string whsl, string bono);
		Task<ZebraPickingDelivery> GetByDeliveryAsync(int cono, string divi, int cuno, string orno, int dlix);
		Task<int> InsertAsync(ZebraPickingDelivery entity);
		Task<int> UpdateAsync(ZebraPickingDelivery entity);
		Task<int> DeleteAsync(Guid idPicking, int cono, string divi, int cuno, string orno, int dlix, int ponr, string itno, string whlo, string whsl, string bono);
		Task<int> DeleteByPickingDeliveryAsync(Guid idPicking, int cono, string divi, int cuno, string orno, int dlix);
		#endregion
	}
}
