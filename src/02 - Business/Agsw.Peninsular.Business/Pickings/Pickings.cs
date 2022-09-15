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
using Agsw.Peninsular.Data.Entities.PKG;
using Agsw.Peninsular.Data.Interfaces.PKG;
using Agsw.Peninsular.Models.Pickings;
using Agsw.Peninsular.Data.Movex.Interfaces;
using Agsw.Peninsular.Data.Movex.Db2;
using Agsw.Peninsular.Business.QueryAnalyzer;
using Agsw.Peninsular.Data.Interfaces.QRY;
using System.Linq;
// ReSharper disable UnusedMember.Global

namespace Agsw.Peninsular.Business.Pickings
{
	/// <inheritdoc />
	/// <summary>
	/// Business Pickings
	/// </summary>
	public class Pickings
	{
		private IDalPICKING _dalPICKING;

		#region Field
		private readonly IDalUser _dalUser = Core.Injector.New<IDalUser>();
		private readonly IDalPicking2 _dalPicking = Core.Injector.New<IDalPicking2>();
		private readonly IDalPicking2Item _dalPickingItem = Core.Injector.New<IDalPicking2Item>();
		private readonly IDalPicking2ItemRequirement _dalPickingItemRequirement = Core.Injector.New<IDalPicking2ItemRequirement>();
		private readonly Requirements.Requirements _requirements = new Requirements.Requirements();
		#endregion

		#region Ctor
		/// <summary>
		/// Pickings
		/// </summary>
		public Pickings()
		{
			_dalPICKING = new DalPICKING();
		}
		#endregion

		#region Pickings
		/// <inheritdoc />
		/// <summary>
		/// Picking New
		/// </summary>
		public async Task<PickingNewRS> PickingNewAsync(PickingNewRQ pickingNewRQ)
		{
			var pickingNewRS = new PickingNewRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Picking New request process", LogLevel.Stats))
			{
				try
				{
					#region Retrieve the user
					var userId = Token.Retrieve(pickingNewRQ.UserId);
					var user = await _dalUser.GetByUserIdAsync(userId).ConfigureAwait(false);
					if (user == null)
					{
						Core.Log.Verbose($"UserId  [{pickingNewRQ.UserId}] does not exist.");
						pickingNewRS.Status = ResponseStatus.Warning;
						pickingNewRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"UserId  [{pickingNewRQ.UserId}] does not exist." });
						pickingNewRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return pickingNewRS;
					}
					#endregion

					var pickingId = await _dalPicking.GetNextPickingIdAsync().ConfigureAwait(false);
					var picking = new Picking2
					{
						PickingId = pickingId,
						Warehouse = pickingNewRQ.Warehouse,
						User = string.IsNullOrWhiteSpace(user.LastName) ? user.FirstName : $"{user.FirstName} {user.LastName}",
						CreatedDate = DateTime.Now,
						ClosedDate = DateTime.MinValue,
						Device = null,
						Status = PickingStatus.Preparation
					};
					var ret = await _dalPicking.InsertAsync(picking).ConfigureAwait(false);
					if (ret == 0)
					{
						pickingNewRS.Status = ResponseStatus.Error;
						pickingNewRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = "Error when creating the picking." });
						Core.Log.Warning("Error when creating the picking.");
						return pickingNewRS;
					}

					pickingNewRS.PickingId = picking.PickingId;
					pickingNewRS.Warehouse = picking.Warehouse;
					pickingNewRS.User = picking.User;
					pickingNewRS.CreatedDate = picking.CreatedDate;
					pickingNewRS.ClosedDate = picking.ClosedDate.HasValue ? picking.ClosedDate.Value : DateTime.MinValue;
					pickingNewRS.Device = picking.Device;
					pickingNewRS.PickingStatus = picking.Status;

					pickingNewRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					pickingNewRS.Status = ResponseStatus.Error;
					pickingNewRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingNewRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingNewRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Picking Get All
		/// </summary>
		public async Task<PickingGetAllRS> PickingGetAllAsync(PickingGetAllRQ pickingGetAllRQ)
		{
			var pickingGetAllRS = new PickingGetAllRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Pickings = new List<Models.Pickings.Picking>()
			};

