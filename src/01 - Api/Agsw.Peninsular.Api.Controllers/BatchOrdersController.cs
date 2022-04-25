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
using Agsw.Peninsular.Models.BatchOrders;
using Agsw.Peninsular.Business.BatchOrders;

namespace Agsw.Peninsular.Api.Controllers
{
	/// <inheritdoc />
	/// <summary>
	/// BatchOrders Controller
	/// </summary>
	public class BatchOrdersController : ApiController
	{
		private static readonly BatchOrdersControllerSettings Settings = Core.GetSettings<BatchOrdersControllerSettings>();
		#region Nested Types
		internal class BatchOrdersControllerSettings : ApiControllerContainerSettings
		{
			public BatchOrdersControllerSettings()
			{
				QueueName = "Agsw.Peninsular.BatchOrders.Business.Service";
				CacheName = "Agsw.Peninsular.Api.Cache.Data";
				CachePrefix = "BatchOrders";
				EnableResponse = true;
				CacheClientGroup = "BatchOrders";
			}
		}
		#endregion

		#region .ctor
		/// <inheritdoc />
		/// <summary>
		/// BatchOrders controller
		/// </summary>
		/// <param name="apiRequest">Api request instance</param>
		public BatchOrdersController(IApiRequest apiRequest) : base(apiRequest)
		{
		}
		#endregion

		#region Request/Response methods
		/// <summary>
		/// Post Batch Orders request
		/// </summary>
		/// <param name="batchOrdersRQ">Batch Orders Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Batch Orders api response</returns>
		[HttpPost("batchorders")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<BatchOrdersRS>), 200)]
		public BatchOrdersRS BatchOrders([FromBody] BatchOrdersRQ batchOrdersRQ, CancellationToken cancellationToken)
		{
			var queues = Queues.GetInstance();
			var BatchOrders = new BatchOrders();
            queues.BatchOrders.Enqueue(batchOrdersRQ);
			return BatchOrders.BatchOrdersAsync(batchOrdersRQ).WaitAndResults();
		}
		#endregion
	}
}
