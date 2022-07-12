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
	public class DalPickingItem : BackendDbDal, IDalPickingItem
	{
		#region Sync Methods
		public IEnumerable<PickingItem> GetAll()
			=> Data.SelectElements("sp_PKG_PICKINGS_ITEMS_GetAll", FillEntity);

		public IEnumerable<PickingItem> GetByPickingId(int pickingId)
			=> Data.SelectElements("sp_PKG_PICKINGS_ITEMS_GetByPickingId", new { PickingId = pickingId }, FillEntity);

		public PickingItem GetByPickingIdTicket(int PickingId, string ticket)
			=> Data.SelectElement("sp_PKG_PICKINGS_ITEMS_GetByPickingIdTicket", new { PickingId = PickingId, Ticket = ticket }, FillEntity);

		public int Insert(PickingItem entity)
			=> Data.ExecuteNonQuery("sp_PKG_PICKINGS_ITEMS_Ins", GetParameters(entity));

		public int Update(PickingItem entity)
			=> Data.ExecuteNonQuery("sp_PKG_PICKINGS_ITEMS_Upd", GetParameters(entity));

		public int UpdateRead(int PickingId, string ticket, bool read)
			=> Data.ExecuteNonQuery("sp_PKG_PICKINGS_ITEMS_UpdRead", new { PickingId = PickingId, Ticket = ticket, Read = read });

		public int Delete(int PickingId)
			=> Data.ExecuteNonQuery("sp_PKG_PICKINGS_ITEMS_Del", new { PickingId = PickingId });
		#endregion

		#region Async Methods
		public Task<IEnumerable<PickingItem>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_PKG_PICKINGS_ITEMS_GetAll", FillEntity);

		public Task<IEnumerable<PickingItem>> GetByPickingIdAsync(int pickingId)
			=> DataAsync.SelectElementsAsync("sp_PKG_PICKINGS_ITEMS_GetByPickingId", new { PickingId = pickingId }, FillEntity);

		public Task<PickingItem> GetByPickingIdTicketAsync(int PickingId, string ticket)
			=> DataAsync.SelectElementAsync("sp_PKG_PICKINGS_ITEMS_GetByPickingIdTicket", new { PickingId = PickingId, Ticket = ticket }, FillEntity);

		public Task<int> InsertAsync(PickingItem entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKINGS_ITEMS_Ins", GetParameters(entity));

		public Task<int> UpdateAsync(PickingItem entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKINGS_ITEMS_Upd", GetParameters(entity));

		public Task<int> UpdateReadAsync(int PickingId, string ticket, bool read)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKINGS_ITEMS_UpdRead", new { PickingId = PickingId, Ticket = ticket, Read = read });

		public Task<int> DeleteAsync(int PickingId)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKINGS_ITEMS_Del", new { PickingId = PickingId });
		#endregion

		#region Private Methods
		private static PickingItem FillEntity(EntityBinder binder, object[] rowValues)
		{
			var pickingItem = binder.Bind<PickingItem>(rowValues);
			pickingItem.Picking = binder.Bind<Picking>(rowValues, "PKG_PICKINGS_%");
			return pickingItem;
		}
		private static Dictionary<string, object> GetParameters(PickingItem entity)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");

			var param = new Dictionary<string, object>
			{
				["@PickingId"] = entity.Picking.PickingId,
				["@Ticket"] = entity.Ticket,
				["@Cliente"] = entity.Cliente,
				["@ClienteNombre"] = entity.ClienteNombre,
				["@Pedido"] = entity.Pedido,
				["@Linea"] = entity.Linea,
				["@Articulo"] = entity.Articulo,
				["@ArticuloDescripcion"] = entity.ArticuloDescripcion,
				["@Medida"] = entity.Medida,
				["@Almacen"] = entity.Almacen,
				["@Ubicacion"] = entity.Ubicacion,
				["@Colada"] = entity.Colada,
				["@Kilos"] = entity.Kilos,
				["@Read"] = entity.Read != DateTime.MinValue ? entity.Read : (DateTime?)null,
				["@TicketLeido"] = entity.TicketLeido
			};

			return param;
		}
		#endregion
	}
}
