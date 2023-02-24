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
using Agsw.Peninsular.Models.Masters;
using Agsw.Peninsular.Models.Inventories;
using Agsw.Peninsular.Data.Movex.Interfaces;
using Agsw.Peninsular.Data.Movex.Db2;
using Agsw.Peninsular.Models.Utils;
using Agsw.Peninsular.Data.Entities.REQ;
using Agsw.Peninsular.Data.Movex.Entities;
// ReSharper disable UnusedMember.Global

namespace Agsw.Peninsular.Business.Masters
{
	/// <inheritdoc />
	/// <summary>
	/// Business Warehouses
	/// </summary>
	public class Masters
	{
		private IDalMITWHL _dalMITWHL;
		private IDalTICKET _dalTICKET;
		private IDalSTOCK _dalSTOCK;

		/// <summary>
		/// Warehouses
		/// </summary>
		public Masters()
		{
			_dalMITWHL = new DalMITWHL();
			_dalTICKET = new DalTICKET();
			_dalSTOCK= new DalSTOCK();
		}

		#region Warehouses
		/// <inheritdoc />
		/// <summary>
		/// Warehouse Get All
		/// </summary>
		public WarehouseGetAllRS WarehouseGetAllAsync(WarehouseGetAllRQ warehouseGetAllRQ)
		{
			var warehouseGetAllRS = new WarehouseGetAllRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Warehouses = new List<Warehouse>()
			};

			using (var watch = Watch.Create("Warehouse Get All request process", LogLevel.Stats))
			{
				try
				{
					foreach (var warehouse in _dalMITWHL.GetByCono(1M))
					{
						warehouseGetAllRS.Warehouses.Add(new Warehouse
						{
							Reference = warehouse.MWWHLO,
							Name = warehouse.MWWHNM
						});
					}

					warehouseGetAllRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					warehouseGetAllRS.Status = ResponseStatus.Error;
					warehouseGetAllRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					warehouseGetAllRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return warehouseGetAllRS;
		}
		//public ListItemRS TicketGetAllAsync(ListItemRQ ticketGetAllRQ)
		//{
		//	var listItemRS = new ListItemRS
		//	{
		//		Status = ResponseStatus.Success,
		//		ResponseTime = 0,
		//		Messages = new List<Message>(),
		//		Tickets = new List<TICKET>()
		//	};

		//	using (var watch = Watch.Create("Warehouse Get All request process", LogLevel.Stats))
		//	{
		//		try
		//		{
		//			foreach (var tickets in _dalTICKET.GetByCono(1M))
		//			{
		//				listItemRS.Tickets.Add(new TICKET
		//				{
		//					Ticket = tickets.BANO,
		//					Articulo = tickets.ITNO
		//				});
		//			}

		//			listItemRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
		//		}
		//		catch (Exception ex)
		//		{
		//			listItemRS.Status = ResponseStatus.Error;
		//			listItemRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
		//			Core.Log.Write(ex);
		//		}
		//		finally
		//		{
		//			listItemRS.ResponseTime = watch.GlobalElapsedMilliseconds;
		//			watch.Tap("Response Time");
		//		}
		//	}

		//	return listItemRS;
		//}

		/// <inheritdoc />
		/// <summary>
		/// Inventory Get Ticket
		/// </summary>
		public ListItemRS InventoryGetTicket(ListItemRQ inventoryGetTicketRQ)
		{
			var ListItemRS = new ListItemRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Tickets = new List<STOCK>()
			};

			using (var watch = Watch.Create("Inventory Ticket request process", LogLevel.Stats))
			{
				try
				{
					foreach (var ticket in _dalSTOCK.GetByConoWhlo(900, "PDL"))
					{
						ListItemRS.Tickets.Add(new STOCK
						{
							TICKET = ticket.TICKET,
							ALEACION_E = ticket.ALEACION_E,
							ARTICULO = ticket.ARTICULO,
							DES_ARTICULO= ticket.DES_ARTICULO,
							KILOS= ticket.KILOS
						});
					}

					ListItemRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					ListItemRS.Status = ResponseStatus.Error;
					ListItemRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					ListItemRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return ListItemRS;
		}
		#endregion
	}
}
