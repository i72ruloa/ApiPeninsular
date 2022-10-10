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
using Agsw.Peninsular.Models.Inventories;
using Agsw.Peninsular.Business.Inventories;

namespace Agsw.Peninsular.Api.Controllers
{
	/// <inheritdoc />
	/// <summary>
	/// Inventories Controller
	/// </summary>
	public class InventoriesController : ApiController
	{
		private static readonly InventoriesControllerSettings Settings = Core.GetSettings<InventoriesControllerSettings>();
		private Inventories _inventories;


		#region Nested Types
		internal class InventoriesControllerSettings : ApiControllerContainerSettings
		{
			public InventoriesControllerSettings()
			{
				QueueName = "Agsw.Peninsular.Inventories.Business.Service";
				CacheName = "Agsw.Peninsular.Api.Cache.Data";
				CachePrefix = "Inventories";
				EnableResponse = true;
				CacheClientGroup = "Inventories";
			}
		}
		#endregion

		#region .ctor
		/// <inheritdoc />
		/// <summary>
		/// Inventories controller
		/// </summary>
		/// <param name="apiRequest">Api request instance</param>
		public InventoriesController(IApiRequest apiRequest) : base(apiRequest)
		{
			_inventories = new Inventories();
		}
		#endregion

		#region Request/Response methods
		/// <summary>
		/// Post Inventory New request
		/// </summary>
		/// <param name="inventoryNewRQ">Inventory New Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Inventory New api response</returns>
		[HttpPost("inventories/new")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<InventoryNewRS>), 200)]
		public InventoryNewRS InventoryNew([FromBody] InventoryNewRQ inventoryNewRQ, CancellationToken cancellationToken)
		{
			return _inventories.InventoryNewAsync(inventoryNewRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Inventory Get All request
		/// </summary>
		/// <param name="inventoryGetAllRQ">Inventory Get All Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Inventory Get All api response</returns>
		[HttpPost("inventories/getall")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<InventoryGetAllRS>), 200)]
		public InventoryGetAllRS InventoryGetAll([FromBody] InventoryGetAllRQ inventoryGetAllRQ, CancellationToken cancellationToken)
		{
			return _inventories.InventoryGetAllAsync(inventoryGetAllRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Inventory Get By Date request
		/// </summary>
		/// <param name="inventoryGetByDateRQ">Inventory Get By Date Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Inventory Get By Date api response</returns>
		[HttpPost("inventories/getbydate")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<InventoryGetByDateRS>), 200)]
		public InventoryGetByDateRS InventoryByDate([FromBody] InventoryGetByDateRQ inventoryGetByDateRQ, CancellationToken cancellationToken)
		{
			return _inventories.InventoryGetByDateAsync(inventoryGetByDateRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Inventory Get By Date Range request
		/// </summary>
		/// <param name="inventoryGetByDateRangeRQ">Inventory Get By Date Range Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Inventory Get By Date Range api response</returns>
		[HttpPost("inventories/getbydaterange")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<InventoryGetByDateRangeRS>), 200)]
		public InventoryGetByDateRangeRS InventoryByDateRange([FromBody] InventoryGetByDateRangeRQ inventoryGetByDateRangeRQ, CancellationToken cancellationToken)
		{
			return _inventories.InventoryGetByDateRangeAsync(inventoryGetByDateRangeRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Inventory Get Available request
		/// </summary>
		/// <param name="inventoryGetAvailableRQ">Inventory Get Available Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Inventory Get Available api response</returns>
		[HttpPost("inventories/getavailable")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<InventoryGetAvailableRS>), 200)]
		public InventoryGetAvailableRS InventoryGetAvailable([FromBody] InventoryGetAvailableRQ inventoryGetAvailableRQ, CancellationToken cancellationToken)
		{
			return _inventories.InventoryGetAvailableAsync(inventoryGetAvailableRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Inventory Get By InventoryId request
		/// </summary>
		/// <param name="inventoryGetByInventoryIdRQ">Inventory Get By InventoryId Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Inventory Get By InventoryId api response</returns>
		[HttpPost("inventories/getbyinventoryId")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<InventoryGetByInventoryIdRS>), 200)]
		public InventoryGetByInventoryIdRS InventoryGetByInventoryId([FromBody] InventoryGetByInventoryIdRQ inventoryGetByInventoryIdRQ, CancellationToken cancellationToken)
		{
			return _inventories.InventoryGetByInventoryIdAsync(inventoryGetByInventoryIdRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Inventory Upd Status request
		/// </summary>
		/// <param name="inventoryUpdStatusRQ">Inventory Upd Status Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Inventory Upd Status api response</returns>
		[HttpPost("inventories/updstatus")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<InventoryUpdStatusRS>), 200)]
		public InventoryUpdStatusRS InventoryUpdStatus([FromBody] InventoryUpdStatusRQ inventoryUpdStatusRQ, CancellationToken cancellationToken)
		{
			return _inventories.InventoryUpdStatusAsync(inventoryUpdStatusRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Inventory Upd Device request
		/// </summary>
		/// <param name="inventoryUpdDeviceRQ">Inventory Upd Device Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Inventory Upd Device api response</returns>
		[HttpPost("inventories/upddevice")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<InventoryUpdDeviceRS>), 200)]
		public InventoryUpdDeviceRS InventoryUpdDevice([FromBody] InventoryUpdDeviceRQ inventoryUpdDeviceRQ, CancellationToken cancellationToken)
		{
			return _inventories.InventoryUpdDeviceAsync(inventoryUpdDeviceRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Inventory Del request
		/// </summary>
		/// <param name="inventoryDelRQ">Inventory Del Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Inventory Del api response</returns>
		[HttpPost("inventories/del")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<InventoryDelRS>), 200)]
		public InventoryDelRS InventoryDel([FromBody] InventoryDelRQ inventoryDelRQ, CancellationToken cancellationToken)
		{
			return _inventories.InventoryDelAsync(inventoryDelRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Inventory Close request
		/// </summary>
		/// <param name="inventoryCloseRQ">Inventory Close Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Inventory Close api response</returns>
		[HttpPost("inventories/close")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<InventoryCloseRS>), 200)]
		public InventoryCloseRS InventoryClose([FromBody] InventoryCloseRQ inventoryCloseRQ, CancellationToken cancellationToken)
		{
			return _inventories.InventoryCloseAsync(inventoryCloseRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Inventory Get Ticket request
		/// </summary>
		/// <param name="inventoryGetTicketRQ">Inventory Get Ticket Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Inventory Get Ticket api response</returns>
		[HttpPost("inventories/getticket")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<InventoryGetTicketRS>), 200)]
		public InventoryGetTicketRS InventoryGetTicket([FromBody] InventoryGetTicketRQ inventoryGetTicketRQ, CancellationToken cancellationToken)
		{
			return _inventories.InventoryGetTicketAsync(inventoryGetTicketRQ).WaitAndResults();
		}
		#endregion
	}
}
