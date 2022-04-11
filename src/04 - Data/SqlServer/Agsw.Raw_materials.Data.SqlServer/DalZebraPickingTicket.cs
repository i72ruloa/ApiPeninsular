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
	public class DalZebraPickingTicket : RawMaterialsDbDal, IDalZebraPickingTicket
	{
		#region Sync Methods
		public IEnumerable<ZebraPickingTicket> GetAll()
			=> Data.SelectElements("sp_zebra_pickings_tickets_GetAll", FillEntity);

		public IEnumerable<ZebraPickingTicket> GetByIdPicking(Guid idPicking)
			=> Data.SelectElements("sp_zebra_pickings_tickets_GetByIdPicking", new { IdPicking = idPicking }, FillEntity);

		public ZebraPickingTicket GetByIdPickingProposedTicket(Guid idPicking, string proposedTicket)
			=> Data.SelectElement("sp_zebra_pickings_tickets_GetByIdPickingProposedTicket", new { IdPicking = idPicking, ProposedTicket = proposedTicket }, FillEntity);

		public int Insert(ZebraPickingTicket entity)
			=> Data.ExecuteNonQuery("sp_zebra_pickings_tickets_Ins", GetParameters(entity));

		public int Update(ZebraPickingTicket entity)
			=> Data.ExecuteNonQuery("sp_zebra_pickings_tickets_Upd", GetParameters(entity));

		public int Delete(Guid idPicking, string proposedTicket)
			=> Data.ExecuteNonQuery("sp_zebra_pickings_tickets_Del", new { IdPicking = idPicking, ProposedTicket = proposedTicket });
		#endregion

		#region Async Methods
		public Task<IEnumerable<ZebraPickingTicket>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_zebra_pickings_tickets_GetAll", FillEntity);

		public Task<IEnumerable<ZebraPickingTicket>> GetByIdPickingAsync(Guid idPicking)
			=> DataAsync.SelectElementsAsync("sp_zebra_pickings_tickets_GetByIdPicking", new { IdPicking = idPicking }, FillEntity);

		public Task<ZebraPickingTicket> GetByIdPickingProposedTicketIdAsync(Guid idPicking, string proposedTicket)
			=> DataAsync.SelectElementAsync("sp_zebra_pickings_tickets_GetByIdPickingProposedTicket", new { IdPicking = idPicking, ProposedTicket = proposedTicket }, FillEntity);

		public Task<int> InsertAsync(ZebraPickingTicket entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_pickings_tickets_Ins", GetParameters(entity));

		public Task<int> UpdateAsync(ZebraPickingTicket entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_pickings_tickets_Upd", GetParameters(entity));

		public Task<int> DeleteAsync(Guid idPicking, string proposedTicket)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_pickings_tickets_Del", new { IdPicking = idPicking, ProposedTicket = proposedTicket });
		#endregion

		#region Private Methods
		private static ZebraPickingTicket FillEntity(EntityBinder binder, object[] rowValues)
		{
			var ZebraPickingTicket = binder.Bind<ZebraPickingTicket>(rowValues);
			ZebraPickingTicket.Picking = binder.Bind<ZebraPicking>(rowValues, "zebra_pickings_%");
			return ZebraPickingTicket;
		}
		private static Dictionary<string, object> GetParameters(ZebraPickingTicket entity)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");

			var param = new Dictionary<string, object>
			{
				["@Id"] = entity.Picking.Id,
				["@ProposedTicket"] = entity.ProposedTicket,
				["@Cuno"] = entity.Cuno,
				["@Orno"] = entity.Orno,
				["@Dlix"] = entity.Dlix,
				["@Ponr"] = entity.Ponr,
				["@Itno"] = entity.Itno,
				["@Bref"] = entity.Bref,
				["@Trqt"] = entity.Trqt,
				["@ChargedTicket"] = entity.ChargedTicket
			};

			return param;
		}
		#endregion
	}
}
