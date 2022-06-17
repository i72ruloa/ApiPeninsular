/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System.Threading;
using Microsoft.AspNetCore.Mvc;
using TWCore;
using Agsw.Peninsular.Api.Common.Server.Controllers;
using Agsw.Peninsular.Api.Common.Server;
using Agsw.Peninsular.Models.Requirements;
using Extensions = Agsw.Peninsular.Business.Requirements.Extensions;
using Agsw.Peninsular.Business.Requirements;

namespace Agsw.Peninsular.Api.Controllers
{
	/// <inheritdoc />
	/// <summary>
	/// Requirements Controller
	/// </summary>
	public class RequirementsController : ApiController
	{
		private static readonly RequirementsControllerSettings Settings = Core.GetSettings<RequirementsControllerSettings>();
		private Customers _customers;
		private Items _items;
		private Lists _lists;
		private Extensions _extensions;
		private Configurations _configurations;
		private Requirements _requirements;

		#region Nested Types
		internal class RequirementsControllerSettings : ApiControllerContainerSettings
		{
			public RequirementsControllerSettings()
			{
				QueueName = "Agsw.Peninsular.Requirements.Business.Service";
				CacheName = "Agsw.Peninsular.Api.Cache.Data";
				CachePrefix = "Requirements";
				EnableResponse = true;
				CacheClientGroup = "Requirements";
			}
		}
		#endregion

		#region .ctor
		/// <inheritdoc />
		/// <summary>
		/// Requirements controller
		/// </summary>
		/// <param name="apiRequest">Api request instance</param>
		public RequirementsController(IApiRequest apiRequest) : base(apiRequest)
		{
			_customers = new Customers();
			_items = new Items();
			_lists = new Lists();
			_extensions = new Extensions();
			_configurations = new Configurations();
			_requirements = new Requirements();
		}
		#endregion

