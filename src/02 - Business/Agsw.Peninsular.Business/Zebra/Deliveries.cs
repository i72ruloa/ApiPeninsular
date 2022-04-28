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
		private readonly IDalZebraItem _dalZebraItem = Core.Injector.New<IDalZebraItem>();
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
					var key = string.Empty;
					var exist = false;
					foreach (var dl in _dalTICKET.GetByCono(deliveryGetByConoRQ.Cono))
					{
						if (key != $"{dl.CONO}|{dl.DIVI}|{dl.CUNO}|{dl.ORNO}|{dl.DLIX}")
						{
							var zebraPickingDelivery = await _dalZebraPickingDelivery.GetByDeliveryAsync(Convert.ToInt32(dl.CONO), dl.DIVI, Convert.ToInt32(dl.CUNO), dl.ORNO, Convert.ToInt32(dl.DLIX)).ConfigureAwait(false);
							if (zebraPickingDelivery == null)
								exist = false;
							else
								exist = true;

							key = $"{dl.CONO}|{dl.DIVI}|{dl.CUNO}|{dl.ORNO}|{dl.DLIX}";
						}

						if (!exist)
						{
							deliveryGetByConoRS.Deliveries.Add(new Delivery
							{
								Cono = Convert.ToInt32(dl.CONO),
								Divi = dl.DIVI,
								Cuno = Convert.ToInt32(dl.CUNO),
								Cunm = dl.CUNM,
								Orno = dl.ORNO,
								Dlix = Convert.ToInt32(dl.DLIX),
								Ponr = Convert.ToInt32(dl.PONR),
								Itno = dl.ITNO,
								Fuds = dl.FUDS,
								Whlo = dl.WHLO,
								Whsl = dl.WHSL,
								Bano = dl.BANO,
								Bref = dl.BREF,
								Trqt = dl.TRQT
							});
						}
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
		/// Deliveries Get By Picking
		/// </summary>
		public async Task<DeliveryGetByPickingRS> DeliveriesGetByPickingAsync(DeliveryGetByPickingRQ deliveryGetByPickingRQ)
		{
			var deliveryGetByPickingRS = new DeliveryGetByPickingRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Deliveries = new List<Delivery>()
			};

			using (var watch = Watch.Create("Deliveries Get By Picking request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields

					foreach (var dl in await _dalZebraPickingDelivery.GetByIdPickingAsync(deliveryGetByPickingRQ.Id_Picking).ConfigureAwait(false))
					{
						deliveryGetByPickingRS.Deliveries.Add(new Delivery
						{
							Cono = dl.Cono,
							Divi = dl.Divi,
							Cuno = dl.Cuno,
							Cunm = dl.Cunm,
							Orno = dl.Orno,
							Dlix = dl.Dlix,
							Ponr = dl.Ponr,
							Itno = dl.Itno,
							Fuds = dl.Fuds,
							Whlo = dl.Whlo,
							Whsl = dl.Whsl,
							Bano = dl.Bano,
							Bref = dl.Bref,
							Trqt = dl.Trqt,
							ReportTimestamp = dl.ReportTimestamp,
							ReportWeight = dl.ReportWeight
						});
					}
					#endregion

					deliveryGetByPickingRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					deliveryGetByPickingRS.Status = ResponseStatus.Error;
					deliveryGetByPickingRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					deliveryGetByPickingRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return deliveryGetByPickingRS;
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
					var items = new HashSet<string>();
					foreach (var delivery in deliveryGetByConoRQ.Deliveries)
					{
						if (!items.Contains(delivery.Itno))
						{
							var item = await _dalZebraItem.GetByItnoAsync(delivery.Itno).ConfigureAwait(false);
							if (item != null)
							{
								item.Fuds = delivery.Fuds;
								await _dalZebraItem.UpdateAsync(item).ConfigureAwait(false);
							}
							else
							{
								item = new RawMaterials.Data.Entities.ZebraItem
								{
									Itno = delivery.Itno,
									Fuds = delivery.Fuds
								};
								await _dalZebraItem.InsertAsync(item).ConfigureAwait(false);
							}
							items.Add(delivery.Itno);
						}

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
							Trqt = delivery.Trqt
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

		/// <inheritdoc />
		/// <summary>
		/// Deliveries By Picking Delivery
		/// </summary>
		public async Task<DeliveryDelByPickingDeliveryRS> DeliveriesDelByPickingDeliveryAsync(DeliveryDelByPickingDeliveryRQ deliveryDelByPickingDeliveryRQ)
		{
			var deliveryDelByPickingDeliveryRS = new DeliveryDelByPickingDeliveryRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Deliveries Del By Picking Delivery request process", LogLevel.Stats))
			{
				try
				{
					var ret = await _dalZebraPickingDelivery.DeleteByPickingDeliveryAsync(deliveryDelByPickingDeliveryRQ.Id_Picking, deliveryDelByPickingDeliveryRQ.Cono, deliveryDelByPickingDeliveryRQ.Divi, deliveryDelByPickingDeliveryRQ.Cuno, deliveryDelByPickingDeliveryRQ.Orno, deliveryDelByPickingDeliveryRQ.Dlix).ConfigureAwait(false);
					if (ret == 0)
						deliveryDelByPickingDeliveryRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "No records have been deleted" });
					else
						deliveryDelByPickingDeliveryRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					deliveryDelByPickingDeliveryRS.Status = ResponseStatus.Error;
					deliveryDelByPickingDeliveryRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					deliveryDelByPickingDeliveryRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return deliveryDelByPickingDeliveryRS;
		}
		#endregion
	}
}
