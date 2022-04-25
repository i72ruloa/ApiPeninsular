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
using Agsw.Peninsular.Models.Zebra.Entries;
// ReSharper disable UnusedMember.Global

namespace Agsw.Peninsular.Business.Zebra
{
	/// <inheritdoc />
	/// <summary>
	/// Business Entries
	/// </summary>
	public class Entries
	{
		#region Field
		private readonly IDalZebraEntry _dalZebraEntry = Core.Injector.New<IDalZebraEntry>();
		#endregion

		#region Entries

		/// <inheritdoc />
		/// <summary>
		/// Entries
		/// </summary>
		public async Task<EntryGetAllRS> EntriesGetAllAsync(EntryGetAllRQ entryGetAllRQ)
		{
			var entryGetAllRS = new EntryGetAllRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Entries = new List<Entry>()
			};

			using (var watch = Watch.Create("Entries request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields
					foreach (var entry in await _dalZebraEntry.GetAllAsync().ConfigureAwait(false))
					{
						entryGetAllRS.Entries.Add(new Entry
						{
							Id_Entry = entry.Id_Entry,
							Id_Company = entry.Id_Company,
							Id_Transporter = entry.Id_Transporter,
							Name_Transporter = entry.Name_Transporter,
							Code = entry.Code,
							Code_Number = entry.Code_Number,
							Plate_1 = entry.Plate_1,
							Plate_2 = entry.Plate_2,
							Nif = entry.Nif,
							Status = entry.Status,
							Weight = entry.Weight,
							Comment = entry.Comment
						});
					}
					#endregion

					entryGetAllRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					entryGetAllRS.Status = ResponseStatus.Error;
					entryGetAllRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					entryGetAllRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return entryGetAllRS;
		}

		#endregion
	}
}
