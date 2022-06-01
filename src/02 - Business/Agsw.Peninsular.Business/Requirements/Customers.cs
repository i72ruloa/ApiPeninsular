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
using Agsw.Peninsular.Data.Interfaces.REQ;
using Agsw.Peninsular.Models.Requirements;
// ReSharper disable UnusedMember.Global

namespace Agsw.Peninsular.Business.Requirements
{
	/// <inheritdoc />
	/// <summary>
	/// Business Customers
	/// </summary>
	public class Customers
	{
		#region Field
		private readonly IDalCustomer _dalCustomer = Core.Injector.New<IDalCustomer>();
		#endregion

		#region Customers
		/// <inheritdoc />
		/// <summary>
		/// Customer Get All
		/// </summary>
		public async Task<CustomerGetAllRS> CustomerGetAllAsync(CustomerGetAllRQ customerGetAllRQ)
		{
			var customerGetAllRS = new CustomerGetAllRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Customers = new List<Customer>()
			};

			using (var watch = Watch.Create("Customer Get All request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields
					foreach (var customer in await _dalCustomer.GetAllAsync().ConfigureAwait(false))
					{
						customerGetAllRS.Customers.Add(new Customer
						{
							MovexId = customer.MovexId,
							Name = customer.Name,
							Country = customer.Country,
							Nif = customer.Nif,
							Status = customer.Status
						});
					}
					#endregion

					customerGetAllRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					customerGetAllRS.Status = ResponseStatus.Error;
					customerGetAllRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					customerGetAllRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return customerGetAllRS;
		}
		#endregion
	}
}