		#region Request/Response methods
		/// <summary>
		/// Post Customer Get All request
		/// </summary>
		/// <param name="customerGetAllRQ">Customer Get All Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Customer Get All api response</returns>
		[HttpPost("requirements/customersgetall")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<CustomerGetAllRS>), 200)]
		public CustomerGetAllRS CustomerGetAll([FromBody] CustomerGetAllRQ customerGetAllRQ, CancellationToken cancellationToken)
		{
			return _customers.CustomerGetAllAsync(customerGetAllRQ).WaitAndResults();
		}


		/// <summary>
		/// Post Item Get All request
		/// </summary>
		/// <param name="itemGetAllRQ">Item Get All Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Item Get All api response</returns>
		[HttpPost("requirements/itemsgetall")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<ItemGetAllRS>), 200)]
		public ItemGetAllRS ItemCustomerGetAll([FromBody] ItemGetAllRQ itemGetAllRQ, CancellationToken cancellationToken)
		{
			return _items.ItemGetAllAsync(itemGetAllRQ).WaitAndResults();
		}

		/// <summary>
		/// Post List Get All request
		/// </summary>
		/// <param name="listGetAllRQ">List Get All Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>List Get All api response</returns>
		[HttpPost("requirements/listsgetall")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<ListGetAllRS>), 200)]
		public ListGetAllRS ListGetAll([FromBody] ListGetAllRQ listGetAllRQ, CancellationToken cancellationToken)
		{
			return _lists.ListGetAllAsync(listGetAllRQ).WaitAndResults();
		}

		/// <summary>
		/// Post List Get ById request
		/// </summary>
		/// <param name="listGetByIdRQ">List Get ById Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>List Get ById api response</returns>
		[HttpPost("requirements/listsgetbyid")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<ListGetByIdRS>), 200)]
		public ListGetByIdRS ListsetById([FromBody] ListGetByIdRQ listGetByIdRQ, CancellationToken cancellationToken)
		{
			return _lists.ListGetByIdAsync(listGetByIdRQ).WaitAndResults();
		}

		/// <summary>
		/// Post List Add request
		/// </summary>
		/// <param name="listAddRQ">List Add Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>List Add api response</returns>
		[HttpPost("requirements/listsadd")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<ListAddRS>), 200)]
		public ListAddRS ListNew([FromBody] ListAddRQ listAddRQ, CancellationToken cancellationToken)
		{
			return _lists.ListNewAsync(listAddRQ).WaitAndResults();
		}

		/// <summary>
		/// Post List Upd request
		/// </summary>
		/// <param name="listUpdRQ">List Upd Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>List Upd api response</returns>
		[HttpPost("requirements/listsupd")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<ListUpdRS>), 200)]
		public ListUpdRS ListUpd([FromBody] ListUpdRQ listUpdRQ, CancellationToken cancellationToken)
		{
			return _lists.ListUpdAsync(listUpdRQ).WaitAndResults();
		}

		/// <summary>
		/// Post List Del request
		/// </summary>
		/// <param name="listDelRQ">List Del Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>List Del api response</returns>
		[HttpPost("requirements/listsdel")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<ListDelRS>), 200)]
		public ListDelRS ListDel([FromBody] ListDelRQ listDelRQ, CancellationToken cancellationToken)
		{
			return _lists.ListDelAsync(listDelRQ).WaitAndResults();
		}

		/// <summary>
		/// Post List Value Get ById request
		/// </summary>
		/// <param name="listValueGetByIdRQ">List Value Get ById Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>List Value Get ById api response</returns>
		[HttpPost("requirements/listsvaluegetbyid")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<ListValueGetByIdRS>), 200)]
		public ListValueGetByIdRS ListValueGetById([FromBody] ListValueGetByIdRQ listValueGetByIdRQ, CancellationToken cancellationToken)
		{
			return _lists.ListValueGetByIdAsync(listValueGetByIdRQ).WaitAndResults();
		}

		/// <summary>
		/// Post List Value Upd request
		/// </summary>
		/// <param name="listValueUpdRQ">List Value Upd Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>List Value Upd api response</returns>
		[HttpPost("requirements/listsvalueupd")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<ListValueGetByIdRS>), 200)]
		public ListValueUpdRS ListValueUpd([FromBody] ListValueUpdRQ listValueUpdRQ, CancellationToken cancellationToken)
		{
			return _lists.ListValueUpdAsync(listValueUpdRQ).WaitAndResults();
		}


		/// <summary>
		/// Post Extension Get All request
		/// </summary>
		/// <param name="extensionGetAllRQ">Extension Get All Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Extension Get All api response</returns>
		[HttpPost("requirements/extensionsgetall")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<ExtensionGetAllRS>), 200)]
		public ExtensionGetAllRS ExtensionGetAll([FromBody] ExtensionGetAllRQ extensionGetAllRQ, CancellationToken cancellationToken)
		{
			return _extensions.ExtensionGetAllAsync(extensionGetAllRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Extension Get ById request
		/// </summary>
		/// <param name="extensionGetByIdRQ">Extension Get ById Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Extension Get ById api response</returns>
		[HttpPost("requirements/extensionsgetbyid")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<ExtensionGetByIdRS>), 200)]
		public ExtensionGetByIdRS ExtensionGetById([FromBody] ExtensionGetByIdRQ extensionGetByIdRQ, CancellationToken cancellationToken)
		{
			return _extensions.ExtensionGetByIdAsync(extensionGetByIdRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Extension Add request
		/// </summary>
		/// <param name="extensionAddRQ">Extension Add Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Extension Add api response</returns>
		[HttpPost("requirements/extensionsadd")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<ExtensionAddRS>), 200)]
		public ExtensionAddRS ExtensionNew([FromBody] ExtensionAddRQ extensionAddRQ, CancellationToken cancellationToken)
		{
			return _extensions.ExtensionAddAsync(extensionAddRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Extension Upd request
		/// </summary>
		/// <param name="extensionUpdRQ">Extension Upd Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Extension Upd api response</returns>
		[HttpPost("requirements/extensionsupd")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<ExtensionUpdRS>), 200)]
		public ExtensionUpdRS ExtensionUpd([FromBody] ExtensionUpdRQ extensionUpdRQ, CancellationToken cancellationToken)
		{
			return _extensions.ExtensionUpdAsync(extensionUpdRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Extension Del request
		/// </summary>
		/// <param name="extensionDelRQ">Extension Del Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Extension Del api response</returns>
		[HttpPost("requirements/extensionsdel")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<ExtensionDelRS>), 200)]
		public ExtensionDelRS ExtensionDel([FromBody] ExtensionDelRQ extensionDelRQ, CancellationToken cancellationToken)
		{
			return _extensions.ExtensionDelAsync(extensionDelRQ).WaitAndResults();
		}


		/// <summary>
		/// Post Configuration Get By Customer request
		/// </summary>
		/// <param name="configurationGetByCustomerRQ">Configuration Get By Customer Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Configuration Get By Customer api response</returns>
		[HttpPost("requirements/configurationsgetbycustomer")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<ConfigurationGetByCustomerRS>), 200)]
		public ConfigurationGetByCustomerRS ConfigurationGetByCustomer([FromBody] ConfigurationGetByCustomerRQ configurationGetByCustomerRQ, CancellationToken cancellationToken)
		{
			return _configurations.ConfigurationGetByCustomerAsync(configurationGetByCustomerRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Configuration Get ById request
		/// </summary>
		/// <param name="configurationGetByIdRQ">Configuration Get ById Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Configuration Get ById api response</returns>
		[HttpPost("requirements/configurationsgetbyid")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<ConfigurationGetByIdRS>), 200)]
		public ConfigurationGetByIdRS ConfigurationGetById([FromBody] ConfigurationGetByIdRQ configurationGetByIdRQ, CancellationToken cancellationToken)
		{
			return _configurations.ConfigurationGetByIdAsync(configurationGetByIdRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Configuration Add request
		/// </summary>
		/// <param name="configurationAddRQ">Configuration Add Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Configuration Add api response</returns>
		[HttpPost("requirements/configurationsadd")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<ConfigurationAddRS>), 200)]
		public ConfigurationAddRS ConfigurationNew([FromBody] ConfigurationAddRQ configurationAddRQ, CancellationToken cancellationToken)
		{
			return _configurations.ConfigurationAddAsync(configurationAddRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Configuration Upd request
		/// </summary>
		/// <param name="configurationUpdRQ">Configuration Upd Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Configuration Upd api response</returns>
		[HttpPost("requirements/configurationsupd")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<ConfigurationUpdRS>), 200)]
		public ConfigurationUpdRS ConfigurationUpd([FromBody] ConfigurationUpdRQ configurationUpdRQ, CancellationToken cancellationToken)
		{
			return _configurations.ConfigurationUpdAsync(configurationUpdRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Configuration Del request
		/// </summary>
		/// <param name="configurationDelRQ">Configuration Del Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Configuration Del api response</returns>
		[HttpPost("requirements/configurationsdel")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<ConfigurationDelRS>), 200)]
		public ConfigurationDelRS ConfigurationDel([FromBody] ConfigurationDelRQ configurationDelRQ, CancellationToken cancellationToken)
		{
			return _configurations.ConfigurationDelAsync(configurationDelRQ).WaitAndResults();
		}


		/// <summary>
		/// Post Requirement Get By Customer request
		/// </summary>
		/// <param name="requirementGetByCustomerRQ">Requirement Get By Customer Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Requirement Get By Customer api response</returns>
		[HttpPost("requirements/requirementsgetbycustomer")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<RequirementGetByCustomerRS>), 200)]
		public RequirementGetByCustomerRS RequirementGetByCustomer([FromBody] RequirementGetByCustomerRQ requirementGetByCustomerRQ, CancellationToken cancellationToken)
		{
			return _requirements.RequirementGetByCustomerAsync(requirementGetByCustomerRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Requirement Get By Customer ConfigurationId request
		/// </summary>
		/// <param name="requirementGetByCustomerConfigurationIdRQ">Requirement Get By Customer ConfigurationId Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Requirement Get By Customer ConfigurationId api response</returns>
		[HttpPost("requirements/requirementsgetbycustomerconfigurationid")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<RequirementGetByCustomerConfigurationIdRS>), 200)]
		public RequirementGetByCustomerConfigurationIdRS RequirementGetByCustomerConfigurationId([FromBody] RequirementGetByCustomerConfigurationIdRQ requirementGetByCustomerConfigurationIdRQ, CancellationToken cancellationToken)
		{
			return _requirements.RequirementGetByCustomerConfigurationIdAsync(requirementGetByCustomerConfigurationIdRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Requirement Upd request
		/// </summary>
		/// <param name="requirementUpdRQ">Requirement Upd Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Requirement Upd api response</returns>
		[HttpPost("requirements/requirementsupd")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<RequirementUpdRS>), 200)]
		public RequirementUpdRS RequirementUpd([FromBody] RequirementUpdRQ requirementUpdRQ, CancellationToken cancellationToken)
		{
			return _requirements.RequirementUpdAsync(requirementUpdRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Requirement Retrieve request
		/// </summary>
		/// <param name="requirementRetrieveRQ">Requirement Retrieve Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Requirement Retrieve api response</returns>
		[HttpPost("requirements/requirementsretrieve")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<RequirementRetrieveRS>), 200)]
		public RequirementRetrieveRS RequirementRetrieve([FromBody] RequirementRetrieveRQ requirementRetrieveRQ, CancellationToken cancellationToken)
		{
			return _requirements.RequirementRetrieveAsync(requirementRetrieveRQ).WaitAndResults();
		}
		#endregion
	}
}
