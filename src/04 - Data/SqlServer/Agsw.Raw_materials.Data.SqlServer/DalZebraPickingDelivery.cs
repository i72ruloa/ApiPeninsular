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
using Agsw.RawMaterials.Data.Entities;
using Agsw.RawMaterials.Data.Interfaces;

namespace Agsw.RawMaterials.Data.SqlServer
{
	public class DalZebraPickingDelivery : RawMaterialsDbDal, IDalZebraPickingDelivery
	{
		#region Sync Methods
		public IEnumerable<ZebraPickingDelivery> GetAll()
			=> Data.SelectElements("sp_zebra_pickings_tickets_GetAll", FillEntity);

		public IEnumerable<ZebraPickingDelivery> GetByIdPicking(Guid idPicking)
			=> Data.SelectElements("sp_zebra_pickings_tickets_GetByIdPicking", new { IdPicking = idPicking }, FillEntity);

		public ZebraPickingDelivery GetByIdPickingTicket(Guid idPicking, string ticket)
			=> Data.SelectElement("sp_zebra_pickings_tickets_GetByIdPickingTicket", new { IdPicking = idPicking, Bono = ticket }, FillEntity);

		public int Insert(ZebraPickingDelivery entity)
			=> Data.ExecuteNonQuery("sp_zebra_pickings_tickets_Ins", GetParameters(entity));

		public int Update(ZebraPickingDelivery entity)
			=> Data.ExecuteNonQuery("sp_zebra_pickings_tickets_Upd", GetParameters(entity));

		public int Delete(Guid idPicking, string ticket)
			=> Data.ExecuteNonQuery("sp_zebra_pickings_tickets_Del", new { IdPicking = idPicking, Bono = ticket });
		#endregion

		#region Async Methods
		public Task<IEnumerable<ZebraPickingDelivery>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_zebra_pickings_tickets_GetAll", FillEntity);

		public Task<IEnumerable<ZebraPickingDelivery>> GetByIdPickingAsync(Guid idPicking)
			=> DataAsync.SelectElementsAsync("sp_zebra_pickings_tickets_GetByIdPicking", new { IdPicking = idPicking }, FillEntity);

		public Task<ZebraPickingDelivery> GetByIdPickingTicketIdAsync(Guid idPicking, string ticket)
			=> DataAsync.SelectElementAsync("sp_zebra_pickings_tickets_GetByIdPickingTicket", new { IdPicking = idPicking, Bono = ticket }, FillEntity);

		public Task<int> InsertAsync(ZebraPickingDelivery entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_pickings_tickets_Ins", GetParameters(entity));

		public Task<int> UpdateAsync(ZebraPickingDelivery entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_pickings_tickets_Upd", GetParameters(entity));

		public Task<int> DeleteAsync(Guid idPicking, string ticket)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_pickings_tickets_Del", new { IdPicking = idPicking, Bono = ticket });
		#endregion

		#region Private Methods
		private static ZebraPickingDelivery FillEntity(EntityBinder binder, object[] rowValues)
		{
			var ZebraPickingTicket = binder.Bind<ZebraPickingDelivery>(rowValues);
			ZebraPickingTicket.Picking = binder.Bind<ZebraPicking>(rowValues, "zebra_pickings_%");
			return ZebraPickingTicket;
		}
		private static Dictionary<string, object> GetParameters(ZebraPickingDelivery entity)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");

			var param = new Dictionary<string, object>
			{
				["@Id"] = entity.Picking.Id,
				["@Divi"] = entity.Divi,
				["@Cuno"] = entity.Cuno,
				["@Orno"] = entity.Orno,
				["@Dlix"] = entity.Dlix,
				["@Ponr"] = entity.Ponr,
				["@Itno"] = entity.Itno,
				["@Bono"] = entity.Bono,
				["@Bref"] = entity.Bref,
				["@Trqt"] = entity.Trqt,
				["@ChargedTicket"] = entity.ChargedTicket
			};

			return param;
		}
		#endregion
	}
}
