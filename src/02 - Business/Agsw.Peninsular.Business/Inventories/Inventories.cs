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
using Agsw.Peninsular.Business.QueryAnalyzer;
using Agsw.Peninsular.Data.Interfaces.QRY;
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
		private readonly IDalUser _dalUser = Core.Injector.New<IDalUser>();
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
					#region Retrieve the user
					var userId = Token.Retrieve(inventoryNewRQ.UserId);
					var user = await _dalUser.GetByUserIdAsync(userId).ConfigureAwait(false);
					if (user == null)
					{
						Core.Log.Verbose($"UserId  [{inventoryNewRQ.UserId}] does not exist.");
						inventoryNewRS.Status = ResponseStatus.Warning;
						inventoryNewRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"UserId  [{inventoryNewRQ.UserId}] does not exist." });
						inventoryNewRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return inventoryNewRS;
					}
					#endregion

					var inventoryId = await _dalInventory.GetNextInventoryIdAsync().ConfigureAwait(false);
					var inventory = new Data.Entities.INV.Inventory
					{
						InventoryId = inventoryId,
						Warehouse = inventoryNewRQ.Warehouse,
						User = string.IsNullOrWhiteSpace(user.LastName) ? user.FirstName : $"{user.FirstName} {user.LastName}",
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
							Read = DateTime.MinValue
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

			using (var watch = Watch.Create("Inventory Get All request process", LogLevel.Stats))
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
		/// Inventory Get By Date
		/// </summary>
		public async Task<InventoryGetByDateRS> InventoryGetByDateAsync(InventoryGetByDateRQ inventoryGetByDateRQ)
		{
			var inventoryGetByDateRS = new InventoryGetByDateRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Inventories = new List<Models.Inventories.Inventory>()
			};

			using (var watch = Watch.Create("Inventory Get By Date request process", LogLevel.Stats))
			{
				try
				{
					foreach (var inventory in await _dalInventory.GetByDateAsync(inventoryGetByDateRQ.Date).ConfigureAwait(false))
					{
						inventoryGetByDateRS.Inventories.Add(new Models.Inventories.Inventory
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

					inventoryGetByDateRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					inventoryGetByDateRS.Status = ResponseStatus.Error;
					inventoryGetByDateRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					inventoryGetByDateRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return inventoryGetByDateRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Inventory Get By Date Range
		/// </summary>
		public async Task<InventoryGetByDateRangeRS> InventoryGetByDateRangeAsync(InventoryGetByDateRangeRQ inventoryGetByDateRQ)
		{
			var inventoryGetByDateRangeRS = new InventoryGetByDateRangeRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Inventories = new List<Models.Inventories.Inventory>()
			};

			using (var watch = Watch.Create("Inventory Get By Date Range request process", LogLevel.Stats))
			{
				try
				{
					foreach (var inventory in await _dalInventory.GetByDateRangeAsync(inventoryGetByDateRQ.DateFrom, inventoryGetByDateRQ.DateTo).ConfigureAwait(false))
					{
						inventoryGetByDateRangeRS.Inventories.Add(new Models.Inventories.Inventory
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

					inventoryGetByDateRangeRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					inventoryGetByDateRangeRS.Status = ResponseStatus.Error;
					inventoryGetByDateRangeRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					inventoryGetByDateRangeRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return inventoryGetByDateRangeRS;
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
						Items = new List<TICKET>()
					};

					foreach (var inventoryItem in await _dalInventoryItem.GetByInventoryIdAsync(inventoryGetByInventoryIdRQ.InventoryId).ConfigureAwait(false))
					{
						inventoryGetByInventoryIdRS.Inventory.Items.Add(new TICKET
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
		/// Inventories Upd Device
		/// </summary>
		public async Task<InventoryUpdDeviceRS> InventoryUpdDeviceAsync(InventoryUpdDeviceRQ inventoryUpdDeviceRQ)
		{
			var inventoryUpdDeviceRS = new InventoryUpdDeviceRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Inventories Upd Device request process", LogLevel.Stats))
			{
				try
				{
					#region Upd Device Picking
					var ret = await _dalInventory.UpdateDeviceAsync(inventoryUpdDeviceRQ.InventoryId, inventoryUpdDeviceRQ.Device).ConfigureAwait(false);

					if (ret == 0)
					{
						Core.Log.Verbose($"The device of inventpry {inventoryUpdDeviceRQ.InventoryId} has not been changed.");
						inventoryUpdDeviceRS.Status = ResponseStatus.Error;
						inventoryUpdDeviceRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"The device of inventory {inventoryUpdDeviceRQ.InventoryId} has not been changed." });
						inventoryUpdDeviceRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					}
					else
						inventoryUpdDeviceRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
					#endregion

				}
				catch (Exception ex)
				{
					inventoryUpdDeviceRS.Status = ResponseStatus.Error;
					inventoryUpdDeviceRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					inventoryUpdDeviceRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return inventoryUpdDeviceRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Inventory Del
		/// </summary>
		public async Task<InventoryDelRS> InventoryDelAsync(InventoryDelRQ inventoryDelRQ)
		{
			var inventoryDelRS = new InventoryDelRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Inventory Del request process", LogLevel.Stats))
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

		/// <inheritdoc />
		/// <summary>
		/// Inventory Close
		/// </summary>
		public async Task<InventoryCloseRS> InventoryCloseAsync(InventoryCloseRQ inventoryCloseRQ)
		{
			var inventoryCloseRS = new InventoryCloseRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Inventory Close request process", LogLevel.Stats))
			{
				try
				{
					var inventory = await _dalInventory.GetByInventoryIdAsync(inventoryCloseRQ.InventoryId).ConfigureAwait(false);
					if (inventory == null)
					{
						inventoryCloseRS.Status = ResponseStatus.Error;
						inventoryCloseRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"inventory {inventoryCloseRQ.InventoryId} does not exist." });
						Core.Log.Warning($"inventory {inventoryCloseRQ.InventoryId} does not exist.");
						return inventoryCloseRS;
					}

					foreach (var item in inventoryCloseRQ.Items)
					{
						if (item.Origin == InventoryOrigin.Movex)
						{
							if (item.Read != DateTime.MinValue)
							{
								var articulo = await _dalInventoryItem.GetByInventoryIdTicketAsync(inventoryCloseRQ.InventoryId, item.Ticket).ConfigureAwait(false);
								if (articulo != null)
								{
									articulo.Read = item.Read;
									await _dalInventoryItem.UpdateAsync(articulo).ConfigureAwait(false);
								}
								else
								{
									inventoryCloseRS.Status = ResponseStatus.Error;
									inventoryCloseRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"Ticket {item.Ticket} for inventory {inventoryCloseRQ.InventoryId} does not exist." });
									Core.Log.Warning($"Ticket {item.Ticket} for inventory {inventoryCloseRQ.InventoryId} does not exist.");
									return inventoryCloseRS;
								}
							}
						}
						else
						{
							var inventoryItem = await _dalInventoryItem.GetByInventoryIdTicketAsync(inventory.InventoryId, item.Ticket).ConfigureAwait(false);
							if (inventoryItem == null)
							{
								await _dalInventoryItem.InsertAsync(new InventoryItem
								{
									Inventory = inventory,
									Ticket = item.Ticket,
									Origin = item.Origin,
									Articulo = item.Articulo,
									ArticuloDescripcion = item.ArticuloDescripcion,
									Medida = item.Medida,
									AleacionI = item.AleacionI,
									AleacionE = item.AleacionE,
									Kilos = item.Kilos,
									Colada = item.Colada,
									Pedido = item.Pedido,
									Linea = item.Linea,
									Fecha = item.Fecha,
									Cliente = item.Cliente,
									ClienteNombre = item.ClienteNombre,
									ClienteFinal = item.ClienteFinal,
									ClienteFinalNombre = item.ClienteFinalNombre,
									Read = item.Read
								}).ConfigureAwait(false);
							}
						}
					}

					inventory.ClosedDate = DateTime.Now;
					inventory.Status = InventoryStatus.Completed;
					await _dalInventory.UpdateAsync(inventory).ConfigureAwait(false);

					inventoryCloseRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					inventoryCloseRS.Status = ResponseStatus.Error;
					inventoryCloseRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					inventoryCloseRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return inventoryCloseRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Inventory Get Ticket
		/// </summary>
		public async Task<InventoryGetTicketRS> InventoryGetTicketAsync(InventoryGetTicketRQ inventoryGetTicketRQ)
		{
			var inventoryGetTicketRS = new InventoryGetTicketRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Inventory Ticket request process", LogLevel.Stats))
			{
				try
				{
					var ticket = _dalSTOCK.GetByConoWhloBano(1M, inventoryGetTicketRQ.Warehouse, inventoryGetTicketRQ.Ticket);
					if (ticket == null)
					{
						inventoryGetTicketRS.Status = ResponseStatus.Error;
						inventoryGetTicketRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"Ticket {inventoryGetTicketRQ.Ticket} for warehouse {inventoryGetTicketRQ.Warehouse} does not exist." });
						Core.Log.Warning($"Ticket {inventoryGetTicketRQ.Ticket} for warehouse {inventoryGetTicketRQ.Warehouse} does not exist.");
						return inventoryGetTicketRS;
					}

					var fecha = ticket.FECHA.ToString();
					inventoryGetTicketRS.Ticket = ticket.TICKET;
					inventoryGetTicketRS.Ticket = ticket.TICKET;
					inventoryGetTicketRS.Articulo = ticket.ARTICULO;
					inventoryGetTicketRS.ArticuloDescripcion = ticket.DES_ARTICULO;
					inventoryGetTicketRS.Medida = ticket.MEDIDA;
					inventoryGetTicketRS.AleacionI = ticket.ALEACION_I;
					inventoryGetTicketRS.AleacionE = ticket.ALEACION_I;
					inventoryGetTicketRS.Kilos = ticket.KILOS;
					inventoryGetTicketRS.Colada = ticket.COLADA;
					inventoryGetTicketRS.Pedido = ticket.PEDIDO;
					inventoryGetTicketRS.Linea = decimal.ToInt32(ticket.LINEA);
					inventoryGetTicketRS.Fecha = DateTime.Parse($"{fecha.Substring(6, 2)}/{fecha.Substring(4, 2)}/{fecha.Substring(0, 4)}");
					inventoryGetTicketRS.Cliente = ticket.CLIENTE;
					inventoryGetTicketRS.ClienteNombre = ticket.CLIENTE_NOMBRE;
					inventoryGetTicketRS.ClienteFinal = ticket.CLIENTE_FINAL;
					inventoryGetTicketRS.ClienteFinalNombre = ticket.CLIENTE_FINAL_NOMBRE;

					inventoryGetTicketRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					inventoryGetTicketRS.Status = ResponseStatus.Error;
					inventoryGetTicketRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					inventoryGetTicketRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return inventoryGetTicketRS;
		}
		#endregion
	}
}
