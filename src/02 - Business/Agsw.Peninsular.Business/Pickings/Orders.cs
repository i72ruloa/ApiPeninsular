/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TWCore;
using TWCore.Diagnostics.Log;
using Agsw.Peninsular.Models.Enums;
using Agsw.Peninsular.Models;
using Agsw.RawMaterials.Data.Interfaces;
using Agsw.Peninsular.Data.Movex.Interfaces;
using Agsw.Peninsular.Data.Movex.Db2;
using Agsw.Peninsular.Models.Pickings.Orders;
// ReSharper disable UnusedMember.Global

namespace Agsw.Peninsular.Business.Pickings
{
	/// <inheritdoc />
	/// <summary>
	/// Business Orders
	/// </summary>
	public class Orders
	{
		private IDalPICKING _dalPICKING;

		#region Field
		private readonly IDalZebraItem _dalZebraItem = Core.Injector.New<IDalZebraItem>();
		private readonly IDalZebraPickingDelivery _dalZebraPickingDelivery = Core.Injector.New<IDalZebraPickingDelivery>();
		#endregion

		/// <summary>
		/// Orders
		/// </summary>
		public Orders()
		{
			_dalPICKING = new DalPICKING();
		}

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
					Picking picking = null;
					Order order = null;
					var key1 = string.Empty;
					var key2 = string.Empty;
					var key3 = string.Empty;

					foreach (var ord in _dalPICKING.GetByConoWhlo(orderGetByConoWhloRQ.Cono, orderGetByConoWhloRQ.Whlo))
					{
						if (key1 != $"{ord.CONO}|{ord.DIVI}|{ord.CUNO}")
						{
							key1 = $"{ord.CONO}|{ord.DIVI}|{ord.CUNO}";
							customer = new Customer
							{
								Cliente = ord.CUNO,
								Nombre = ord.CUNM,
								Pickings = new List<Picking>()
							};
							orderGetByConoWhloRS.Clientes.Add(customer);
						}

						if (key2 != $"{ord.CONO}|{ord.DIVI}|{ord.CUNO}|{ord.RIDI}|{ord.PLSX}")
						{
							key2 = $"{ord.CONO}|{ord.DIVI}|{ord.CUNO}|{ord.RIDI}|{ord.PLSX}";
							picking = new Picking
							{
								Index = ord.RIDI,
								Suffix = ord.PLSX,
								Pedidos = new List<Order>()
							};
							customer.Pickings.Add(picking);
						}

						if (key3 != $"{ord.CONO}|{ord.DIVI}|{ord.CUNO}|{ord.RIDI}|{ord.PLSX}|{ord.ORNO}")
						{
							key3 = $"{ord.CONO}|{ord.DIVI}|{ord.CUNO}|{ord.RIDI}|{ord.PLSX}|{ord.ORNO}";
							order = new Order
							{
								Pedido = ord.ORNO,
								Lineas = new List<OrderLine>()
							};
							picking.Pedidos.Add(order);
						}

						order.Lineas.Add(new OrderLine
						{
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

		#endregion
	}
}
