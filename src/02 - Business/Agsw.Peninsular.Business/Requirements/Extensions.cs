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
	/// Business Extensions
	/// </summary>
	public class Extensions
	{
		#region Field
		private readonly IDalExtension _dalExtension = Core.Injector.New<IDalExtension>();
		#endregion

		#region Extensions
		/// <inheritdoc />
		/// <summary>
		/// Extension Get All
		/// </summary>
		public async Task<ExtensionGetAllRS> ExtensionGetAllAsync(ExtensionGetAllRQ extensionGetAllRQ)
		{
			var extensionGetAllRS = new ExtensionGetAllRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Extensions = new List<Extension>()
			};

			using (var watch = Watch.Create("Extension Get All request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields
					foreach (var extension in await _dalExtension.GetAllAsync().ConfigureAwait(false))
					{
						extensionGetAllRS.Extensions.Add(new Extension
						{
							ExtensionId = extension.ExtensionId,
							Name = extension.Name,
							Selection = extension.Selection,
							Type = extension.Type,
							ListId = extension.List.ListId,
							StringLenght = extension.StringLenght,
							IntegerFromMin = extension.IntegerFromMin,
							IntegerFromMax = extension.IntegerFromMax,
							IntegerToMin = extension.IntegerToMin,
							IntegerToMax = extension.IntegerToMax,
							DecimalFromMin = extension.DecimalFromMin,
							DecimalFromMax = extension.DecimalFromMax,
							DecimalToMin = extension.DecimalToMin,
							DecimalToMax = extension.DecimalToMax,
							DecimalPlaces = extension.DecimalPlaces,
							DefaultValue1 = extension.DefaultValue1,
							DefaultValue2 = extension.DefaultValue2
						});
					}
					#endregion

					extensionGetAllRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					extensionGetAllRS.Status = ResponseStatus.Error;
					extensionGetAllRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					extensionGetAllRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return extensionGetAllRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Extension Get By Id
		/// </summary>
		public async Task<ExtensionGetByIdRS> ExtensionGetByIdAsync(ExtensionGetByIdRQ extensionGetByIdRQ)
		{
			var extensionGetByIdRS = new ExtensionGetByIdRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Extension Get by Id request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields
					var extension = await _dalExtension.GetByExtensionIdAsync(extensionGetByIdRQ.ExtensionId).ConfigureAwait(false);
					if (extension == null)
					{
						extensionGetByIdRS.Status = ResponseStatus.Error;
						extensionGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"The extension {extensionGetByIdRQ.ExtensionId} does not exist." });
						Core.Log.Warning($"The extension {extensionGetByIdRQ.ExtensionId} does not exist.");
						return extensionGetByIdRS;
					}

					extensionGetByIdRS.Extension = new Extension
					{
						ExtensionId = extension.ExtensionId,
						Name = extension.Name,
						Selection = extension.Selection,
						Type = extension.Type,
						ListId = extension.List.ListId,
						StringLenght = extension.StringLenght,
						IntegerFromMin = extension.IntegerFromMin,
						IntegerFromMax = extension.IntegerFromMax,
						IntegerToMin = extension.IntegerToMin,
						IntegerToMax = extension.IntegerToMax,
						DecimalFromMin = extension.DecimalFromMin,
						DecimalFromMax = extension.DecimalFromMax,
						DecimalToMin = extension.DecimalToMin,
						DecimalToMax = extension.DecimalToMax,
						DecimalPlaces = extension.DecimalPlaces,
						DefaultValue1 = extension.DefaultValue1,
						DefaultValue2 = extension.DefaultValue2
					};
					#endregion

					extensionGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					extensionGetByIdRS.Status = ResponseStatus.Error;
					extensionGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					extensionGetByIdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return extensionGetByIdRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Extension Add
		/// </summary>
		public async Task<ExtensionAddRS> ExtensionAddAsync(ExtensionAddRQ extensionAddRQ)
		{
			var extensionAddRS = new ExtensionAddRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Extension Add request process", LogLevel.Stats))
			{
				try
				{
					var extension = new Agsw.Peninsular.Data.Entities.REQ.Extension
					{
						ExtensionId = Factory.NewGuid(true),
						Name = extensionAddRQ.Name,
						Selection = extensionAddRQ.Selection,
						Type = extensionAddRQ.Type,
						List = new Agsw.Peninsular.Data.Entities.REQ.List { ListId = extensionAddRQ.ListId },
						StringLenght = extensionAddRQ.StringLenght,
						IntegerFromMin = extensionAddRQ.IntegerFromMin,
						IntegerFromMax = extensionAddRQ.IntegerFromMax,
						IntegerToMin = extensionAddRQ.IntegerToMin,
						IntegerToMax = extensionAddRQ.IntegerToMax,
						DecimalFromMin = extensionAddRQ.DecimalFromMin,
						DecimalFromMax = extensionAddRQ.DecimalFromMax,
						DecimalToMin = extensionAddRQ.DecimalToMin,
						DecimalToMax = extensionAddRQ.DecimalToMax,
						DecimalPlaces = extensionAddRQ.DecimalPlaces,
						DefaultValue1 = extensionAddRQ.DefaultValue1,
						DefaultValue2 = extensionAddRQ.DefaultValue2
					};
					var ret = await _dalExtension.InsertAsync(extension, "SYSTEM").ConfigureAwait(false);
					if (ret == 0)
					{
						extensionAddRS.Status = ResponseStatus.Error;
						extensionAddRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"Error creating the extension." });
						Core.Log.Warning($"Error creating the extension.");
						return extensionAddRS;
					}

					extensionAddRS.ExtensionId = extension.ExtensionId;
					extensionAddRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					extensionAddRS.Status = ResponseStatus.Error;
					extensionAddRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					extensionAddRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return extensionAddRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Extension Upd
		/// </summary>
		public async Task<ExtensionUpdRS> ExtensionUpdAsync(ExtensionUpdRQ extensionUpdRQ)
		{
			var extensionUpdRS = new ExtensionUpdRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Extension Upd request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields
					var extension = await _dalExtension.GetByExtensionIdAsync(extensionUpdRQ.ExtensionId).ConfigureAwait(false);
					if (extension == null)
					{
						extensionUpdRS.Status = ResponseStatus.Error;
						extensionUpdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"The extension {extensionUpdRQ.ExtensionId} does not exist." });
						Core.Log.Warning($"The extension {extensionUpdRQ.ExtensionId} does not exist.");
						return extensionUpdRS;
					}

					extension.Name = extensionUpdRQ.Name;
					extension.Selection = extensionUpdRQ.Selection;
					extension.Type = extensionUpdRQ.Type;
					extension.List = new Agsw.Peninsular.Data.Entities.REQ.List { ListId = extensionUpdRQ.ListId };
					extension.StringLenght = extensionUpdRQ.StringLenght;
					extension.IntegerFromMin = extensionUpdRQ.IntegerFromMin;
					extension.IntegerFromMax = extensionUpdRQ.IntegerFromMax;
					extension.IntegerToMin = extensionUpdRQ.IntegerToMin;
					extension.IntegerToMax = extensionUpdRQ.IntegerToMax;
					extension.DecimalFromMin = extensionUpdRQ.DecimalFromMin;
					extension.DecimalFromMax = extensionUpdRQ.DecimalFromMax;
					extension.DecimalToMin = extensionUpdRQ.DecimalToMin;
					extension.DecimalToMax = extensionUpdRQ.DecimalToMax;
					extension.DecimalPlaces = extensionUpdRQ.DecimalPlaces;
					extension.DefaultValue1 = extensionUpdRQ.DefaultValue1;
					extension.DefaultValue2 = extensionUpdRQ.DefaultValue2;

					var ret = await _dalExtension.UpdateAsync(extension, "SYSTEM").ConfigureAwait(false);
					if (ret == 0)
					{
						extensionUpdRS.Status = ResponseStatus.Error;
						extensionUpdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"Error updating the extension {extensionUpdRQ.ExtensionId}." });
						Core.Log.Warning($"Error updating the extension {extensionUpdRQ.ExtensionId}.");
						return extensionUpdRS;
					}
					#endregion

					extensionUpdRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					extensionUpdRS.Status = ResponseStatus.Error;
					extensionUpdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					extensionUpdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return extensionUpdRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Extension Del
		/// </summary>
		public async Task<ExtensionDelRS> ExtensionDelAsync(ExtensionDelRQ extensionDelRQ)
		{
			var extensionDelRS = new ExtensionDelRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Extension Del request process", LogLevel.Stats))
			{
				try
				{
					var ret = await _dalExtension.DeleteAsync(extensionDelRQ.ExtensionId).ConfigureAwait(false);
					if (ret == 0)
					{
						extensionDelRS.Status = ResponseStatus.Error;
						extensionDelRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"Error deleting the extension {extensionDelRQ.ExtensionId}." });
						Core.Log.Warning($"Error deleting the extension {extensionDelRQ.ExtensionId}.");
						return extensionDelRS;
					}

					extensionDelRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					extensionDelRS.Status = ResponseStatus.Error;
					extensionDelRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					extensionDelRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return extensionDelRS;
		}
		#endregion
	}
}
