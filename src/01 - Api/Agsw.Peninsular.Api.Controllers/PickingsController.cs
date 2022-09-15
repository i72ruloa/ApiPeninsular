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
using Agsw.Peninsular.Business.Pickings;
using Agsw.Peninsular.Models.Pickings;

namespace Agsw.Peninsular.Api.Controllers
{
	/// <inheritdoc />
	/// <summary>
	/// Pickings Controller
	/// </summary>
	public class PickingsController : ApiController
	{
		private static readonly PickingsControllerSettings Settings = Core.GetSettings<PickingsControllerSettings>();
		private Pickings _pickings;


		#region Nested Types
		internal class PickingsControllerSettings : ApiControllerContainerSettings
		{
			public PickingsControllerSettings()
			{
				QueueName = "Agsw.Peninsular.Pickings.Business.Service";
				CacheName = "Agsw.Peninsular.Api.Cache.Data";
				CachePrefix = "Pickings";
				EnableResponse = true;
				CacheClientGroup = "Pickings";
			}
		}
		#endregion

		#region .ctor
		/// <inheritdoc />
		/// <summary>
		/// Pickings controller
		/// </summary>
		/// <param name="apiRequest">Api request instance</param>
		public PickingsController(IApiRequest apiRequest) : base(apiRequest)
		{
			_pickings = new Pickings();
		}
		#endregion

