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
using Agsw.Peninsular.Models.Masters;
using Agsw.Peninsular.Business.Masters;
using Agsw.Peninsular.Models.Utils;

namespace Agsw.Peninsular.Api.Controllers
{
	/// <inheritdoc />
	/// <summary>
	/// Masters Controller
	/// </summary>
	public class MastersController : ApiController
	{
		private static readonly MastersControllerSettings Settings = Core.GetSettings<MastersControllerSettings>();
		private Masters _masters;

		#region Nested Types
		internal class MastersControllerSettings : ApiControllerContainerSettings
		{
			public MastersControllerSettings()
			{
				QueueName = "Agsw.Peninsular.Masters.Business.Service";
				CacheName = "Agsw.Peninsular.Api.Cache.Data";
				CachePrefix = "Masters";
				EnableResponse = true;
				CacheClientGroup = "Masters";
			}
		}
		#endregion

		#region .ctor
		/// <inheritdoc />
		/// <summary>
		/// Masters controller
		/// </summary>
		/// <param name="apiRequest">Api request instance</param>
		public MastersController(IApiRequest apiRequest) : base(apiRequest)
		{
			_masters = new Masters();
		}
		#endregion

		#region Request/Response methods
		/// <summary>
		/// Post Inventory Get All request
		/// </summary>
		/// <param name="warehouseGetAllRQ">Inventory Get All Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Inventory Get All api response</returns>
		[HttpPost("masters/warehousesgetall")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<WarehouseGetAllRS>), 200)]
		public WarehouseGetAllRS WarehouseGetAll([FromBody] WarehouseGetAllRQ warehouseGetAllRQ, CancellationToken cancellationToken)
		{
			return _masters.WarehouseGetAllAsync(warehouseGetAllRQ);
		}
		#endregion

		#region Request/Response methods
		/// <summary>
		/// Post Inventory Get All request
		/// </summary>
		/// <param name="listItemGetAllRQ"></param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Inventory Get All api response</returns>
		[HttpPost("masters/ticketgetall")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<WarehouseGetAllRS>), 200)]
		public ListItemRS ticketGetAllRQ([FromBody] ListItemRQ listItemGetAllRQ, CancellationToken cancellationToken)
		{
			return _masters.InventoryGetTicket(listItemGetAllRQ);
		}
		#endregion
	}
}
