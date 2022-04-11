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
using Agsw.Peninsular.Models.Zebra.Login;
using Agsw.Peninsular.Business;
using Agsw.Peninsular.Business.Zebra;
using Agsw.Peninsular.Models.Zebra.Entries;
using Agsw.Peninsular.Models.Zebra.Pickings;
using Agsw.Peninsular.Models.Zebra.Deliveries;

namespace Agsw.Peninsular.Api.Controllers
{
	/// <inheritdoc />
	/// <summary>
	/// Zebra Controller
	/// </summary>
	public class ZebraController : ApiController
	{
		private static readonly ZebraControllerSettings Settings = Core.GetSettings<ZebraControllerSettings>();
		#region Nested Types
		internal class ZebraControllerSettings : ApiControllerContainerSettings
		{
			public ZebraControllerSettings()
			{
				QueueName = "Agsw.Peninsular.Zebra.Business.Service";
				CacheName = "Agsw.Peninsular.Api.Cache.Data";
				CachePrefix = "Zebra";
				EnableResponse = true;
				CacheClientGroup = "Zebra";
			}
		}
		#endregion

		#region .ctor
		/// <inheritdoc />
		/// <summary>
		/// Zebra controller
		/// </summary>
		/// <param name="apiRequest">Api request instance</param>
		public ZebraController(IApiRequest apiRequest) : base(apiRequest)
		{
		}
		#endregion

		#region Request/Response methods
		/// <summary>
		/// Post Login request
		/// </summary>
		/// <param name="loginRQ">Login Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Login api response</returns>
		[HttpPost("zebra/login")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<LoginRS>), 200)]
		public LoginRS Login([FromBody] LoginRQ loginRQ, CancellationToken cancellationToken)
		{
			var security = new Security();
			return security.LoginAsync(loginRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Entries request
		/// </summary>
		/// <param name="entryGetAllRQ">Entries Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Entries api response</returns>
		[HttpPost("zebra/entries")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<EntryGetAllRS>), 200)]
		public EntryGetAllRS Entries([FromBody] EntryGetAllRQ entryGetAllRQ, CancellationToken cancellationToken)
		{
			var entries = new Entries();
			return entries.EntriesAsync(entryGetAllRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Pickings request
		/// </summary>
		/// <param name="pickingGetByDateRQ">Pickings Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Pickings api response</returns>
		[HttpPost("zebra/pickings")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingGetByDateRS>), 200)]
		public PickingGetByDateRS Entries([FromBody] PickingGetByDateRQ pickingGetByDateRQ, CancellationToken cancellationToken)
		{
			var pickings = new Pickings();
			return pickings.PickingsAsync(pickingGetByDateRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Deliveries request
		/// </summary>
		/// <param name="deliveryGetByConoRQ">Deliveries Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Deliveries api response</returns>
		[HttpPost("zebra/deliveries")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<DeliveryGetByConoRS>), 200)]
		public DeliveryGetByConoRS Deliveries([FromBody] DeliveryGetByConoRQ deliveryGetByConoRQ, CancellationToken cancellationToken)
		{
			var deliveries = new Deliveries();
			return deliveries.DeliveriesAsync(deliveryGetByConoRQ).WaitAndResults();
		}
		#endregion
	}
}
