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
using System.Linq;
// ReSharper disable UnusedMember.Global

namespace Agsw.Peninsular.Business.Requirements
{
	/// <inheritdoc />
	/// <summary>
	/// Business Requirements
	/// </summary>
	public class Requirements
	{
		#region Field
		private readonly IDalConfiguration _dalConfiguration = Core.Injector.New<IDalConfiguration>();
		private readonly IDalRequirement _dalRequirement = Core.Injector.New<IDalRequirement>();
		#endregion

		#region Requirements
		/// <inheritdoc />
		/// <summary>
		/// Requirement Get By Customer
		/// </summary>
		public async Task<RequirementGetByCustomerRS> RequirementGetByCustomerAsync(RequirementGetByCustomerRQ requirementGetByCustomerRQ)
		{
			var requirementGetByCustomerRS = new RequirementGetByCustomerRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Requirements = new List<Requirement>(),
			};

			using (var watch = Watch.Create("Requirement Get By Customer request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields
					foreach (var configuration in await _dalConfiguration.GetByCustomerAsync(requirementGetByCustomerRQ.Customer).ConfigureAwait(false))
						requirementGetByCustomerRS.Requirements.Add(RequirementMapping(requirementGetByCustomerRQ.Customer, configuration));

					foreach (var configuration in await _dalConfiguration.GetByCustomerAsync(0).ConfigureAwait(false))
					{
						var requirement = RequirementMapping(requirementGetByCustomerRQ.Customer, configuration);

						var checkExist = requirementGetByCustomerRS.Requirements.FirstOrDefault(i => i.Item.Articulo == requirement.Item.Articulo &&
						                                                                             i.Transport == requirement.Transport &&
						                                                                             i.Extension.ExtensionId == requirement.Extension.ExtensionId);
						if (checkExist == null)
							requirementGetByCustomerRS.Requirements.Add(requirement);
					}
					
					foreach (var requirement in requirementGetByCustomerRS.Requirements)
					{
						foreach (var value in await _dalRequirement.GetByCustomerConfigurationIdAsync(requirementGetByCustomerRQ.Customer, requirement.ConfigurationId).ConfigureAwait(false))
						{
							requirement.Values.Add(new RequirementValue
							{
								Index = value.Index,
								Value1 = value.Value1,
								Value2 = value.Value2
							});
						}
					}


					#endregion

					requirementGetByCustomerRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					requirementGetByCustomerRS.Status = ResponseStatus.Error;
					requirementGetByCustomerRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					requirementGetByCustomerRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return requirementGetByCustomerRS;
		}
		private Requirement RequirementMapping(int customer, Agsw.Peninsular.Data.Entities.REQ.Configuration configuration)
		{
			return new Requirement
			{
				Customer = customer,
				ConfigurationId = configuration.ConfigurationId,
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
				},
				Values = new List<RequirementValue>()
			};
		}

		/// <inheritdoc />
		/// <summary>
		/// Requirement Get By Customer ConfigurationId
		/// </summary>
		public async Task<RequirementGetByCustomerConfigurationIdRS> RequirementGetByCustomerConfigurationIdAsync(RequirementGetByCustomerConfigurationIdRQ requirementGetByCustomerConfigurationIdRQ)
		{
			var requirementGetByCustomerConfigurationIdRS = new RequirementGetByCustomerConfigurationIdRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Values = new List<RequirementValue>()
			};

			using (var watch = Watch.Create("Requirement Get By Customer ConfigurationId request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields
					foreach (var value in await _dalRequirement.GetByCustomerConfigurationIdAsync(requirementGetByCustomerConfigurationIdRQ.Customer, requirementGetByCustomerConfigurationIdRQ.ConfigurationId).ConfigureAwait(false))
					{
						requirementGetByCustomerConfigurationIdRS.Values.Add(new RequirementValue
						{
							Index = value.Index,
							Value1 = value.Value1,
							Value2 = value.Value2
						});
					}
					#endregion

					requirementGetByCustomerConfigurationIdRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					requirementGetByCustomerConfigurationIdRS.Status = ResponseStatus.Error;
					requirementGetByCustomerConfigurationIdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					requirementGetByCustomerConfigurationIdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return requirementGetByCustomerConfigurationIdRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Requirement Upd
		/// </summary>
		public async Task<RequirementUpdRS> RequirementUpdAsync(RequirementUpdRQ requirementUpdRQ)
		{
			var requirementUpdRS = new RequirementUpdRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Requirement Upd request process", LogLevel.Stats))
			{
				try
				{
					var requirement = await _dalRequirement.GetByCustomerConfigurationIdAsync(requirementUpdRQ.Customer, requirementUpdRQ.ConfigurationId).ConfigureAwait(false);
					if (requirement == null)
					{
						requirementUpdRS.Status = ResponseStatus.Error;
						requirementUpdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"The configuration {requirementUpdRQ.ConfigurationId} from customer {requirementUpdRQ.Customer} does not exist." });
						Core.Log.Warning($"The configuration {requirementUpdRQ.ConfigurationId} from customer {requirementUpdRQ.Customer} does not exist.");
						return requirementUpdRS;
					}

					await _dalRequirement.DeleteByCustomerConfigurationIdAsync(requirementUpdRQ.Customer, requirementUpdRQ.ConfigurationId).ConfigureAwait(false);
					var index = 0;
					foreach (var value in requirementUpdRQ.Values)
					{
						var ret = await _dalRequirement.InsertAsync(new Agsw.Peninsular.Data.Entities.REQ.Requirement
						{
							Index = index++,
							Value1 = value.Value1,
							Value2 = value.Value2
						}, "SYSTEM").ConfigureAwait(false);

						if (ret == 0)
						{
							requirementUpdRS.Status = ResponseStatus.Error;
							requirementUpdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"Error updating the requirement." });
							Core.Log.Warning($"Error inserting the requirement.");
							return requirementUpdRS;
						}
					}

					requirementUpdRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					requirementUpdRS.Status = ResponseStatus.Error;
					requirementUpdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					requirementUpdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return requirementUpdRS;
		}
		#endregion
	}
}
