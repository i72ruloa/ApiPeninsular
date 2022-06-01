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
	/// Business Items
	/// </summary>
	public class Items
	{
		#region Field
		private readonly IDalItem _dalItem = Core.Injector.New<IDalItem>();
		#endregion

		#region Items
		/// <inheritdoc />
		/// <summary>
		/// Item Get All
		/// </summary>
		public async Task<ItemGetAllRS> ItemGetAllAsync(ItemGetAllRQ itemGetAllRQ)
		{
			var itemGetAllRS = new ItemGetAllRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Items = new List<Item>()
			};

			using (var watch = Watch.Create("Item Get All request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields
					foreach (var item in await _dalItem.GetAllAsync().ConfigureAwait(false))
					{
						itemGetAllRS.Items.Add(new Item
						{
							Articulo = item.Articulo,
							Nombre = item.Nombre,
							Descripcion = item.Descripcion,
							Tipo = item.Tipo,
							Forma = item.Forma,
							Norma = item.Norma,
							Dimension = item.Dimension,
							AleacionInterna = item.AleacionInterna,
							Aleacion = item.Aleacion,
							Largo = item.Largo,
							Decapado = item.Decapado,
							Revenido = item.Revenido,
							Terminacion = item.Terminacion,
							Familia = item.Familia
						});
					}
					#endregion

					itemGetAllRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					itemGetAllRS.Status = ResponseStatus.Error;
					itemGetAllRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					itemGetAllRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return itemGetAllRS;
		}
		#endregion
	}
}
