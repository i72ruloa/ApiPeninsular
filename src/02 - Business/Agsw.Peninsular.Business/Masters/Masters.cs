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
using Agsw.Peninsular.Data.Movex.Interfaces;
using Agsw.Peninsular.Data.Movex.Db2;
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

		/// <summary>
		/// Warehouses
		/// </summary>
		public Masters()
		{
			_dalMITWHL = new DalMITWHL();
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

		#endregion
	}
}
