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
	public class DalPicking2Item : BackendDbDal, IDalPicking2Item
	{
		#region Sync Methods
		public IEnumerable<Picking2Item> GetAll()
			=> Data.SelectElements("sp_PKG_PICKING2_ITEMS_GetAll", FillEntity);

		public IEnumerable<Picking2Item> GetByPickingId(int pickingId)
			=> Data.SelectElements("sp_PKG_PICKING2_ITEMS_GetByPickingId", new { PickingId = pickingId }, FillEntity);

		public Picking2Item GetByPickingIdTicket(int PickingId, string ticket)
			=> Data.SelectElement("sp_PKG_PICKING2_ITEMS_GetByPickingIdTicket", new { PickingId = PickingId, Ticket = ticket }, FillEntity);

		public decimal GetWeightByPickingIdt(int PickingId)
			=> Data.SelectScalar<decimal>("sp_PKG_PICKING2_ITEMS_GetWeightByPickingId", new { PickingId = PickingId });

		public int Insert(Picking2Item entity)
			=> Data.ExecuteNonQuery("sp_PKG_PICKING2_ITEMS_Ins", GetParameters(entity));

		public int Update(Picking2Item entity)
			=> Data.ExecuteNonQuery("sp_PKG_PICKING2_ITEMS_Upd", GetParameters(entity));

		public int UpdateRead(int PickingId, string ticket, bool read)
			=> Data.ExecuteNonQuery("sp_PKG_PICKING2_ITEMS_UpdRead", new { PickingId = PickingId, Ticket = ticket, Read = read });

		public int Delete(int PickingId)
			=> Data.ExecuteNonQuery("sp_PKG_PICKING2_ITEMS_Del", new { PickingId = PickingId });

		public int DeleteByCustomerIndex(int PickingId, string division, string cliente, int index, int suffix)
			=> Data.ExecuteNonQuery("sp_PKG_PICKING2_ITEMS_DelByCustomerIndex", new { PickingId = PickingId, Division = division, Cliente = cliente, Index = index, Suffix = suffix });
		#endregion

		#region Async Methods
		public Task<IEnumerable<Picking2Item>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_PKG_PICKING2_ITEMS_GetAll", FillEntity);

		public Task<IEnumerable<Picking2Item>> GetByPickingIdAsync(int pickingId)
			=> DataAsync.SelectElementsAsync("sp_PKG_PICKING2_ITEMS_GetByPickingId", new { PickingId = pickingId }, FillEntity);

		public Task<Picking2Item> GetByPickingIdTicketAsync(int PickingId, string ticket)
			=> DataAsync.SelectElementAsync("sp_PKG_PICKING2_ITEMS_GetByPickingIdTicket", new { PickingId = PickingId, Ticket = ticket }, FillEntity);

		public Task<decimal> GetWeightByPickingIdAsync(int PickingId)
			=> DataAsync.SelectScalarAsync<decimal>("sp_PKG_PICKING2_ITEMS_GetWeightByPickingId", new { PickingId = PickingId });

		public Task<int> InsertAsync(Picking2Item entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKING2_ITEMS_Ins", GetParameters(entity));

		public Task<int> UpdateAsync(Picking2Item entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKING2_ITEMS_Upd", GetParameters(entity));

		public Task<int> UpdateReadAsync(int PickingId, string ticket, bool read)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKING2_ITEMS_UpdRead", new { PickingId = PickingId, Ticket = ticket, Read = read });

		public Task<int> DeleteAsync(int PickingId)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKING2_ITEMS_Del", new { PickingId = PickingId });

		public Task<int> DeleteByCustomerIndexAsync(int PickingId, string division, string cliente, int index, int suffix)
			=> DataAsync.ExecuteNonQueryAsync("sp_PKG_PICKING2_ITEMS_DelByCustomerIndex", new { PickingId = PickingId, Division = division, Cliente = cliente, Index = index, Suffix = suffix });
		#endregion

		#region Private Methods
		private static Picking2Item FillEntity(EntityBinder binder, object[] rowValues)
		{
			var pickingItem = binder.Bind<Picking2Item>(rowValues);
			pickingItem.Picking = binder.Bind<Picking>(rowValues, "PKG_PICKINGS_%");
			return pickingItem;
		}
		private static Dictionary<string, object> GetParameters(Picking2Item entity)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");

			var param = new Dictionary<string, object>
			{
				["@PickingId"] = entity.Picking.PickingId,
				["@Ticket"] = entity.Ticket,
				["@Division"] = entity.Division,
				["@Cliente"] = entity.Cliente,
				["@ClienteNombre"] = entity.ClienteNombre,
				["@Index"] = entity.Index,
				["@Suffix"] = entity.Suffix,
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
