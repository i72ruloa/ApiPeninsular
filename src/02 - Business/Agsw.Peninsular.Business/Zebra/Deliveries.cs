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
using Agsw.Peninsular.Models.Zebra;
using Agsw.RawMaterials.Data.Interfaces;
using Agsw.Peninsular.Data.Movex.Interfaces;
using Agsw.Peninsular.Data.Movex.Db2;
using Agsw.Peninsular.Models.Zebra.Deliveries;
// ReSharper disable UnusedMember.Global

namespace Agsw.Peninsular.Business.Zebra
{
	/// <inheritdoc />
	/// <summary>
	/// Business Deliveries
	/// </summary>
	public class Deliveries
	{
		private IDalTICKET _dalTICKET;

		#region Field
		private readonly IDalZebraPickingDelivery _dalZebraPickingDelivery = Core.Injector.New<IDalZebraPickingDelivery>();
		#endregion


		/// <summary>
		/// BatchOrders
		/// </summary>
		public Deliveries()
		{
			_dalTICKET = new DalTICKET();
		}
		#region Deliveries

		/// <inheritdoc />
		/// <summary>
		/// Deliveries Get By Cono
		/// </summary>
		public async Task<DeliveryGetByConoRS> DeliveriesGetByConoAsync(DeliveryGetByConoRQ deliveryGetByConoRQ)
		{
			var deliveryGetByConoRS = new DeliveryGetByConoRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Deliveries = new List<Delivery>()
			};

			using (var watch = Watch.Create("Deliveries Get By Cono request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields

					foreach (var dl in _dalTICKET.GetByCono(deliveryGetByConoRQ.Cono))
					{
						deliveryGetByConoRS.Deliveries.Add(new Delivery
						{
							Cono = Convert.ToInt32(dl.CONO),
							Divi = dl.DIVI,
							Cuno = Convert.ToInt32(dl.CUNO),
							Orno = dl.ORNO,
							Dlix = Convert.ToInt32(dl.DLIX),
							Ponr = Convert.ToInt32(dl.PONR),
							Itno = dl.ITNO,
							Whlo = dl.WHLO,
							Whsl = dl.WHSL,
							Bano = dl.BANO,
							Bref = dl.BREF,
							Trqt = dl.TRQT
						});
					}
					#endregion

					deliveryGetByConoRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					deliveryGetByConoRS.Status = ResponseStatus.Error;
					deliveryGetByConoRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					deliveryGetByConoRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return deliveryGetByConoRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Deliveries Add
		/// </summary>
		public async Task<DeliveryAddRS> DeliveriesAddAsync(DeliveryAddRQ deliveryGetByConoRQ)
		{
			var deliveryAddRS = new DeliveryAddRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Deliveries Add request process", LogLevel.Stats))
			{
				try
				{
					foreach (var delivery in deliveryGetByConoRQ.Deliveries)
					{
						await _dalZebraPickingDelivery.InsertAsync(new RawMaterials.Data.Entities.ZebraPickingDelivery
						{
							Picking = new RawMaterials.Data.Entities.ZebraPicking { Id = deliveryGetByConoRQ.Id_Picking },
							Cono = delivery.Cono,
							Divi = delivery.Divi,
							Cuno = delivery.Cuno,
							Orno = delivery.Orno,
							Dlix = delivery.Dlix,
							Ponr = delivery.Ponr,
							Itno = delivery.Itno,
							Whlo = delivery.Whlo,
							Whsl = delivery.Whsl,
							Bano = delivery.Bano,
							Bref = delivery.Bref,
							Trqt = delivery.Trqt,
							Ticket = null
						}).ConfigureAwait(false);
					}

					deliveryAddRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					deliveryAddRS.Status = ResponseStatus.Error;
					deliveryAddRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					deliveryAddRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return deliveryAddRS;
		}
		#endregion
	}
}
