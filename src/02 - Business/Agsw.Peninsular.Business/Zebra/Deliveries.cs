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
		/// Enties
		/// </summary>
		public async Task<DeliveryGetByConoRS> DeliveriesGetByConoAsync(DeliveryGetByConoRQ deliveryGetByConoRQ)
		{
			var deliveryGetByConoRS = new DeliveryGetByConoRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Divisions = new List<Division>()
			};

			using (var watch = Watch.Create("Deliveries request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields
					Division division = null;
					Customer customer = null;
					Delivery delivery = null;
					DeliveryLine deliveryLine = null;

					var divisionOld = string.Empty;
					var CustomerOld = string.Empty;
					var deliveryOld = string.Empty;
					var deliveryLineOld = string.Empty;

					foreach (var tk in _dalTICKET.GetByCono(deliveryGetByConoRQ.Cono))
					{
						if (divisionOld != tk.DIVI)
						{
							division = new Division
							{
								Divi = tk.DIVI,
								Conm = tk.CONM,
								Customers = new List<Customer>()
							};
							deliveryGetByConoRS.Divisions.Add(division);
							divisionOld = tk.DIVI;
						}

						if (CustomerOld != tk.CUNO)
						{
							customer = new Customer
							{
								Cuno = tk.CUNO,
								Cunm = tk.CUNM,
								Deliveries = new List<Delivery>()
							};
							division.Customers.Add(customer);
							CustomerOld = tk.CUNO;
						}

						if (deliveryOld != $"{tk.ORNO}|{tk.DLIX}")
						{
							delivery = new Delivery
							{
								Orno = tk.ORNO,
								Dlix = tk.DLIX,
								DeliveryLines = new List<DeliveryLine>()
							};
							customer.Deliveries.Add(delivery);
							deliveryOld = $"{tk.ORNO}|{tk.DLIX}";
						}

						if (deliveryLineOld != $"{tk.ORNO}|{tk.DLIX}|{tk.PONR}")
						{
							deliveryLine = new DeliveryLine
							{
								Ponr = tk.PONR,
								Itno = tk.ITNO,
								Tickets = new List<Ticket>()
							};
							delivery.DeliveryLines.Add(deliveryLine);
							deliveryLineOld = $"{tk.ORNO}|{tk.DLIX}|{tk.PONR}";
						}

						deliveryLine.Tickets.Add(new Ticket
						{
							Bano = tk.BANO,
							Bref = tk.BREF,
							Trqt = tk.TRQT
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

		#endregion
	}
}
