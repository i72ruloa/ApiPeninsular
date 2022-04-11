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
using Agsw.Peninsular.Models.Zebra.Pickings;
// ReSharper disable UnusedMember.Global

namespace Agsw.Peninsular.Business.Zebra
{
	/// <inheritdoc />
	/// <summary>
	/// Business Pickings
	/// </summary>
	public class Pickings
	{
		#region Field
		private readonly IDalZebraPicking _dalZebraPicking = Core.Injector.New<IDalZebraPicking>();
		#endregion

		#region Pickings

		/// <inheritdoc />
		/// <summary>
		/// Pickings
		/// </summary>
		public async Task<PickingGetByDateRS> PickingsAsync(PickingGetByDateRQ pickingGetByDateRQ)
		{
			var pickingGetByDateRS = new PickingGetByDateRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Pickings = new List<Picking>()
			};

			using (var watch = Watch.Create("Pickings request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields
					foreach (var picking in await _dalZebraPicking.GetByDateAsync(pickingGetByDateRQ.Date).ConfigureAwait(false))
					{
						pickingGetByDateRS.Pickings.Add(new Picking
						{
							Id = picking.Id,
							Id_Entry = picking.Id_Entry,
							Timestamp = picking.Timestamp,
							User = picking.User,
							Status = picking.Status,
							Id_Company = picking.Id_Company,
							Id_Transporter = picking.Id_Transporter,
							Name_Transporter = picking.Name_Transporter,
							Code = picking.Code,
							Code_Number = picking.Code_Number,
							Plate_1 = picking.Plate_1,
							Plate_2 = picking.Plate_2,
							Nif = picking.Nif,
							Weight = picking.Weight,
							Comment = picking.Comment
						});
					}
					#endregion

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

		#endregion
	}
}
