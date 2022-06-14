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
using Agsw.Peninsular.Data.Entities.INV;
using Agsw.Peninsular.Data.Interfaces.INV;

namespace Agsw.Peninsular.Data.SqlServer.INV
{
	public class DalInventoryItem : BackendDbDal, IDalInventoryItem
	{
		#region Sync Methods
		public IEnumerable<InventoryItem> GetAll()
			=> Data.SelectElements("sp_INV_INVENTORIES_ITEMS_GetAll", FillEntity);

		public IEnumerable<InventoryItem> GetByInventoryId(int inventoryId)
			=> Data.SelectElements("sp_INV_INVENTORIES_ITEMS_GetByInventoryId", new { InventoryId = inventoryId }, FillEntity);

		public InventoryItem GetByInventoryIdTicket(int InventoryId, string ticket)
			=> Data.SelectElement("sp_INV_INVENTORIES_ITEMS_GetByInventoryIdTicket", new { InventoryId = InventoryId, Ticket = ticket }, FillEntity);

		public int Insert(InventoryItem entity)
			=> Data.ExecuteNonQuery("sp_INV_INVENTORIES_ITEMS_Ins", GetParameters(entity));

		public int Update(InventoryItem entity)
			=> Data.ExecuteNonQuery("sp_INV_INVENTORIES_ITEMS_Upd", GetParameters(entity));

		public int UpdateRead(int InventoryId, string ticket, bool read)
			=> Data.ExecuteNonQuery("sp_INV_INVENTORIES_ITEMS_UpdRead", new { InventoryId = InventoryId, Ticket = ticket, Read = read });

		public int Delete(int InventoryId)
			=> Data.ExecuteNonQuery("sp_INV_INVENTORIES_ITEMS_Del", new { InventoryId = InventoryId });
		#endregion

		#region Async Methods
		public Task<IEnumerable<InventoryItem>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_INV_INVENTORIES_ITEMS_GetAll", FillEntity);

		public Task<IEnumerable<InventoryItem>> GetByInventoryIdAsync(int inventoryId)
			=> DataAsync.SelectElementsAsync("sp_INV_INVENTORIES_ITEMS_GetByInventoryId", new { InventoryId = inventoryId }, FillEntity);

		public Task<InventoryItem> GetByInventoryIdTicketAsync(int InventoryId, string ticket)
			=> DataAsync.SelectElementAsync("sp_INV_INVENTORIES_ITEMS_GetByInventoryIdTicket", new { InventoryId = InventoryId, Ticket = ticket }, FillEntity);

		public Task<int> InsertAsync(InventoryItem entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_INV_INVENTORIES_ITEMS_Ins", GetParameters(entity));

		public Task<int> UpdateAsync(InventoryItem entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_INV_INVENTORIES_ITEMS_Upd", GetParameters(entity));

		public Task<int> UpdateReadAsync(int InventoryId, string ticket, bool read)
			=> DataAsync.ExecuteNonQueryAsync("sp_INV_INVENTORIES_ITEMS_UpdRead", new { InventoryId = InventoryId, Ticket = ticket, Read = read });

		public Task<int> DeleteAsync(int InventoryId)
			=> DataAsync.ExecuteNonQueryAsync("sp_INV_INVENTORIES_ITEMS_Del", new { InventoryId = InventoryId });
		#endregion

		#region Private Methods
		private static InventoryItem FillEntity(EntityBinder binder, object[] rowValues)
		{
			var inventoryItem = binder.Bind<InventoryItem>(rowValues);
			inventoryItem.Inventory = binder.Bind<Inventory>(rowValues, "INV_INVENTORIES_%");
			return inventoryItem;
		}
		private static Dictionary<string, object> GetParameters(InventoryItem entity)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");

			var param = new Dictionary<string, object>
			{
				["@InventoryId"] = entity.Inventory.InventoryId,
				["@Ticket"] = entity.Ticket,
				["@Origin"] = entity.Origin,
				["@Articulo"] = entity.Articulo,
				["@ArticuloDescripcion"] = entity.ArticuloDescripcion,
				["@Medida"] = entity.Medida,
				["@AleacionI"] = entity.AleacionI,
				["@AleacionE"] = entity.AleacionE,
				["@Kilos"] = entity.Kilos,
				["@Colada"] = entity.Colada,
				["@Pedido"] = entity.Pedido,
				["@Linea"] = entity.Linea,
				["@Fecha"] = entity.Fecha,
				["@Cliente"] = entity.Cliente,
				["@ClienteNombre"] = entity.ClienteNombre,
				["@ClienteFinal"] = entity.ClienteFinal,
				["@ClienteFinalNombre"] = entity.ClienteFinalNombre,
				["@Read"] = entity.Read != DateTime.MinValue ? entity.Read : (DateTime?)null,
			};

			return param;
		}
		#endregion
	}
}