		#region Request/Response methods
		/// <summary>
		/// Post Picking New request
		/// </summary>
		/// <param name="pickingNewRQ">Picking New Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Picking New api response</returns>
		[HttpPost("pickings/new")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingNewRS>), 200)]
		public PickingNewRS PickingNew([FromBody] PickingNewRQ pickingNewRQ, CancellationToken cancellationToken)
		{
			return _pickings.PickingNewAsync(pickingNewRQ).WaitAndResults();
		}


		/// <summary>
		/// Post Picking Get All request
		/// </summary>
		/// <param name="pickingGetAllRQ">Picking Get All Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Picking Get All api response</returns>
		[HttpPost("pickings/getall")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingGetAllRS>), 200)]
		public PickingGetAllRS PickingGetAll([FromBody] PickingGetAllRQ pickingGetAllRQ, CancellationToken cancellationToken)
		{
			return _pickings.PickingGetAllAsync(pickingGetAllRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Picking Get By Date request
		/// </summary>
		/// <param name="pickingGetByDateRQ">Picking Get By Date Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Picking Get By Date api response</returns>
		[HttpPost("pickings/getbydate")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingGetByDateRS>), 200)]
		public PickingGetByDateRS PickingByDate([FromBody] PickingGetByDateRQ pickingGetByDateRQ, CancellationToken cancellationToken)
		{
			return _pickings.PickingGetByDateAsync(pickingGetByDateRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Picking Get By Date Range request
		/// </summary>
		/// <param name="pickingGetByDateRangeRQ">Picking Get By Date Range Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Picking Get By Date Range api response</returns>
		[HttpPost("pickings/getbydaterange")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingGetByDateRangeRS>), 200)]
		public PickingGetByDateRangeRS PickingByDateRange([FromBody] PickingGetByDateRangeRQ pickingGetByDateRangeRQ, CancellationToken cancellationToken)
		{
			return _pickings.PickingGetByDateRangeAsync(pickingGetByDateRangeRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Picking Get Available request
		/// </summary>
		/// <param name="pickingGetAvailableRQ">Picking Get Available Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Picking Get Available api response</returns>
		[HttpPost("pickings/getavailable")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingGetAvailableRS>), 200)]
		public PickingGetAvailableRS PickingGetAvailable([FromBody] PickingGetAvailableRQ pickingGetAvailableRQ, CancellationToken cancellationToken)
		{
			return _pickings.PickingGetAvailableAsync(pickingGetAvailableRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Picking Get By PickingId request
		/// </summary>
		/// <param name="pickingGetByPickingIdRQ">Picking Get By PickingId Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Picking Get By PickingId api response</returns>
		[HttpPost("pickings/getbypickingId")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingGetByPickingIdRS>), 200)]
		public PickingGetByPickingIdRS PickingGetByPickingId([FromBody] PickingGetByPickingIdRQ pickingGetByPickingIdRQ, CancellationToken cancellationToken)
		{
			return _pickings.PickingGetByPickingIdAsync(pickingGetByPickingIdRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Picking Upd Status request
		/// </summary>
		/// <param name="pickingUpdStatusRQ">Picking Upd Status Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Picking Upd Status api response</returns>
		[HttpPost("pickings/updstatus")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingUpdStatusRS>), 200)]
		public PickingUpdStatusRS PickingUpdStatus([FromBody] PickingUpdStatusRQ pickingUpdStatusRQ, CancellationToken cancellationToken)
		{
			return _pickings.PickingUpdStatusAsync(pickingUpdStatusRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Picking Upd Device request
		/// </summary>
		/// <param name="pickingUpdDeviceRQ">Picking Upd Device Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Picking Upd Device api response</returns>
		[HttpPost("pickings/upddevice")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingUpdDeviceRS>), 200)]
		public PickingUpdDeviceRS PickingUpdDevice([FromBody] PickingUpdDeviceRQ pickingUpdDeviceRQ, CancellationToken cancellationToken)
		{
			return _pickings.PickingUpdDeviceAsync(pickingUpdDeviceRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Picking Del request
		/// </summary>
		/// <param name="pickingDelRQ">Picking Del Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Picking Del api response</returns>
		[HttpPost("pickings/del")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingDelRS>), 200)]
		public PickingDelRS PickingDel([FromBody] PickingDelRQ pickingDelRQ, CancellationToken cancellationToken)
		{
			return _pickings.PickingDelAsync(pickingDelRQ).WaitAndResults();
		}

		///// <summary>
		///// Post Picking Close request
		///// </summary>
		///// <param name="pickingCloseRQ">Picking Close Api request model</param>
		///// <param name="cancellationToken">Cancellation token</param>
		///// <returns>Picking Close api response</returns>
		//[HttpPost("pickings/close")]
		//[ApiExplorerSettings(GroupName = "v1")]
		//[FormatFilter]
		//[ProducesResponseType(typeof(ApiResponse<PickingCloseRS>), 200)]
		//public PickingCloseRS PickingClose([FromBody] PickingCloseRQ pickingCloseRQ, CancellationToken cancellationToken)
		//{
		//	return _pickings.PickingCloseAsync(pickingCloseRQ).WaitAndResults();
		//}

		///// <summary>
		///// Post Picking Get Ticket request
		///// </summary>
		///// <param name="pickingGetTicketRQ">Picking Get Ticket Api request model</param>
		///// <param name="cancellationToken">Cancellation token</param>
		///// <returns>Picking Get Ticket api response</returns>
		//[HttpPost("pickings/getticket")]
		//[ApiExplorerSettings(GroupName = "v1")]
		//[FormatFilter]
		//[ProducesResponseType(typeof(ApiResponse<PickingGetTicketRS>), 200)]
		//public PickingGetTicketRS PickingGetTicket([FromBody] PickingGetTicketRQ pickingGetTicketRQ, CancellationToken cancellationToken)
		//{
		//	return _pickings.PickingGetTicketAsync(pickingGetTicketRQ).WaitAndResults();
		//}


		/// <summary>
		/// Post Picking Customer Del request
		/// </summary>
		/// <param name="pickingCustomerDelRQ">Picking Customer Del Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Picking Customer Del api response</returns>
		[HttpPost("pickings/customerdel")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<PickingCustomerDelRS>), 200)]
		public PickingCustomerDelRS PickingCustomerDel([FromBody] PickingCustomerDelRQ pickingCustomerDelRQ, CancellationToken cancellationToken)
		{
			return _pickings.PickingCustomerDelAsync(pickingCustomerDelRQ).WaitAndResults();
		}


		/// <summary>
		/// Post Orders Get By Cono Whlo request
		/// </summary>
		/// <param name="orderGetByConoWhloRQ">Orders Get By Cono Whlo Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Orders Get By Cono Whlo api response</returns>
		[HttpPost("pickings/ordersgetbyconowhlo")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<OrderGetByConoWhloRS>), 200)]
		public OrderGetByConoWhloRS OrdersGetByConoWhlo([FromBody] OrderGetByConoWhloRQ orderGetByConoWhloRQ, CancellationToken cancellationToken)
		{
			return _pickings.OrdersGetByConoWhloAsync(orderGetByConoWhloRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Orders Add request
		/// </summary>
		/// <param name="orderAddRQ">Orders Add Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Orders Add api response</returns>
		[HttpPost("pickings/ordersadd")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<OrderAddRS>), 200)]
		public OrderAddRS OrdersAdd([FromBody] OrderAddRQ orderAddRQ, CancellationToken cancellationToken)
		{
			return _pickings.OrderAddAsync(orderAddRQ).WaitAndResults();
		}
		#endregion
	}
}
