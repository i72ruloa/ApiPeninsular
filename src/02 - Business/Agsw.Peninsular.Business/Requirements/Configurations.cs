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
	/// Business Configurations
	/// </summary>
	public class Configurations
	{
		#region Field
		private readonly IDalConfiguration _dalConfiguration = Core.Injector.New<IDalConfiguration>();
		#endregion

		#region Configurations
		/// <inheritdoc />
		/// <summary>
		/// Configuration Get By Customer
		/// </summary>
		public async Task<ConfigurationGetByCustomerRS> ConfigurationGetByCustomerAsync(ConfigurationGetByCustomerRQ configurationGetByCustomerRQ)
		{
			var configurationGetByCustomerRS = new ConfigurationGetByCustomerRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Configurations = new List<Configuration>()
			};

			using (var watch = Watch.Create("Configuration Get By Customer request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields
					foreach (var configuration in await _dalConfiguration.GetByCustomerAsync(configurationGetByCustomerRQ.Customer).ConfigureAwait(false))
					{
						configurationGetByCustomerRS.Configurations.Add(new Configuration
						{
							ConfigurationId = configuration.ConfigurationId,
							Customer = configuration.Customer,
							Item = new Item
							{
								Articulo = configuration.Item.Articulo,
								Nombre = configuration.Item.Nombre,
								Descripcion = configuration.Item.Descripcion,
							},
							Transport = configuration.Transport,
							Order = configuration.Order,
							Extension = new Extension
							{
								ExtensionId = configuration.Extension.ExtensionId,
								Name = configuration.Extension.Name
							}
						});
					}
					#endregion

					configurationGetByCustomerRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					configurationGetByCustomerRS.Status = ResponseStatus.Error;
					configurationGetByCustomerRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					configurationGetByCustomerRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return configurationGetByCustomerRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Configuration Get By Id
		/// </summary>
		public async Task<ConfigurationGetByIdRS> ConfigurationGetByIdAsync(ConfigurationGetByIdRQ configurationGetByIdRQ)
		{
			var configurationGetByIdRS = new ConfigurationGetByIdRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Configuration Get by Id request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields
					var configuration = await _dalConfiguration.GetByConfigurationIdAsync(configurationGetByIdRQ.ConfigurationId).ConfigureAwait(false);
					if (configuration == null)
					{
						configurationGetByIdRS.Status = ResponseStatus.Error;
						configurationGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"The configuration {configurationGetByIdRQ.ConfigurationId} does not exist." });
						Core.Log.Warning($"The configuration {configurationGetByIdRQ.ConfigurationId} does not exist.");
						return configurationGetByIdRS;
					}

					configurationGetByIdRS.Configuration = new Configuration
					{
						ConfigurationId = configuration.ConfigurationId,
						Customer = configuration.Customer,
						Item = new Item
						{
							Articulo = configuration.Item.Articulo,
							Nombre = configuration.Item.Nombre,
							Descripcion = configuration.Item.Descripcion,
						},
						Transport = configuration.Transport,
						Order = configuration.Order,
						Extension = new Extension
						{
							ExtensionId = configuration.Extension.ExtensionId,
							Name = configuration.Extension.Name
						}
					};
					#endregion

					configurationGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					configurationGetByIdRS.Status = ResponseStatus.Error;
					configurationGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					configurationGetByIdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return configurationGetByIdRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Configuration Add
		/// </summary>
		public async Task<ConfigurationAddRS> ConfigurationAddAsync(ConfigurationAddRQ configurationAddRQ)
		{
			var configurationAddRS = new ConfigurationAddRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Configuration Add request process", LogLevel.Stats))
			{
				try
				{
					var configuration = new Agsw.Peninsular.Data.Entities.REQ.Configuration
					{
						ConfigurationId = Factory.NewGuid(true),
						Customer = configurationAddRQ.Customer,
						Item = new Agsw.Peninsular.Data.Entities.REQ.Item { Articulo = configurationAddRQ.Item },
						Transport = configurationAddRQ.Transport,
						Order = configurationAddRQ.Order,
						Extension = new Agsw.Peninsular.Data.Entities.REQ.Extension { ExtensionId = configurationAddRQ.ExtensionId }
					};
					var ret = await _dalConfiguration.InsertAsync(configuration, "SYSTEM").ConfigureAwait(false);
					if (ret == 0)
					{
						configurationAddRS.Status = ResponseStatus.Error;
						configurationAddRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"Error creating the configuration." });
						Core.Log.Warning($"Error creating the configuration.");
						return configurationAddRS;
					}

					configurationAddRS.ConfigurationId = configuration.ConfigurationId;
					configurationAddRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					configurationAddRS.Status = ResponseStatus.Error;
					configurationAddRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					configurationAddRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return configurationAddRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Configuration Upd
		/// </summary>
		public async Task<ConfigurationUpdRS> ConfigurationUpdAsync(ConfigurationUpdRQ configurationUpdRQ)
		{
			var configurationUpdRS = new ConfigurationUpdRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Configuration Upd request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields
					var configuration = await _dalConfiguration.GetByConfigurationIdAsync(configurationUpdRQ.ConfigurationId).ConfigureAwait(false);
					if (configuration == null)
					{
						configurationUpdRS.Status = ResponseStatus.Error;
						configurationUpdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"The configuration {configurationUpdRQ.ConfigurationId} does not exist." });
						Core.Log.Warning($"The configuration {configurationUpdRQ.ConfigurationId} does not exist.");
						return configurationUpdRS;
					}

					configuration.Customer = configurationUpdRQ.Customer;
					configuration.Item = new Agsw.Peninsular.Data.Entities.REQ.Item { Articulo = configurationUpdRQ.Item };
					configuration.Transport = configurationUpdRQ.Transport;
					configuration.Order = configurationUpdRQ.Order;
					configuration.Extension = new Agsw.Peninsular.Data.Entities.REQ.Extension { ExtensionId = configurationUpdRQ.ExtensionId };

					var ret = await _dalConfiguration.UpdateAsync(configuration, "SYSTEM").ConfigureAwait(false);
					if (ret == 0)
					{
						configurationUpdRS.Status = ResponseStatus.Error;
						configurationUpdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"Error updating the configuration {configurationUpdRQ.ConfigurationId}." });
						Core.Log.Warning($"Error updating the configuration {configurationUpdRQ.ConfigurationId}.");
						return configurationUpdRS;
					}
					#endregion

					configurationUpdRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					configurationUpdRS.Status = ResponseStatus.Error;
					configurationUpdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					configurationUpdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return configurationUpdRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Configuration Del
		/// </summary>
		public async Task<ConfigurationDelRS> ConfigurationDelAsync(ConfigurationDelRQ configurationDelRQ)
		{
			var configurationDelRS = new ConfigurationDelRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Configuration Del request process", LogLevel.Stats))
			{
				try
				{
					var ret = await _dalConfiguration.DeleteAsync(configurationDelRQ.ConfigurationId).ConfigureAwait(false);
					if (ret == 0)
					{
						configurationDelRS.Status = ResponseStatus.Error;
						configurationDelRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"Error deleting the configuration {configurationDelRQ.ConfigurationId}." });
						Core.Log.Warning($"Error deleting the configuration {configurationDelRQ.ConfigurationId}.");
						return configurationDelRS;
					}

					configurationDelRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					configurationDelRS.Status = ResponseStatus.Error;
					configurationDelRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					configurationDelRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return configurationDelRS;
		}
		#endregion
	}
}
