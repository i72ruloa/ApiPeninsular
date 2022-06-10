/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TWCore;
using TWCore.Diagnostics.Log;
using Agsw.Peninsular.Models.Enums;
using Agsw.Peninsular.Models;
using Agsw.Peninsular.Data.Entities.INV;
using Agsw.Peninsular.Data.Interfaces.INV;
using Agsw.Peninsular.Models.Inventories;
using Agsw.Peninsular.Data.Movex.Interfaces;
using Agsw.Peninsular.Data.Movex.Db2;
// ReSharper disable UnusedMember.Global

namespace Agsw.Peninsular.Business.Inventories
{
	/// <inheritdoc />
	/// <summary>
	/// Business Inventories
	/// </summary>
	public class Inventories
	{
		private IDalSTOCK _dalSTOCK;

		#region Field
		private readonly IDalInventory _dalInventory = Core.Injector.New<IDalInventory>();
		private readonly IDalInventoryItem _dalInventoryItem = Core.Injector.New<IDalInventoryItem>();
		#endregion

		/// <summary>
		/// Inventories
		/// </summary>
		public Inventories()
		{
			_dalSTOCK = new DalSTOCK();
		}

		#region Inventories
		/// <inheritdoc />
		/// <summary>
		/// Inventory New
		/// </summary>
		public async Task<InventoryNewRS> InventoryNewAsync(InventoryNewRQ inventoryNewRQ)
		{
			var inventoryNewRS = new InventoryNewRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Inventory New request process", LogLevel.Stats))
			{
				try
				{
					var inventoryId = await _dalInventory.GetNextInventoryIdAsync().ConfigureAwait(false);
					var inventory = new Data.Entities.INV.Inventory
					{
						InventoryId = inventoryId,
						Warehouse = inventoryNewRQ.Warehouse,
						User = "SYSTEM",
						CreatedDate = DateTime.Now,
						ClosedDate = DateTime.MinValue,
						Device = null,
						Status = InventoryStatus.Preparation
					};
					var ret = await _dalInventory.InsertAsync(inventory).ConfigureAwait(false);
					if (ret == 0)
					{
						inventoryNewRS.Status = ResponseStatus.Error;
						inventoryNewRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = "Error when creating the inventory." });
						Core.Log.Warning("Error when creating the inventory.");
						return inventoryNewRS;
					}

					inventoryNewRS.InventoryId = inventory.InventoryId;
					inventoryNewRS.Warehouse = inventory.Warehouse;
					inventoryNewRS.User = inventory.User;
					inventoryNewRS.CreatedDate = inventory.CreatedDate;
					inventoryNewRS.ClosedDate = inventory.ClosedDate.HasValue ? inventory.ClosedDate.Value : DateTime.MinValue;
					inventoryNewRS.Device = inventory.Device;
					inventoryNewRS.InventoryStatus = inventory.Status;
					//inventoryNewRS.Items = new List<Item>();

					foreach (var stock in _dalSTOCK.GetByConoWhlo(1M, inventoryNewRQ.Warehouse))
					{
						var fecha = stock.FECHA.ToString();
						var inventoryItem = new InventoryItem
						{
							Inventory = inventory,
							Ticket = stock.TICKET,
							Origin = InventoryOrigin.Movex,
							Articulo = stock.ARTICULO,
							ArticuloDescripcion = stock.DES_ARTICULO,
							Medida = stock.MEDIDA,
							AleacionI = stock.ALEACION_I,
							AleacionE = stock.ALEACION_I,
							Kilos = stock.KILOS,
							Colada = stock.COLADA,
							Pedido = stock.PEDIDO,
							Linea = decimal.ToInt32(stock.LINEA),
							Fecha = DateTime.Parse($"{fecha.Substring(6, 2)}/{fecha.Substring(4, 2)}/{fecha.Substring(0, 4)}"),
							Cliente = stock.CLIENTE,
							ClienteNombre = stock.CLIENTE_NOMBRE,
							ClienteFinal = stock.CLIENTE_FINAL,
							ClienteFinalNombre = stock.CLIENTE_FINAL_NOMBRE,
							Read = false
						};
						ret = await _dalInventoryItem.InsertAsync(inventoryItem).ConfigureAwait(false);
						if (ret == 0)
						{
							inventoryNewRS.Status = ResponseStatus.Error;
							inventoryNewRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = "Error when creating the inventory." });
							Core.Log.Warning("Error when creating the inventory.");
							return inventoryNewRS;
						}

