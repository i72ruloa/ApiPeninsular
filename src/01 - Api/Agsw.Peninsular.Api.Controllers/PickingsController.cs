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
using Agsw.Peninsular.Models.Pickings.Orders;
using Agsw.Peninsular.Business.Pickings;

namespace Agsw.Peninsular.Api.Controllers
{
	/// <inheritdoc />
	/// <summary>
	/// Inventories Controller
	/// </summary>
	public class PickingsController : ApiController
	{
		private static readonly PickingsControllerSettings Settings = Core.GetSettings<PickingsControllerSettings>();
		private Orders _orders;


		#region Nested Types
		internal class PickingsControllerSettings : ApiControllerContainerSettings
		{
			public PickingsControllerSettings()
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
		public PickingsController(IApiRequest apiRequest) : base(apiRequest)
		{
			_orders = new Orders();
		}
		#endregion

		#region Request/Response methods
		/// <summary>
		/// Post Inventory New request
		/// </summary>
		/// <param name="orderGetByConoWhloRQ">Inventory New Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Inventory New api response</returns>
		[HttpPost("Pickings/ordersgetbyconowhlo")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<OrderGetByConoWhloRS>), 200)]
		public OrderGetByConoWhloRS OrdersGetByConoWhlo([FromBody] OrderGetByConoWhloRQ orderGetByConoWhloRQ, CancellationToken cancellationToken)
		{
			return _orders.OrdersGetByConoWhloAsync(orderGetByConoWhloRQ).WaitAndResults();
		}

		#endregion
	}
}
