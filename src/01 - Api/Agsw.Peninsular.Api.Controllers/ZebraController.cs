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
		[HttpPost("zebra/entriesgetall")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<EntryGetAllRS>), 200)]
		public EntryGetAllRS EntriesGetAll([FromBody] EntryGetAllRQ entryGetAllRQ, CancellationToken cancellationToken)
		{
			var entries = new Entries();
			return entries.EntriesGetAllAsync(entryGetAllRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Pickings Get By Date request
		/// </summary>
		/// <param name="pickingGetByDateRQ">Pickings Get By Date Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Pickings Get By Date api response</returns>
		[HttpPost("zebra/pickingsgetbydate")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingGetByDateRS>), 200)]
		public PickingGetByDateRS PickingsGetByDate([FromBody] PickingGetByDateRQ pickingGetByDateRQ, CancellationToken cancellationToken)
		{
			var pickings = new Pickings();
			return pickings.PickingsGetByDateAsync(pickingGetByDateRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Pickings Get By Date Range request
		/// </summary>
		/// <param name="pickingGetByDateRangeRQ">Pickings Get By Date Range Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Pickings Get By Date Range api response</returns>
		[HttpPost("zebra/pickingsgetbydaterange")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingGetByDateRangeRS>), 200)]
		public PickingGetByDateRangeRS PickingsGetByDateRange([FromBody] PickingGetByDateRangeRQ pickingGetByDateRangeRQ, CancellationToken cancellationToken)
		{
			var pickings = new Pickings();
			return pickings.PickingsGetByDateRangeAsync(pickingGetByDateRangeRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Pickings Get Available request
		/// </summary>
		/// <param name="pickingGetAvailableRQ">Pickings Get Available Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Pickings Get Available api response</returns>
		[HttpPost("zebra/pickingsgetavailable")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingGetAvailableRS>), 200)]
		public PickingGetAvailableRS PickingsGetAvailable([FromBody] PickingGetAvailableRQ pickingGetAvailableRQ, CancellationToken cancellationToken)
		{
			var pickings = new Pickings();
			return pickings.PickingsGetAvailableAsync(pickingGetAvailableRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Pickings Get Pictures request
		/// </summary>
		/// <param name="pickingGetPicturesRQ">Pickings Get Pictures Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Pickings Get Pictures api response</returns>
		[HttpPost("zebra/pickingsgetpictures")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingGetPicturesRS>), 200)]
		public PickingGetPicturesRS PickingsGetPictures([FromBody] PickingGetPicturesRQ pickingGetPicturesRQ, CancellationToken cancellationToken)
		{
			var pickings = new Pickings();
			return pickings.PickingsGetPicturesAsync(pickingGetPicturesRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Pickings Get Picture request
		/// </summary>
		/// <param name="pickingGetPictureRQ">Pickings Get Picture Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Pickings Get Picture api response</returns>
		[HttpPost("zebra/pickingsgetpicture")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingGetPictureRS>), 200)]
		public PickingGetPictureRS PickingsGetPicture([FromBody] PickingGetPictureRQ pickingGetPictureRQ, CancellationToken cancellationToken)
		{
			var pickings = new Pickings();
			return pickings.PickingsGetPictureAsync(pickingGetPictureRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Pickings Set Picture request
		/// </summary>
		/// <param name="pickingSetPictureRQ">Pickings Set Picture Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Pickings Set Picture api response</returns>
		[HttpPost("zebra/pickingssetpicture")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingSetPictureRS>), 200)]
		public PickingSetPictureRS PickingsSetPicture([FromBody] PickingSetPictureRQ pickingSetPictureRQ, CancellationToken cancellationToken)
		{
			var pickings = new Pickings();
			return pickings.PickingsSetPictureAsync(pickingSetPictureRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Pickings Get Logs request
		/// </summary>
		/// <param name="pickingGetLogsRQ">Pickings Get Logs Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Pickings Get Logs api response</returns>
		[HttpPost("zebra/pickingsgetlogs")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingGetLogsRS>), 200)]
		public PickingGetLogsRS PickingsGetLogs([FromBody] PickingGetLogsRQ pickingGetLogsRQ, CancellationToken cancellationToken)
		{
			var pickings = new Pickings();
			return pickings.PickingsGetLogsAsync(pickingGetLogsRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Pickings Add request
		/// </summary>
		/// <param name="pickingAddRQ">Pickings Add Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Pickings Add api response</returns>
		[HttpPost("zebra/pickingsadd")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingAddRS>), 200)]
		public PickingAddRS PickingsAdd([FromBody] PickingAddRQ pickingAddRQ, CancellationToken cancellationToken)
		{
			var pickings = new Pickings();
			return pickings.PickingsAddAsync(pickingAddRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Pickings Upd Status request
		/// </summary>
		/// <param name="pickingUpdStatusRQ">Pickings Upd Status Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Pickings Upd Status api response</returns>
		[HttpPost("zebra/pickingsupdstatus")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingUpdStatusRS>), 200)]
		public PickingUpdStatusRS PickingsUpdStatus([FromBody] PickingUpdStatusRQ pickingUpdStatusRQ, CancellationToken cancellationToken)
		{
			var pickings = new Pickings();
			return pickings.PickingsUpdStatusAsync(pickingUpdStatusRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Pickings Upd Device request
		/// </summary>
		/// <param name="pickingUpdDeviceRQ">Pickings Upd Device Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Pickings Upd Device api response</returns>
		[HttpPost("zebra/pickingsupddevice")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingUpdDeviceRS>), 200)]
		public PickingUpdDeviceRS PickingsDeviceStatus([FromBody] PickingUpdDeviceRQ pickingUpdDeviceRQ, CancellationToken cancellationToken)
		{
			var pickings = new Pickings();
			return pickings.PickingsUpdDeviceAsync(pickingUpdDeviceRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Pickings Del request
		/// </summary>
		/// <param name="pickingDelRQ">Pickings Del Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Pickings Del api response</returns>
		[HttpPost("zebra/pickingsdel")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingDelRS>), 200)]
		public PickingDelRS PickingsDel([FromBody] PickingDelRQ pickingDelRQ, CancellationToken cancellationToken)
		{
			var pickings = new Pickings();
			return pickings.PickingsDelAsync(pickingDelRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Pickings Close request
		/// </summary>
		/// <param name="pickingCloseRQ">Pickings Close Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Pickings Close api response</returns>
		[HttpPost("zebra/pickingsclose")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingCloseRS>), 200)]
		public PickingCloseRS PickingsClose([FromBody] PickingCloseRQ pickingCloseRQ, CancellationToken cancellationToken)
		{
			var pickings = new Pickings();
			return pickings.PickingsCloseAsync(pickingCloseRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Deliveries Get By Cono request
		/// </summary>
		/// <param name="deliveryGetByConoRQ">DeliveriesGet By Cono Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>DeliveriesGet By Cono api response</returns>
		[HttpPost("zebra/deliveriesgetbycono")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<DeliveryGetByConoRS>), 200)]
		public DeliveryGetByConoRS DeliveriesGetByCono([FromBody] DeliveryGetByConoRQ deliveryGetByConoRQ, CancellationToken cancellationToken)
		{
			var deliveries = new Deliveries();
			return deliveries.DeliveriesGetByConoAsync(deliveryGetByConoRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Deliveries Get By Picking request
		/// </summary>
		/// <param name="deliveryGetByPickingRQ">DeliveriesGet By Picking Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>DeliveriesGet By Picking api response</returns>
		[HttpPost("zebra/deliveriesgetbypicking")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<DeliveryGetByPickingRS>), 200)]
		public DeliveryGetByPickingRS DeliveriesGetByPicking([FromBody] DeliveryGetByPickingRQ deliveryGetByPickingRQ, CancellationToken cancellationToken)
		{
			var deliveries = new Deliveries();
			return deliveries.DeliveriesGetByPickingAsync(deliveryGetByPickingRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Deliveries Add request
		/// </summary>
		/// <param name="deliveryAddRQ">Deliveries Add Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Deliveries Add api response</returns>
		[HttpPost("zebra/deliveriesadd")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<DeliveryAddRS>), 200)]
		public DeliveryAddRS DeliveriesAdd([FromBody] DeliveryAddRQ deliveryAddRQ, CancellationToken cancellationToken)
		{
			var deliveries = new Deliveries();
			return deliveries.DeliveriesAddAsync(deliveryAddRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Deliveries Del By Picking Delivery request
		/// </summary>
		/// <param name="deliveryDelByPickingDeliveryRQ">Deliveries Del By Picking Delivery Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Deliveries Del By Picking Delivery api response</returns>
		[HttpPost("zebra/deliveriesdelbypickingdelivery")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<DeliveryDelByPickingDeliveryRS>), 200)]
		public DeliveryDelByPickingDeliveryRS DeliveriesDelByPicking([FromBody] DeliveryDelByPickingDeliveryRQ deliveryDelByPickingDeliveryRQ, CancellationToken cancellationToken)
		{
			var deliveries = new Deliveries();
			return deliveries.DeliveriesDelByPickingDeliveryAsync(deliveryDelByPickingDeliveryRQ).WaitAndResults();
		}
		#endregion
	}
}