			using (var watch = Watch.Create("Picking Get All request process", LogLevel.Stats))
			{
				try
				{
					foreach (var picking in await _dalPicking.GetAllAsync().ConfigureAwait(false))
					{
						pickingGetAllRS.Pickings.Add(new Models.Pickings.Picking
						{
							PickingId = picking.PickingId,
							Warehouse = picking.Warehouse,
							User = picking.User,
							CreatedDate = picking.CreatedDate,
							ClosedDate = picking.ClosedDate.HasValue ? picking.ClosedDate.Value : DateTime.MinValue,
							Device = picking.Device,
							Status = picking.Status
						});
					}

					pickingGetAllRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					pickingGetAllRS.Status = ResponseStatus.Error;
					pickingGetAllRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingGetAllRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingGetAllRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Picking Get By Date
		/// </summary>
		public async Task<PickingGetByDateRS> PickingGetByDateAsync(PickingGetByDateRQ pickingGetByDateRQ)
		{
			var pickingGetByDateRS = new PickingGetByDateRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Pickings = new List<Models.Pickings.Picking>()
			};

			using (var watch = Watch.Create("Picking Get By Date request process", LogLevel.Stats))
			{
				try
				{
					foreach (var picking in await _dalPicking.GetByDateAsync(pickingGetByDateRQ.Date).ConfigureAwait(false))
					{
						var weight = await _dalPickingItem.GetWeightByPickingIdAsync(picking.PickingId).ConfigureAwait(false);
						pickingGetByDateRS.Pickings.Add(new Models.Pickings.Picking
						{
							PickingId = picking.PickingId,
							Warehouse = picking.Warehouse,
							User = picking.User,
							CreatedDate = picking.CreatedDate,
							ClosedDate = picking.ClosedDate.HasValue ? picking.ClosedDate.Value : DateTime.MinValue,
							Device = picking.Device,
							Status = picking.Status,
							Weight = weight
						});
					}

					pickingGetByDateRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					pickingGetByDateRS.Status = ResponseStatus.Error;
					pickingGetByDateRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingGetByDateRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingGetByDateRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Picking Get By Date Range
		/// </summary>
		public async Task<PickingGetByDateRangeRS> PickingGetByDateRangeAsync(PickingGetByDateRangeRQ pickingGetByDateRangeRQ)
		{
			var pickingGetByDateRangeRS = new PickingGetByDateRangeRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Pickings = new List<Models.Pickings.Picking>()
			};

			using (var watch = Watch.Create("Picking Get By Date Range request process", LogLevel.Stats))
			{
				try
				{
					foreach (var picking in await _dalPicking.GetByDateRangeAsync(pickingGetByDateRangeRQ.DateFrom, pickingGetByDateRangeRQ.DateTo).ConfigureAwait(false))
					{
						var weight = await _dalPickingItem.GetWeightByPickingIdAsync(picking.PickingId).ConfigureAwait(false);
						pickingGetByDateRangeRS.Pickings.Add(new Models.Pickings.Picking
						{
							PickingId = picking.PickingId,
							Warehouse = picking.Warehouse,
							User = picking.User,
							CreatedDate = picking.CreatedDate,
							ClosedDate = picking.ClosedDate.HasValue ? picking.ClosedDate.Value : DateTime.MinValue,
							Device = picking.Device,
							Status = picking.Status,
							Weight = weight
						});
					}

					pickingGetByDateRangeRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					pickingGetByDateRangeRS.Status = ResponseStatus.Error;
					pickingGetByDateRangeRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingGetByDateRangeRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingGetByDateRangeRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Picking Get Available
		/// </summary>
		public async Task<PickingGetAvailableRS> PickingGetAvailableAsync(PickingGetAvailableRQ pickingGetAvailableRQ)
		{
			var pickingGetAvailableRS = new PickingGetAvailableRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Pickings = new List<Models.Pickings.Picking>()
			};

			using (var watch = Watch.Create("Picking Get Available request process", LogLevel.Stats))
			{
				try
				{
					foreach (var picking in await _dalPicking.GetAvailableAsync().ConfigureAwait(false))
					{
						var weight = await _dalPickingItem.GetWeightByPickingIdAsync(picking.PickingId).ConfigureAwait(false);
						pickingGetAvailableRS.Pickings.Add(new Models.Pickings.Picking
						{
							PickingId = picking.PickingId,
							Warehouse = picking.Warehouse,
							User = picking.User,
							CreatedDate = picking.CreatedDate,
							ClosedDate = picking.ClosedDate.HasValue ? picking.ClosedDate.Value : DateTime.MinValue,
							Device = picking.Device,
							Status = picking.Status,
							Weight = weight
						});
					}

					pickingGetAvailableRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					pickingGetAvailableRS.Status = ResponseStatus.Error;
					pickingGetAvailableRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingGetAvailableRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingGetAvailableRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Picking Get By PickingId
		/// </summary>
		public async Task<PickingGetByPickingIdRS> PickingGetByPickingIdAsync(PickingGetByPickingIdRQ pickingGetByPickingIdRQ)
		{
			var pickingGetByPickingIdRS = new PickingGetByPickingIdRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Picking Get request process", LogLevel.Stats))
			{
				try
				{
					var picking = await _dalPicking.GetByPickingIdAsync(pickingGetByPickingIdRQ.PickingId).ConfigureAwait(false);
					if (picking == null)
					{
						pickingGetByPickingIdRS.Status = ResponseStatus.Error;
						pickingGetByPickingIdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"picking {pickingGetByPickingIdRQ.PickingId} does not exist." });
						Core.Log.Warning($"picking {pickingGetByPickingIdRQ.PickingId} does not exist.");
						return pickingGetByPickingIdRS;
					}

					var weight = await _dalPickingItem.GetWeightByPickingIdAsync(picking.PickingId).ConfigureAwait(false);

					pickingGetByPickingIdRS.Picking = new Models.Pickings.Picking
					{
						PickingId = picking.PickingId,
						Warehouse = picking.Warehouse,
						User = picking.User,
						CreatedDate = picking.CreatedDate,
						ClosedDate = picking.ClosedDate.HasValue ? picking.ClosedDate.Value : DateTime.MinValue,
						Device = picking.Device,
						Status = picking.Status,
						Weight = weight,
						Clientes = new List<Customer>()
					};

					Customer customer = null;
					var key1 = string.Empty;
					foreach (var pickingItem in await _dalPickingItem.GetByPickingIdAsync(pickingGetByPickingIdRQ.PickingId).ConfigureAwait(false))
					{
						if (key1 != $"{pickingItem.Division}|{pickingItem.Cliente}|{pickingItem.Index}|{pickingItem.Suffix}")
						{
							key1 = $"{pickingItem.Division}|{pickingItem.Cliente}|{pickingItem.Index}|{pickingItem.Suffix}";
							customer = new Customer
							{
								Division = pickingItem.Division,
								Cliente = pickingItem.Cliente,
								Nombre = pickingItem.ClienteNombre,
								Index = pickingItem.Index,
								Suffix = pickingItem.Suffix,
								Pedidos = new List<Order>()
							};
							pickingGetByPickingIdRS.Picking.Clientes.Add(customer);
						}

						var order = new Order
						{
							Pedido = pickingItem.Pedido,
							Linea = pickingItem.Linea,
							Articulo = pickingItem.Articulo,
							ArticuloDescripcion = pickingItem.ArticuloDescripcion,
							Medida = pickingItem.Medida,
							Almacen = pickingItem.Almacen,
							Ubicacion = pickingItem.Ubicacion,
							Ticket = pickingItem.Ticket,
							Colada = pickingItem.Colada,
							Kilos = pickingItem.Kilos,
							Requerimientos = new List<Requirement>()
						};
						customer.Pedidos.Add(order);

						foreach (var pickingItemRequirement in await _dalPickingItemRequirement.GetByPickingIdTicketAsync(pickingGetByPickingIdRQ.PickingId, order.Ticket).ConfigureAwait(false))
						{
							order.Requerimientos.Add(new Requirement
							{
								Name = pickingItemRequirement.Requirement,
								Value = pickingItemRequirement.Value
							});
						}
					}

					pickingGetByPickingIdRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					pickingGetByPickingIdRS.Status = ResponseStatus.Error;
					pickingGetByPickingIdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingGetByPickingIdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingGetByPickingIdRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Picking Upd Status
		/// </summary>
		public async Task<PickingUpdStatusRS> PickingUpdStatusAsync(PickingUpdStatusRQ pickingUpdStatusRQ)
		{
			var pickingUpdStatusRS = new PickingUpdStatusRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Picking Upd Status request process", LogLevel.Stats))
			{
				try
				{
					var ret = await _dalPicking.UpdateStatusAsync(pickingUpdStatusRQ.PickingId, pickingUpdStatusRQ.Status).ConfigureAwait(false);
					if (ret == 0)
					{
						pickingUpdStatusRS.Status = ResponseStatus.Error;
						pickingUpdStatusRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = "Error updating picking status." });
						Core.Log.Warning("Error updating picking status.");
						return pickingUpdStatusRS;
					}

					pickingUpdStatusRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					pickingUpdStatusRS.Status = ResponseStatus.Error;
					pickingUpdStatusRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingUpdStatusRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingUpdStatusRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Pickings Upd Device
		/// </summary>
		public async Task<PickingUpdDeviceRS> PickingUpdDeviceAsync(PickingUpdDeviceRQ pickingUpdDeviceRQ)
		{
			var pickingUpdDeviceRS = new PickingUpdDeviceRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Pickings Upd Device request process", LogLevel.Stats))
			{
				try
				{
					#region Upd Device Picking
					var ret = await _dalPicking.UpdateDeviceAsync(pickingUpdDeviceRQ.PickingId, pickingUpdDeviceRQ.Device).ConfigureAwait(false);

					if (ret == 0)
					{
						Core.Log.Verbose($"The device of inventpry {pickingUpdDeviceRQ.PickingId} has not been changed.");
						pickingUpdDeviceRS.Status = ResponseStatus.Error;
						pickingUpdDeviceRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"The device of picking {pickingUpdDeviceRQ.PickingId} has not been changed." });
						pickingUpdDeviceRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					}
					else
						pickingUpdDeviceRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
					#endregion

				}
				catch (Exception ex)
				{
					pickingUpdDeviceRS.Status = ResponseStatus.Error;
					pickingUpdDeviceRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingUpdDeviceRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingUpdDeviceRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Picking Del
		/// </summary>
		public async Task<PickingDelRS> PickingDelAsync(PickingDelRQ pickingDelRQ)
		{
			var pickingDelRS = new PickingDelRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Picking Del request process", LogLevel.Stats))
			{
				try
				{
					var ret = await _dalPicking.DeleteAsync(pickingDelRQ.PickingId).ConfigureAwait(false);
					if (ret == 0)
					{
						pickingDelRS.Status = ResponseStatus.Error;
						pickingDelRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = "Error deleting picking." });
						Core.Log.Warning("Error deleting picking.");
						return pickingDelRS;
					}

					pickingDelRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					pickingDelRS.Status = ResponseStatus.Error;
					pickingDelRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingDelRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingDelRS;
		}

		///// <inheritdoc />
		///// <summary>
		///// Picking Close
		///// </summary>
		//public async Task<PickingCloseRS> PickingCloseAsync(PickingCloseRQ pickingCloseRQ)
		//{
		//	var pickingCloseRS = new PickingCloseRS
		//	{
		//		Status = ResponseStatus.Success,
		//		ResponseTime = 0,
		//		Messages = new List<Message>()
		//	};

		//	using (var watch = Watch.Create("Picking Close request process", LogLevel.Stats))
		//	{
		//		try
		//		{
		//			var picking = await _dalPicking.GetByPickingIdAsync(pickingCloseRQ.PickingId).ConfigureAwait(false);
		//			if (picking == null)
		//			{
		//				pickingCloseRS.Status = ResponseStatus.Error;
		//				pickingCloseRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"picking {pickingCloseRQ.PickingId} does not exist." });
		//				Core.Log.Warning($"picking {pickingCloseRQ.PickingId} does not exist.");
		//				return pickingCloseRS;
		//			}

		//			foreach (var item in pickingCloseRQ.Items)
		//			{
		//				if (item.Origin == PickingOrigin.Movex)
		//				{
		//					if (item.Read != DateTime.MinValue)
		//					{
		//						var articulo = await _dalPickingItem.GetByPickingIdTicketAsync(pickingCloseRQ.PickingId, item.Ticket).ConfigureAwait(false);
		//						if (articulo != null)
		//						{
		//							articulo.Read = item.Read;
		//							await _dalPickingItem.UpdateAsync(articulo).ConfigureAwait(false);
		//						}
		//						else
		//						{
		//							pickingCloseRS.Status = ResponseStatus.Error;
		//							pickingCloseRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"Ticket {item.Ticket} for picking {pickingCloseRQ.PickingId} does not exist." });
		//							Core.Log.Warning($"Ticket {item.Ticket} for picking {pickingCloseRQ.PickingId} does not exist.");
		//							return pickingCloseRS;
		//						}
		//					}
		//				}
		//				else
		//				{
		//					var pickingItem = await _dalPickingItem.GetByPickingIdTicketAsync(picking.PickingId, item.Ticket).ConfigureAwait(false);
		//					if (pickingItem == null)
		//					{
		//						await _dalPickingItem.InsertAsync(new PickingItem
		//						{
		//							Picking = picking,
		//							Ticket = item.Ticket,
		//							Origin = item.Origin,
		//							Articulo = item.Articulo,
		//							ArticuloDescripcion = item.ArticuloDescripcion,
		//							Medida = item.Medida,
		//							AleacionI = item.AleacionI,
		//							AleacionE = item.AleacionE,
		//							Kilos = item.Kilos,
		//							Colada = item.Colada,
		//							Pedido = item.Pedido,
		//							Linea = item.Linea,
		//							Fecha = item.Fecha,
		//							Cliente = item.Cliente,
		//							ClienteNombre = item.ClienteNombre,
		//							ClienteFinal = item.ClienteFinal,
		//							ClienteFinalNombre = item.ClienteFinalNombre,
		//							Read = item.Read
		//						}).ConfigureAwait(false);
		//					}
		//				}
		//			}

		//			picking.ClosedDate = DateTime.Now;
		//			picking.Status = PickingStatus.Completed;
		//			await _dalPicking.UpdateAsync(picking).ConfigureAwait(false);

		//			pickingCloseRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
		//		}
		//		catch (Exception ex)
		//		{
		//			pickingCloseRS.Status = ResponseStatus.Error;
		//			pickingCloseRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
		//			Core.Log.Write(ex);
		//		}
		//		finally
		//		{
		//			pickingCloseRS.ResponseTime = watch.GlobalElapsedMilliseconds;
		//			watch.Tap("Response Time");
		//		}
		//	}

		//	return pickingCloseRS;
		//}

		///// <inheritdoc />
		///// <summary>
		///// Picking Get Ticket
		///// </summary>
		//public async Task<PickingGetTicketRS> PickingGetTicketAsync(PickingGetTicketRQ pickingGetTicketRQ)
		//{
		//	var pickingGetTicketRS = new PickingGetTicketRS
		//	{
		//		Status = ResponseStatus.Success,
		//		ResponseTime = 0,
		//		Messages = new List<Message>()
		//	};

		//	using (var watch = Watch.Create("Picking Ticket request process", LogLevel.Stats))
		//	{
		//		try
		//		{
		//			var ticket = _dalSTOCK.GetByConoWhloBano(1M, pickingGetTicketRQ.Warehouse, pickingGetTicketRQ.Ticket);
		//			if (ticket == null)
		//			{
		//				pickingGetTicketRS.Status = ResponseStatus.Error;
		//				pickingGetTicketRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"Ticket {pickingGetTicketRQ.Ticket} for warehouse {pickingGetTicketRQ.Warehouse} does not exist." });
		//				Core.Log.Warning($"Ticket {pickingGetTicketRQ.Ticket} for warehouse {pickingGetTicketRQ.Warehouse} does not exist.");
		//				return pickingGetTicketRS;
		//			}

		//			var fecha = ticket.FECHA.ToString();
		//			pickingGetTicketRS.Ticket = ticket.TICKET;
		//			pickingGetTicketRS.Ticket = ticket.TICKET;
		//			pickingGetTicketRS.Articulo = ticket.ARTICULO;
		//			pickingGetTicketRS.ArticuloDescripcion = ticket.DES_ARTICULO;
		//			pickingGetTicketRS.Medida = ticket.MEDIDA;
		//			pickingGetTicketRS.AleacionI = ticket.ALEACION_I;
		//			pickingGetTicketRS.AleacionE = ticket.ALEACION_I;
		//			pickingGetTicketRS.Kilos = ticket.KILOS;
		//			pickingGetTicketRS.Colada = ticket.COLADA;
		//			pickingGetTicketRS.Pedido = ticket.PEDIDO;
		//			pickingGetTicketRS.Linea = decimal.ToInt32(ticket.LINEA);
		//			pickingGetTicketRS.Fecha = DateTime.Parse($"{fecha.Substring(6, 2)}/{fecha.Substring(4, 2)}/{fecha.Substring(0, 4)}");
		//			pickingGetTicketRS.Cliente = ticket.CLIENTE;
		//			pickingGetTicketRS.ClienteNombre = ticket.CLIENTE_NOMBRE;
		//			pickingGetTicketRS.ClienteFinal = ticket.CLIENTE_FINAL;
		//			pickingGetTicketRS.ClienteFinalNombre = ticket.CLIENTE_FINAL_NOMBRE;

		//			pickingGetTicketRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
		//		}
		//		catch (Exception ex)
		//		{
		//			pickingGetTicketRS.Status = ResponseStatus.Error;
		//			pickingGetTicketRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
		//			Core.Log.Write(ex);
		//		}
		//		finally
		//		{
		//			pickingGetTicketRS.ResponseTime = watch.GlobalElapsedMilliseconds;
		//			watch.Tap("Response Time");
		//		}
		//	}

		//	return pickingGetTicketRS;
		//}
		#endregion

		#region Customer
		/// <inheritdoc />
		/// <summary>
		/// Picking Customer Del
		/// </summary>
		public async Task<PickingCustomerDelRS> PickingCustomerDelAsync(PickingCustomerDelRQ pickingCustomerDelRQ)
		{
			var pickingCustomerDelRS = new PickingCustomerDelRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Picking Customer Del request process", LogLevel.Stats))
			{
				try
				{
					var ret = await _dalPickingItem.DeleteByCustomerIndexAsync(pickingCustomerDelRQ.PickingId, pickingCustomerDelRQ.Division, pickingCustomerDelRQ.Cliente, decimal.ToInt32(pickingCustomerDelRQ.Index), decimal.ToInt32(pickingCustomerDelRQ.Suffix)).ConfigureAwait(false);
					if (ret == 0)
					{
						pickingCustomerDelRS.Status = ResponseStatus.Error;
						pickingCustomerDelRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = "Error deleting picking customer." });
						Core.Log.Warning("Error deleting picking customer.");
						return pickingCustomerDelRS;
					}

					pickingCustomerDelRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					pickingCustomerDelRS.Status = ResponseStatus.Error;
					pickingCustomerDelRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingCustomerDelRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingCustomerDelRS;
		}
		#endregion

		#region Orders
		/// <inheritdoc />
		/// <summary>
		/// Orders Get By Cono Whlo
		/// </summary>
		public async Task<OrderGetByConoWhloRS> OrdersGetByConoWhloAsync(OrderGetByConoWhloRQ orderGetByConoWhloRQ)
		{
			var orderGetByConoWhloRS = new OrderGetByConoWhloRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Clientes = new List<Customer>()
			};

			using (var watch = Watch.Create("Orders Get By Cono Whlo request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields
					Customer customer = null;
					var key1 = string.Empty;

					foreach (var ord in _dalPICKING.GetByConoWhlo(1M, orderGetByConoWhloRQ.Whlo))
					{
						var ticket = await _dalPickingItem.GetByPickingIdTicketAsync(orderGetByConoWhloRQ.PickingId, ord.BANO).ConfigureAwait(false);
						if (ticket == null)
						{
							if (key1 != $"{ord.CONO}|{ord.DIVI}|{ord.CUNO}|{ord.RIDI}|{ord.PLSX}")
							{
								key1 = $"{ord.CONO}|{ord.DIVI}|{ord.CUNO}|{ord.RIDI}|{ord.PLSX}";
								customer = new Customer
								{
									Division = ord.DIVI,
									Cliente = ord.CUNO,
									Nombre = ord.CUNM,
									Index = ord.RIDI,
									Suffix = ord.PLSX,
									Pedidos = new List<Order>()
								};
								orderGetByConoWhloRS.Clientes.Add(customer);
							}

							customer.Pedidos.Add(new Order
							{
								Pedido = ord.ORNO,
								Linea = Convert.ToInt32(ord.PONR),
								Articulo = ord.ITNO,
								ArticuloDescripcion = ord.FUDS,
								Medida = ord.MEDI,
								Almacen = ord.WHLO,
								Ubicacion = ord.WHSL,
								Ticket = ord.BANO,
								Colada = ord.COLA,
								Kilos = ord.ALQT
							});
						}
					}
					#endregion

					orderGetByConoWhloRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					orderGetByConoWhloRS.Status = ResponseStatus.Error;
					orderGetByConoWhloRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					orderGetByConoWhloRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return orderGetByConoWhloRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Orders Add
		/// </summary>
		public async Task<OrderAddRS> OrderAddAsync(OrderAddRQ orderAddRQ)
		{
			var orderAddRS = new OrderAddRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Orders Add request process", LogLevel.Stats))
			{
				try
				{
					foreach (var cliente in orderAddRQ.Clientes)
					{
						foreach (var pedido in cliente.Pedidos)
						{
							await _dalPickingItem.InsertAsync(new Data.Entities.PKG.Picking2Item
							{
								Picking = new Data.Entities.PKG.Picking { PickingId = orderAddRQ.PickingId },
								Ticket = pedido.Ticket,
								Division = cliente.Division,
								Cliente = cliente.Cliente,
								ClienteNombre = cliente.Nombre,
								Index = decimal.ToInt32(cliente.Index),
								Suffix = decimal.ToInt32(cliente.Suffix),
								Pedido = pedido.Pedido,
								Linea = pedido.Linea,
								Articulo = pedido.Articulo,
								ArticuloDescripcion = pedido.ArticuloDescripcion,
								Medida = pedido.Medida,
								Almacen = pedido.Almacen,
								Ubicacion = pedido.Ubicacion,
								Colada = pedido.Colada,
								Kilos = pedido.Kilos
							}).ConfigureAwait(false);


							var requirementRetrieveRS = await _requirements.RequirementRetrieveAsync(new Models.Requirements.RequirementRetrieveRQ
							{
								Customer = Convert.ToInt32(cliente.Cliente),
								Item = pedido.Articulo,
								Transport = "Transporte normal",
								Order = pedido.Pedido
							}).ConfigureAwait(false);
							if (requirementRetrieveRS.Requirements == null || requirementRetrieveRS.Requirements.Count == 0)
							{
								requirementRetrieveRS = await _requirements.RequirementRetrieveAsync(new Models.Requirements.RequirementRetrieveRQ
								{
									Customer = Convert.ToInt32(cliente.Cliente),
									Item = pedido.Articulo,
									Transport = "Transporte normal",
									Order = String.Empty
								}).ConfigureAwait(false);
							}

							if (requirementRetrieveRS.Requirements != null && requirementRetrieveRS.Requirements.Count > 0)
							{
								foreach (var item in requirementRetrieveRS.Requirements)
								{
									var values = string.Empty;

									foreach (var val in item.Values)
									{
										string value1;
										string value2;

										if (string.IsNullOrEmpty(values))
										{
											switch (item.Extension.Type)
											{
												case RequirementsExtensionType.List:
													var listValue = item.ListValues.FirstOrDefault(i => i.ValueId == new Guid(val.Value1));
													if (listValue != null)
														values = listValue.Reference;
													break;
												case RequirementsExtensionType.String:
												case RequirementsExtensionType.Integer:
												case RequirementsExtensionType.Decimal:
													values = FormatValue(item.Extension.Type, item.Extension.DecimalPlaces, val.Value1);
													break;
												case RequirementsExtensionType.IntegerRange:
												case RequirementsExtensionType.DecimalRange:
													value1 = FormatValue(item.Extension.Type, item.Extension.DecimalPlaces, val.Value1);
													value2 = FormatValue(item.Extension.Type, item.Extension.DecimalPlaces, val.Value2);
													values = value1 + " - " + value2;
													break;
											}
										}
										else
										{
											switch (item.Extension.Type)
											{
												case RequirementsExtensionType.List:
													var listValue = item.ListValues.FirstOrDefault(i => i.ValueId == new Guid(val.Value1));
													if (listValue != null)
														values += ", " + listValue.Reference;
													break;
												case RequirementsExtensionType.String:
												case RequirementsExtensionType.Integer:
												case RequirementsExtensionType.Decimal:
													values += ", " + FormatValue(item.Extension.Type, item.Extension.DecimalPlaces, val.Value1);
													break;
												case RequirementsExtensionType.IntegerRange:
													value1 = FormatValue(item.Extension.Type, item.Extension.DecimalPlaces, val.Value1);
													value2 = FormatValue(item.Extension.Type, item.Extension.DecimalPlaces, val.Value2);
													values += ", " + value1 + "-" + value2;
													break;
											}
										}
									}

									await _dalPickingItemRequirement.InsertAsync(new Picking2ItemRequirement
									{
										Picking = new Data.Entities.PKG.Picking { PickingId = orderAddRQ.PickingId },
										Ticket = pedido.Ticket,
										Requirement = item.Extension.Name,
										Value = values
									}).ConfigureAwait(false);
								}
							}
						}
					}

					orderAddRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					orderAddRS.Status = ResponseStatus.Error;
					orderAddRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					orderAddRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return orderAddRS;
		}

		private string FormatValue(RequirementsExtensionType type, int decimalPlaces, string value)
		{
			switch (type)
			{
				case RequirementsExtensionType.String:
					return value;
				case RequirementsExtensionType.Integer:
					return Convert.ToInt32(value).ToString("###,###,##0");
				case RequirementsExtensionType.IntegerRange:
					return Convert.ToInt32(value).ToString("###,###,##0");
				case RequirementsExtensionType.Decimal:
				case RequirementsExtensionType.DecimalRange:
					switch (decimalPlaces)
					{
						case 0:
							return Convert.ToDecimal(value).ToString("###,###,##0");
						case 1:
							return Convert.ToDecimal(value).ToString("###,###,##0.0");
						case 2:
							return Convert.ToDecimal(value).ToString("###,###,##0.00");
						case 3:
							return Convert.ToDecimal(value).ToString("###,###,##0.000");
						case 4:
							return Convert.ToDecimal(value).ToString("###,###,##0.0000");
						case 5:
							return Convert.ToDecimal(value).ToString("###,###,##0.00000");
						case 6:
							return Convert.ToDecimal(value).ToString("###,###,##0.000000");
					}
					return value;
			}
			return value;
		}

		#endregion
	}
}