						//inventoryNewRS.Items.Add(new Item
						//{
						//	Ticket = inventoryItem.Ticket,
						//	Origin = inventoryItem.Origin,
						//	Articulo = inventoryItem.Articulo,
						//	ArticuloDescripcion = inventoryItem.ArticuloDescripcion,
						//	Medida = inventoryItem.Medida,
						//	AleacionI = inventoryItem.AleacionI,
						//	AleacionE = inventoryItem.AleacionE,
						//	Kilos = inventoryItem.Kilos,
						//	Colada = inventoryItem.Colada,
						//	Pedido = inventoryItem.Pedido,
						//	Linea = inventoryItem.Linea,
						//	Fecha = inventoryItem.Fecha,
						//	Cliente = inventoryItem.Cliente,
						//	ClienteNombre = inventoryItem.ClienteNombre,
						//	ClienteFinal = inventoryItem.ClienteFinal,
						//	ClienteFinalNombre = inventoryItem.ClienteFinalNombre
						//});
					}

					inventoryNewRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					inventoryNewRS.Status = ResponseStatus.Error;
					inventoryNewRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					inventoryNewRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return inventoryNewRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Inventory Get All
		/// </summary>
		public async Task<InventoryGetAllRS> InventoryGetAllAsync(InventoryGetAllRQ inventoryGetAllRQ)
		{
			var inventoryGetAllRS = new InventoryGetAllRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Inventories = new List<Models.Inventories.Inventory>()
			};

