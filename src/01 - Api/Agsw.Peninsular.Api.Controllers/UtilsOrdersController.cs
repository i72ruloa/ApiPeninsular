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
using Agsw.Peninsular.Models.Utils;
using Agsw.Peninsular.Business.Utils;

namespace Agsw.Peninsular.Api.Controllers
{
	/// <inheritdoc />
	/// <summary>
	/// BatchOrders Controller
	/// </summary>
	public class UtilsOrdersController : ApiController
	{
		private static readonly BatchOrdersControllerSettings Settings = Core.GetSettings<BatchOrdersControllerSettings>();
		#region Nested Types
		internal class BatchOrdersControllerSettings : ApiControllerContainerSettings
		{
			public BatchOrdersControllerSettings()
			{
				QueueName = "Agsw.Peninsular.BatchOrders.Business.Service";
				CacheName = "Agsw.Peninsular.Api.Cache.Data";
				CachePrefix = "UtilsOrder";
				EnableResponse = true;
				CacheClientGroup = "UtilsOrder";
			}
		}
		#endregion

		#region .ctor
		/// <inheritdoc />
		/// <summary>
		/// BatchOrders controller
		/// </summary>
		/// <param name="apiRequest">Api request instance</param>
		public UtilsOrdersController(IApiRequest apiRequest) : base(apiRequest)
		{
		}
		#endregion

		#region Request/Response methods
		/// <summary>
		/// Post Batch Orders request
		/// </summary>
		/// <param name="updateOOlineRQ"></param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Batch Orders api response</returns>
		[HttpPost("utilsorders")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<UpdateOOlineRS>), 200)]
		public UpdateOOlineRS UpdateOoline ([FromBody] UpdateOOlineRQ updateOOlineRQ, CancellationToken cancellationToken)
		{
			var update = new UpdateOrders();
			return update.UpdateOrder(updateOOlineRQ);
		}
		#endregion
	}
}
