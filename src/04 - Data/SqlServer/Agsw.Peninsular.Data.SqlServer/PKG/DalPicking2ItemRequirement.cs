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

namespace Agsw.Peninsular.Data.SqlServer.PKG
{
	public class DalPicking2ItemRequirement : BackendDbDal, IDalPicking2ItemRequirement
	{
		#region Sync Methods
		public IEnumerable<Picking2ItemRequirement> GetAll()
			=> Data.SelectElements("sp_PKG_PICKING2_ITEMS_REQUIREMENTS_GetAll", FillEntity);

		public IEnumerable<Picking2ItemRequirement> GetByPickingIdTicket(int pickingId, string ticket)
			=> Data.SelectElements("sp_PKG_PICKING2_ITEMS_REQUIREMENTS_GetByPickingIdTicket", new { PickingId = pickingId, Ticket = ticket }, FillEntity);

		public int Insert(Picking2ItemRequirement entity)
			=> Data.ExecuteNonQuery("sp_PKG_PICKING2_ITEMS_REQUIREMENTS_Ins", GetParameters(entity));

		public int Delete(int PickingId, string ticket)
			=> Data.ExecuteNonQuery("sp_PKG_PICKING2_ITEMS_REQUIREMENTS_Del", new { PickingId = PickingId, Ticket = ticket });
		#endregion

		#region Async Methods
		public Task<IEnumerable<Picking2ItemRequirement>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_PKG_PICKING2_ITEMS_REQUIREMENTS_GetAll", FillEntity);

		public Task<IEnumerable<Picking2ItemRequirement>> GetByPickingIdTicketAsync(int pickingId, string ticket)
			=> DataAsync.SelectElementsAsync("sp_PKG_PICKING2_ITEMS_REQUIREMENTS_GetByPickingIdTicket", new { PickingId = pickingId, Ticket = ticket }, FillEntity);

		public Task<int> InsertAsync(Picking2ItemRequirement entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKING2_ITEMS_REQUIREMENTS_Ins", GetParameters(entity));

		public Task<int> DeleteAsync(int PickingId, string ticket)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKING2_ITEMS_REQUIREMENTS_Del", new { PickingId = PickingId, Ticket = ticket });
		#endregion

		#region Private Methods
		private static Picking2ItemRequirement FillEntity(EntityBinder binder, object[] rowValues)
		{
			var pickingItemRequirement = binder.Bind<Picking2ItemRequirement>(rowValues);
			pickingItemRequirement.Picking = binder.Bind<Picking>(rowValues, "PKG_PICKINGS_%");
			return pickingItemRequirement;
		}
		private static Dictionary<string, object> GetParameters(Picking2ItemRequirement entity)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");

			var param = new Dictionary<string, object>
			{
				["@PickingId"] = entity.Picking.PickingId,
				["@Ticket"] = entity.Ticket,
				["@Requirement"] = entity.Requirement,
				["@Value"] = entity.Value
			};

			return param;
		}
		#endregion
	}
}
