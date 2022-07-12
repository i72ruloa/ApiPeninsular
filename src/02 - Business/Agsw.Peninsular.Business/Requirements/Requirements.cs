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
		private readonly IDalExtension _dalExtension = Core.Injector.New<IDalExtension>();
		private readonly IDalListValue _dalListValue = Core.Injector.New<IDalListValue>();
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

						if (requirement.Extension.Type == RequirementsExtensionType.List)
						{
							requirement.ListValues = new List<ListValue>();
							var configuration = await _dalConfiguration.GetByConfigurationIdAsync(requirement.ConfigurationId).ConfigureAwait(false);
							if (configuration != null)
							{
								foreach (var value in await _dalListValue.GetByListIdAsync(configuration.Extension.List.ListId).ConfigureAwait(false))
								{
									requirement.ListValues.Add(new ListValue
									{
										ValueId = value.ValueId,
										Sequence = value.Sequence,
										Reference = value.Reference,
										Description = value.Description
									});
								}
							}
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
				Extension = new Extension(),
				Values = new List<RequirementValue>()
			};

			using (var watch = Watch.Create("Requirement Get By Customer ConfigurationId request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields

					var configuration = await _dalConfiguration.GetByConfigurationIdAsync(requirementGetByCustomerConfigurationIdRQ.ConfigurationId).ConfigureAwait(false);
					if (configuration == null)
					{
						requirementGetByCustomerConfigurationIdRS.Status = ResponseStatus.Error;
						requirementGetByCustomerConfigurationIdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"The configuration {requirementGetByCustomerConfigurationIdRQ.ConfigurationId} does not exist." });
						Core.Log.Warning($"The configuration {requirementGetByCustomerConfigurationIdRQ.ConfigurationId} does not exist.");
						return requirementGetByCustomerConfigurationIdRS;
					}

					var extension = await _dalExtension.GetByExtensionIdAsync(configuration.Extension.ExtensionId).ConfigureAwait(false);
					if (extension == null)
					{
						requirementGetByCustomerConfigurationIdRS.Status = ResponseStatus.Error;
						requirementGetByCustomerConfigurationIdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"The extension {configuration.Extension.ExtensionId} does not exist." });
						Core.Log.Warning($"The extension {configuration.Extension.ExtensionId} does not exist.");
						return requirementGetByCustomerConfigurationIdRS;
					}

					requirementGetByCustomerConfigurationIdRS.Extension = new Extension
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

					foreach (var value in await _dalRequirement.GetByCustomerConfigurationIdAsync(requirementGetByCustomerConfigurationIdRQ.Customer, requirementGetByCustomerConfigurationIdRQ.ConfigurationId).ConfigureAwait(false))
					{
						requirementGetByCustomerConfigurationIdRS.Values.Add(new RequirementValue
						{
							Index = value.Index,
							Value1 = value.Value1,
							Value2 = value.Value2
						});
					}

					if (extension.List != null && extension.List.ListId != Guid.Empty)
					{
						requirementGetByCustomerConfigurationIdRS.ListValues = new List<ListValue>();

						foreach (var value in await _dalListValue.GetByListIdAsync(extension.List.ListId).ConfigureAwait(false))
						{
							requirementGetByCustomerConfigurationIdRS.ListValues.Add(new ListValue
							{
								ValueId = value.ValueId,
								Sequence = value.Sequence,
								Reference = value.Reference,
								Description = value.Description
							});
						}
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
						var ret = await _dalRequirement.InsertAsync(new Data.Entities.REQ.Requirement
						{
							Customer = requirementUpdRQ.Customer,
							Configuration = new Data.Entities.REQ.Configuration { ConfigurationId = requirementUpdRQ.ConfigurationId },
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

		/// <inheritdoc />
		/// <summary>
		/// Requirement Retrieve
		/// </summary>
		public async Task<RequirementRetrieveRS> RequirementRetrieveAsync(RequirementRetrieveRQ requirementRetrieveRQ)
		{
			var requirementRetrieveRS = new RequirementRetrieveRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Requirements = new List<Requirement>(),
			};

			using (var watch = Watch.Create("Requirement Retrieve request process", LogLevel.Stats))
			{
				try
				{
					foreach (var configuration in await _dalConfiguration.GetByCustomerAsync(requirementRetrieveRQ.Customer).ConfigureAwait(false))
					{
						if (configuration.Order == null) configuration.Order = String.Empty;
						if ((configuration.Item.Articulo == requirementRetrieveRQ.Item || string.IsNullOrWhiteSpace(configuration.Item.Articulo)) &&
							(configuration.Transport == requirementRetrieveRQ.Transport || configuration.Transport == "Todos los transportes") &&
							(requirementRetrieveRQ.Order == configuration.Order))
							requirementRetrieveRS.Requirements.Add(RequirementMapping(requirementRetrieveRQ.Customer, configuration));
					}

					foreach (var configuration in await _dalConfiguration.GetByCustomerAsync(0).ConfigureAwait(false))
					{
						if (string.IsNullOrEmpty(configuration.Order)) configuration.Order = string.Empty;

						var requirement = RequirementMapping(requirementRetrieveRQ.Customer, configuration);

						var checkExist = requirementRetrieveRS.Requirements.FirstOrDefault(i => i.Item.Articulo == requirement.Item.Articulo &&
																								i.Transport == requirement.Transport &&
																								i.Extension.ExtensionId == requirement.Extension.ExtensionId);
						if (checkExist == null)

							if ((configuration.Item.Articulo == requirementRetrieveRQ.Item || configuration.Item.Articulo == null) &&
								(configuration.Transport == requirementRetrieveRQ.Transport || configuration.Transport == "Todos los transportes") &&
								(requirementRetrieveRQ.Order == configuration.Order))
								requirementRetrieveRS.Requirements.Add(requirement);
					}


					foreach (var requirement in requirementRetrieveRS.Requirements)
					{
						var customerRequirementExist = false;
						foreach (var value in await _dalRequirement.GetByCustomerConfigurationIdAsync(requirementRetrieveRQ.Customer, requirement.ConfigurationId).ConfigureAwait(false))
						{
							customerRequirementExist = true;

							requirement.Values.Add(new RequirementValue
							{
								Index = value.Index,
								Value1 = value.Value1,
								Value2 = value.Value2
							});
						}

						if (!customerRequirementExist)
						{
							foreach (var value in await _dalRequirement.GetByCustomerConfigurationIdAsync(0, requirement.ConfigurationId).ConfigureAwait(false))
							{
								requirement.Values.Add(new RequirementValue
								{
									Index = value.Index,
									Value1 = value.Value1,
									Value2 = value.Value2
								});
							}
						}

						if (requirement.Extension.Type == RequirementsExtensionType.List)
						{
							requirement.ListValues = new List<ListValue>();
							var configuration = await _dalConfiguration.GetByConfigurationIdAsync(requirement.ConfigurationId).ConfigureAwait(false);
							if (configuration != null)
							{
								foreach (var value in await _dalListValue.GetByListIdAsync(configuration.Extension.List.ListId).ConfigureAwait(false))
								{
									requirement.ListValues.Add(new ListValue
									{
										ValueId = value.ValueId,
										Sequence = value.Sequence,
										Reference = value.Reference,
										Description = value.Description
									});
								}
							}
						}

					}

					requirementRetrieveRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					requirementRetrieveRS.Status = ResponseStatus.Error;
					requirementRetrieveRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					requirementRetrieveRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return requirementRetrieveRS;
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
					Name = configuration.Extension.Name,
					Selection = configuration.Extension.Selection,
					Type = configuration.Extension.Type,
					StringLenght = configuration.Extension.StringLenght,
					IntegerFromMin = configuration.Extension.IntegerFromMin,
					IntegerFromMax = configuration.Extension.IntegerFromMax,
					IntegerToMin = configuration.Extension.IntegerToMin,
					IntegerToMax = configuration.Extension.IntegerToMax,
					DecimalFromMin = configuration.Extension.DecimalFromMin,
					DecimalFromMax = configuration.Extension.DecimalFromMax,
					DecimalToMin = configuration.Extension.DecimalToMin,
					DecimalToMax = configuration.Extension.DecimalToMax,
					DecimalPlaces = configuration.Extension.DecimalPlaces,
					DefaultValue1 = configuration.Extension.DefaultValue1,
					DefaultValue2 = configuration.Extension.DefaultValue2
				},
				Values = new List<RequirementValue>()
			};
		}
		#endregion
	}
}