			using (var watch = Watch.Create("Inventory Get request process", LogLevel.Stats))
			{
				try
				{
					foreach (var inventory in await _dalInventory.GetAllAsync().ConfigureAwait(false))
					{
						inventoryGetAllRS.Inventories.Add(new Models.Inventories.Inventory
						{
							InventoryId = inventory.InventoryId,
							Warehouse = inventory.Warehouse,
							User = inventory.User,
							CreatedDate = inventory.CreatedDate,
							ClosedDate = inventory.ClosedDate.HasValue ? inventory.ClosedDate.Value : DateTime.MinValue,
							Device = inventory.Device,
							Status = inventory.Status
						});
					}

					inventoryGetAllRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					inventoryGetAllRS.Status = ResponseStatus.Error;
					inventoryGetAllRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					inventoryGetAllRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return inventoryGetAllRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Inventory Get Available
		/// </summary>
		public async Task<InventoryGetAvailableRS> InventoryGetAvailableAsync(InventoryGetAvailableRQ inventoryGetAvailableRQ)
		{
			var inventoryGetAvailableRS = new InventoryGetAvailableRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Inventories = new List<Models.Inventories.Inventory>()
			};

			using (var watch = Watch.Create("Inventory Get Available request process", LogLevel.Stats))
			{
				try
				{
					foreach (var inventory in await _dalInventory.GetAvailableAsync().ConfigureAwait(false))
					{
						inventoryGetAvailableRS.Inventories.Add(new Models.Inventories.Inventory
						{
							InventoryId = inventory.InventoryId,
							Warehouse = inventory.Warehouse,
							User = inventory.User,
							CreatedDate = inventory.CreatedDate,
							ClosedDate = inventory.ClosedDate.HasValue ? inventory.ClosedDate.Value : DateTime.MinValue,
							Device = inventory.Device,
							Status = inventory.Status
						});
					}

					inventoryGetAvailableRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					inventoryGetAvailableRS.Status = ResponseStatus.Error;
					inventoryGetAvailableRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					inventoryGetAvailableRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return inventoryGetAvailableRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Inventory Get By InventoryId
		/// </summary>
		public async Task<InventoryGetByInventoryIdRS> InventoryGetByInventoryIdAsync(InventoryGetByInventoryIdRQ inventoryGetByInventoryIdRQ)
		{
			var inventoryGetByInventoryIdRS = new InventoryGetByInventoryIdRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Inventory Get request process", LogLevel.Stats))
			{
				try
				{
					var inventory = await _dalInventory.GetByInventoryIdAsync(inventoryGetByInventoryIdRQ.InventoryId).ConfigureAwait(false);
					if (inventory == null)
					{
						inventoryGetByInventoryIdRS.Status = ResponseStatus.Error;
						inventoryGetByInventoryIdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"inventory {inventoryGetByInventoryIdRQ.InventoryId} does not exist." });
						Core.Log.Warning($"inventory {inventoryGetByInventoryIdRQ.InventoryId} does not exist.");
						return inventoryGetByInventoryIdRS;
					}

					inventoryGetByInventoryIdRS.Inventory = new Models.Inventories.Inventory
					{
						InventoryId = inventory.InventoryId,
						Warehouse = inventory.Warehouse,
						User = inventory.User,
						CreatedDate = inventory.CreatedDate,
						ClosedDate = inventory.ClosedDate.HasValue ? inventory.ClosedDate.Value : DateTime.MinValue,
						Device = inventory.Device,
						Status = inventory.Status,
						Items = new List<Item>()
					};

					foreach (var inventoryItem in await _dalInventoryItem.GetByInventoryIdAsync(inventoryGetByInventoryIdRQ.InventoryId).ConfigureAwait(false))
					{
						inventoryGetByInventoryIdRS.Inventory.Items.Add(new Item
						{
							Ticket = inventoryItem.Ticket,
							Origin = inventoryItem.Origin,
							Articulo = inventoryItem.Articulo,
							ArticuloDescripcion = inventoryItem.ArticuloDescripcion,
							Medida = inventoryItem.Medida,
							AleacionI = inventoryItem.AleacionI,
							AleacionE = inventoryItem.AleacionE,
							Kilos = inventoryItem.Kilos,
							Colada = inventoryItem.Colada,
							Pedido = inventoryItem.Pedido,
							Linea = inventoryItem.Linea,
							Fecha = inventoryItem.Fecha,
							Cliente = inventoryItem.Cliente,
							ClienteNombre = inventoryItem.ClienteNombre,
							ClienteFinal = inventoryItem.ClienteFinal,
							ClienteFinalNombre = inventoryItem.ClienteFinalNombre,
							Read = inventoryItem.Read
						});
					}

					inventoryGetByInventoryIdRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					inventoryGetByInventoryIdRS.Status = ResponseStatus.Error;
					inventoryGetByInventoryIdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					inventoryGetByInventoryIdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return inventoryGetByInventoryIdRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Inventory Upd Status
		/// </summary>
		public async Task<InventoryUpdStatusRS> InventoryUpdStatusAsync(InventoryUpdStatusRQ inventoryUpdStatusRQ)
		{
			var inventoryUpdStatusRS = new InventoryUpdStatusRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Inventory Upd Status request process", LogLevel.Stats))
			{
				try
				{
					var ret = await _dalInventory.UpdateStatusAsync(inventoryUpdStatusRQ.InventoryId, inventoryUpdStatusRQ.Status).ConfigureAwait(false);
					if (ret == 0)
					{
						inventoryUpdStatusRS.Status = ResponseStatus.Error;
						inventoryUpdStatusRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = "Error updating inventory status." });
						Core.Log.Warning("Error updating inventory status.");
						return inventoryUpdStatusRS;
					}

					inventoryUpdStatusRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					inventoryUpdStatusRS.Status = ResponseStatus.Error;
					inventoryUpdStatusRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					inventoryUpdStatusRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return inventoryUpdStatusRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Inventory Del Status
		/// </summary>
		public async Task<InventoryDelRS> InventoryDelAsync(InventoryDelRQ inventoryDelRQ)
		{
			var inventoryDelRS = new InventoryDelRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Inventory Del Status request process", LogLevel.Stats))
			{
				try
				{
					var ret = await _dalInventory.DeleteAsync(inventoryDelRQ.InventoryId).ConfigureAwait(false);
					if (ret == 0)
					{
						inventoryDelRS.Status = ResponseStatus.Error;
						inventoryDelRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = "Error deleting inventory." });
						Core.Log.Warning("Error deleting inventory.");
						return inventoryDelRS;
					}

					inventoryDelRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					inventoryDelRS.Status = ResponseStatus.Error;
					inventoryDelRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					inventoryDelRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return inventoryDelRS;
		}
		#endregion
	}
}
