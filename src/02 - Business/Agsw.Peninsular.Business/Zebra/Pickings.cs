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
using System.IO;
using System.Linq;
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
		private readonly ZebraSettings Settings = Core.GetSettings<ZebraSettings>();

		private readonly IDalZebraPicking _dalZebraPicking = Core.Injector.New<IDalZebraPicking>();
		private readonly IDalZebraPickingDelivery _dalZebraPickingDelivery = Core.Injector.New<IDalZebraPickingDelivery>();
		#endregion

		#region Pickings

		/// <inheritdoc />
		/// <summary>
		/// Pickings Get By Date
		/// </summary>
		public async Task<PickingGetByDateRS> PickingsGetByDateAsync(PickingGetByDateRQ pickingGetByDateRQ)
		{
			var pickingGetByDateRS = new PickingGetByDateRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Pickings = new List<Picking>()
			};

			using (var watch = Watch.Create("Pickings Get By Date request process", LogLevel.Stats))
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
							Device = picking.Device,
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

		/// <inheritdoc />
		/// <summary>
		/// Pickings Get By Date Range
		/// </summary>
		public async Task<PickingGetByDateRangeRS> PickingsGetByDateRangeAsync(PickingGetByDateRangeRQ pickingGetByDateRangeRQ)
		{
			var pickingGetByDateRangeRS = new PickingGetByDateRangeRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Pickings = new List<Picking>()
			};

			using (var watch = Watch.Create("Pickings Get By Date Range request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields
					foreach (var picking in await _dalZebraPicking.GetByDateRangeAsync(pickingGetByDateRangeRQ.DateFrom, pickingGetByDateRangeRQ.DateTo).ConfigureAwait(false))
					{
						pickingGetByDateRangeRS.Pickings.Add(new Picking
						{
							Id = picking.Id,
							Id_Entry = picking.Id_Entry,
							Timestamp = picking.Timestamp,
							Device = picking.Device,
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

					pickingGetByDateRangeRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					pickingGetByDateRangeRS.Status = ResponseStatus.Error;
					pickingGetByDateRangeRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingGetByDateRangeRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingGetByDateRangeRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Pickings Get Available
		/// </summary>
		public async Task<PickingGetAvailableRS> PickingsGetAvailableAsync(PickingGetAvailableRQ pickingGetAvailableRQ)
		{
			var pickingGetAvailableRS = new PickingGetAvailableRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Pickings = new List<Picking>()
			};

			using (var watch = Watch.Create("Pickings Available Date request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields
					foreach (var picking in await _dalZebraPicking.GetAvailableAsync().ConfigureAwait(false))
					{
						pickingGetAvailableRS.Pickings.Add(new Picking
						{
							Id = picking.Id,
							Id_Entry = picking.Id_Entry,
							Timestamp = picking.Timestamp,
							Device = picking.Device,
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

					pickingGetAvailableRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					pickingGetAvailableRS.Status = ResponseStatus.Error;
					pickingGetAvailableRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingGetAvailableRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingGetAvailableRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Pickings Get Pictures
		/// </summary>
		public async Task<PickingGetPicturesRS> PickingsGetPicturesAsync(PickingGetPicturesRQ pickingGetPicturesRQ)
		{
			var pickingGetPicturesRS = new PickingGetPicturesRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Pictures = new List<string>()
			};

			using (var watch = Watch.Create("Pickings Get Pictures request process", LogLevel.Stats))
			{
				try
				{
					var picking = await _dalZebraPicking.GetByIdAsync(pickingGetPicturesRQ.Id_Picking).ConfigureAwait(false);
					if (picking == null)
					{
						pickingGetPicturesRS.Status = ResponseStatus.Error;
						pickingGetPicturesRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"The picking {pickingGetPicturesRQ.Id_Picking} does not exist." });
						Core.Log.Warning($"The picking {pickingGetPicturesRQ.Id_Picking} does not exist.");
						return pickingGetPicturesRS;
					}

					var path = Path.Combine(Settings.PicturesPath, PathConstructor(picking.Code));
					Core.Log.InfoDetail(path);
					if (Directory.Exists(path))
					{
						var pictures = Directory.GetFiles(path, "*.jpg");

						foreach (var picture in pictures)
							pickingGetPicturesRS.Pictures.Add(picture);
					}

					pickingGetPicturesRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					pickingGetPicturesRS.Status = ResponseStatus.Error;
					pickingGetPicturesRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingGetPicturesRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingGetPicturesRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Pickings Get Picture
		/// </summary>
		public async Task<PickingGetPictureRS> PickingsGetPictureAsync(PickingGetPictureRQ pickingGetPictureRQ)
		{
			var pickingGetPictureRS = new PickingGetPictureRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Pickings get picture request process", LogLevel.Stats))
			{
				try
				{
					#region Get Picking
					var picking = await _dalZebraPicking.GetByIdAsync(pickingGetPictureRQ.Id_Picking).ConfigureAwait(false);
					if (picking == null)
					{
						Core.Log.Verbose($"picking {pickingGetPictureRQ.Id_Picking} does not exist.");
						pickingGetPictureRS.Status = ResponseStatus.Error;
						pickingGetPictureRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"The status of picking {pickingGetPictureRQ.Id_Picking} has not been changed." });
						pickingGetPictureRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					}
					#endregion

					#region Load Picture
					if (File.Exists(pickingGetPictureRQ.Picture))
						pickingGetPictureRS.Picture = File.ReadAllBytes(pickingGetPictureRQ.Picture);
					#endregion
				}
				catch (Exception ex)
				{
					pickingGetPictureRS.Status = ResponseStatus.Error;
					pickingGetPictureRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingGetPictureRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingGetPictureRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Pickings Set Picture
		/// </summary>
		public async Task<PickingSetPictureRS> PickingsSetPictureAsync(PickingSetPictureRQ pickingSetPictureRQ)
		{
			var pickingSetPictureRS = new PickingSetPictureRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Pickings set picture request process", LogLevel.Stats))
			{
				try
				{
					#region Get Picking
					var picking = await _dalZebraPicking.GetByIdAsync(pickingSetPictureRQ.Id_Picking).ConfigureAwait(false);
					if (picking == null)
					{
						Core.Log.Verbose($"picking {pickingSetPictureRQ.Id_Picking} does not exist.");
						pickingSetPictureRS.Status = ResponseStatus.Error;
						pickingSetPictureRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"The status of picking {pickingSetPictureRQ.Id_Picking} has not been changed." });
						pickingSetPictureRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					}
					#endregion

					#region Save Picture
					var path = Path.Combine(Settings.PicturesPath, PathConstructor(picking.Code));
					if (!Directory.Exists(path))
						Directory.CreateDirectory(path);

					File.WriteAllBytes(Path.Combine(path, $"Picture_{DateTime.Now.ToString("yyyy-MM-dd HHmmss")}.jpg"), pickingSetPictureRQ.Picture);
					#endregion
				}
				catch (Exception ex)
				{
					pickingSetPictureRS.Status = ResponseStatus.Error;
					pickingSetPictureRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingSetPictureRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingSetPictureRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Pickings Get Logs
		/// </summary>
		public async Task<PickingGetLogsRS> PickingsGetLogsAsync(PickingGetLogsRQ pickingGetLogsRQ)
		{
			var pickingGetLogsRS = new PickingGetLogsRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Logs = new List<PickingLog>()
			};

			using (var watch = Watch.Create("Pickings Get Logs request process", LogLevel.Stats))
			{
				try
				{
					var picking = await _dalZebraPicking.GetByIdAsync(pickingGetLogsRQ.Id_Picking).ConfigureAwait(false);
					if (picking == null)
					{
						pickingGetLogsRS.Status = ResponseStatus.Error;
						pickingGetLogsRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"The picking {pickingGetLogsRQ.Id_Picking} does not exist." });
						Core.Log.Warning($"The picking {pickingGetLogsRQ.Id_Picking} does not exist.");
						return pickingGetLogsRS;
					}

					var logFile = Path.Combine(Settings.LogsPath, $"{picking.Code}.txt");
					if (File.Exists(logFile))
					{
						var sr = new StreamReader(logFile);
						while (!sr.EndOfStream)
						{
							var line = sr.ReadLine();
							var timestamp = DateTime.Parse(line.Substring(0, 19));
							var ctg = line.Substring(21, 12).Trim();
							var category = MessageCategory.Information;
							switch (ctg)
							{
								case "Information:":
									category = MessageCategory.Information;
									break;
								case "Warning:":
									category = MessageCategory.Warning;
									break;
								case "Error:":
									category = MessageCategory.Error;
									break;
							}
							var text = line.Substring(34);

							pickingGetLogsRS.Logs.Add(new PickingLog
							{
								Timestamp = timestamp,
								Category = category,
								Text = text
							});
						}
					}

					pickingGetLogsRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					pickingGetLogsRS.Status = ResponseStatus.Error;
					pickingGetLogsRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingGetLogsRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingGetLogsRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Pickings Add
		/// </summary>
		public async Task<PickingAddRS> PickingsAddAsync(PickingAddRQ pickingAddRQ)
		{
			var pickingAddRS = new PickingAddRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Pickings Add request process", LogLevel.Stats))
			{
				try
				{
					#region Add Picking
					var pickingId = Guid.NewGuid();
					var ret = await _dalZebraPicking.InsertAsync(new RawMaterials.Data.Entities.ZebraPicking
					{
						Id = pickingId,
						Id_Entry = pickingAddRQ.Id_Entry,
						Timestamp = DateTime.Now,
						User = pickingAddRQ.User,
						Status = ZebraPickingStatus.Preparation

					}).ConfigureAwait(false);

					if (ret == 0)
					{
						Core.Log.Verbose($"Picking could not be created from entry {pickingAddRQ.Id_Entry}.");
						pickingAddRS.Status = ResponseStatus.Error;
						pickingAddRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"Picking could not be created from entry {pickingAddRQ.Id_Entry}." });
						pickingAddRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					}
					else
					{
						pickingAddRS.Id_Picking = pickingId;
						pickingAddRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
					}
					#endregion

				}
				catch (Exception ex)
				{
					pickingAddRS.Status = ResponseStatus.Error;
					pickingAddRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingAddRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingAddRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Pickings Upd Status
		/// </summary>
		public async Task<PickingUpdStatusRS> PickingsUpdStatusAsync(PickingUpdStatusRQ pickingUpdStatusRQ)
		{
			var pickingUpdStatusRS = new PickingUpdStatusRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Pickings Upd Status request process", LogLevel.Stats))
			{
				try
				{
					#region Upd Status Picking
					var ret = await _dalZebraPicking.UpdateStatusAsync(pickingUpdStatusRQ.Id_Picking, pickingUpdStatusRQ.Status).ConfigureAwait(false);

					if (ret == 0)
					{
						Core.Log.Verbose($"The status of picking {pickingUpdStatusRQ.Id_Picking} has not been changed.");
						pickingUpdStatusRS.Status = ResponseStatus.Error;
						pickingUpdStatusRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"The status of picking {pickingUpdStatusRQ.Id_Picking} has not been changed." });
						pickingUpdStatusRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					}
					else
						pickingUpdStatusRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
					#endregion

				}
				catch (Exception ex)
				{
					pickingUpdStatusRS.Status = ResponseStatus.Error;
					pickingUpdStatusRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingUpdStatusRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingUpdStatusRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Pickings Upd Device
		/// </summary>
		public async Task<PickingUpdDeviceRS> PickingsUpdDeviceAsync(PickingUpdDeviceRQ pickingUpdDeviceRQ)
		{
			var pickingUpdDeviceRS = new PickingUpdDeviceRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Pickings Upd Device request process", LogLevel.Stats))
			{
				try
				{
					#region Upd Device Picking
					var ret = await _dalZebraPicking.UpdateDeviceAsync(pickingUpdDeviceRQ.Id_Picking, pickingUpdDeviceRQ.Device).ConfigureAwait(false);

					if (ret == 0)
					{
						Core.Log.Verbose($"The device of picking {pickingUpdDeviceRQ.Id_Picking} has not been changed.");
						pickingUpdDeviceRS.Status = ResponseStatus.Error;
						pickingUpdDeviceRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"The device of picking {pickingUpdDeviceRQ.Id_Picking} has not been changed." });
						pickingUpdDeviceRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					}
					else
						pickingUpdDeviceRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
					#endregion

				}
				catch (Exception ex)
				{
					pickingUpdDeviceRS.Status = ResponseStatus.Error;
					pickingUpdDeviceRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingUpdDeviceRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingUpdDeviceRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Pickings Del
		/// </summary>
		public async Task<PickingDelRS> PickingsDelAsync(PickingDelRQ pickingDelRQ)
		{
			var pickingDelRS = new PickingDelRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Pickings Del request process", LogLevel.Stats))
			{
				try
				{
					#region Del Picking
					var ret = await _dalZebraPicking.DeleteAsync(pickingDelRQ.Id_Picking).ConfigureAwait(false);

					if (ret == 0)
					{
						Core.Log.Verbose($"picking {pickingDelRQ.Id_Picking} has not been removed.");
						pickingDelRS.Status = ResponseStatus.Error;
						pickingDelRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"picking {pickingDelRQ.Id_Picking} has not been removed." });
						pickingDelRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					}
					else
						pickingDelRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
					#endregion

				}
				catch (Exception ex)
				{
					pickingDelRS.Status = ResponseStatus.Error;
					pickingDelRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingDelRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingDelRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Pickings Close
		/// </summary>
		public async Task<PickingCloseRS> PickingsCloseAsync(PickingCloseRQ pickingCloseRQ)
		{
			var pickingCloseRS = new PickingCloseRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Pickings close request process", LogLevel.Stats))
			{
				try
				{
					#region Upd Status Picking
					var picking = await _dalZebraPicking.GetByIdAsync(pickingCloseRQ.Id_Picking).ConfigureAwait(false);
					if (picking == null)
					{
						Core.Log.Verbose($"picking {pickingCloseRQ.Id_Picking} does not exist.");
						pickingCloseRS.Status = ResponseStatus.Error;
						pickingCloseRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"The status of picking {pickingCloseRQ.Id_Picking} has not been changed." });
						pickingCloseRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					}

					var ret = await _dalZebraPicking.UpdateStatusAsync(pickingCloseRQ.Id_Picking, ZebraPickingStatus.Completed).ConfigureAwait(false);
					if (ret == 0)
					{
						Core.Log.Verbose($"The status of picking {pickingCloseRQ.Id_Picking} has not been changed.");
						pickingCloseRS.Status = ResponseStatus.Error;
						pickingCloseRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"The status of picking {pickingCloseRQ.Id_Picking} has not been changed." });
						pickingCloseRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					}
					else
						pickingCloseRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
					#endregion

					#region Save Report
					var tickets = await _dalZebraPickingDelivery.GetByIdPickingAsync(picking.Id).ConfigureAwait(false);
					foreach (var report in pickingCloseRQ.Reports)
					{
						var ticket = tickets.FirstOrDefault(i => i.Bano == report.Ticket);
						if (ticket != null)
						{
							ticket.ReportTimestamp = report.ReportTimestamp;
							ticket.ReportWeight = report.ReportWeight;
							await _dalZebraPickingDelivery.UpdateAsync(ticket).ConfigureAwait(false);
						}
					}
					#endregion

					#region Save Pictures
					var path = Path.Combine(Settings.PicturesPath, PathConstructor(picking.Code));
					if (!Directory.Exists(path))
						Directory.CreateDirectory(path);

					var idx = 1;
					foreach (var picture in pickingCloseRQ.Pictures)
					{
						File.WriteAllBytes(Path.Combine(path, $"Picture_{DateTime.Now.ToString("yyyy-MM-dd HHmmss")}-{idx}.jpg"), picture);
						idx++;
					}
					#endregion

					#region Save Log
					if (!Directory.Exists(Settings.LogsPath))
						Directory.CreateDirectory(Settings.LogsPath);

					var sw = new StreamWriter(Path.Combine(Settings.LogsPath, $"{picking.Code}.txt"));
					foreach (var log in pickingCloseRQ.Logs)
					{
						var type = string.Empty;
						switch (log.Category)
						{
							case MessageCategory.Information:
								type = "Information: ";
								break;
							case MessageCategory.Warning:
								type = "Warning:     ";
								break;
							case MessageCategory.Error:
								type = "Error:       ";
								break;
						}
						sw.WriteLine($"{log.Timestamp}  {type}{log.Text}");
					}
					sw.Close();
					sw.Dispose();
					sw = null;
					#endregion
				}
				catch (Exception ex)
				{
					pickingCloseRS.Status = ResponseStatus.Error;
					pickingCloseRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					pickingCloseRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return pickingCloseRS;
		}

		#endregion

		private string PathConstructor(string code)
		{
			var year = "20" + code.Substring(0, 2);
			var month = string.Empty;

			switch (code.Substring(2, 2))
			{
				case "01":
					month = "1 - Enero";
					break;
				case "02":
					month = "2 - Febrero";
					break;
				case "03":
					month = "3 - Marzo";
					break;
				case "04":
					month = "4 - Abril";
					break;
				case "05":
					month = "5 - Mayo";
					break;
				case "06":
					month = "6 - Junio";
					break;
				case "07":
					month = "7 - Julio";
					break;
				case "08":
					month = "8 - Agosto";
					break;
				case "09":
					month = "9 - Septiembre";
					break;
				case "10":
					month = "10 - Octubre";
					break;
				case "11":
					month = "11 - Noviembre";
					break;
				case "12":
					month = "12 - Diciembre";
					break;
			}

			return $"{year}\\{month}\\{code}";
		}
	}
}
