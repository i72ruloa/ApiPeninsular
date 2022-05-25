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

namespace Agsw.Peninsular.Api.Controllers
{
	/// <inheritdoc />
	/// <summary>
	/// Requirements Controller
	/// </summary>
	public class RequirementsController : ApiController
	{
		private static readonly RequirementsControllerSettings Settings = Core.GetSettings<RequirementsControllerSettings>();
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
		}
		#endregion

		#region Request/Response methods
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
			var extensions = new Extensions();
			return extensions.ListGetAllAsync(listGetAllRQ).WaitAndResults();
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
			var extensions = new Extensions();
			return extensions.ListGetByIdAsync(listGetByIdRQ).WaitAndResults();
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
			var extensions = new Extensions();
			return extensions.ListNewAsync(listAddRQ).WaitAndResults();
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
			var extensions = new Extensions();
			return extensions.ListUpdAsync(listUpdRQ).WaitAndResults();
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
			var extensions = new Extensions();
			return extensions.ListDelAsync(listDelRQ).WaitAndResults();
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
			var extensions = new Extensions();
			return extensions.ListValueGetByIdAsync(listValueGetByIdRQ).WaitAndResults();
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
			var extensions = new Extensions();
			return extensions.ListValueUpdAsync(listValueUpdRQ).WaitAndResults();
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
			var extensions = new Extensions();
			return extensions.ExtensionGetAllAsync(extensionGetAllRQ).WaitAndResults();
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
			var extensions = new Extensions();
			return extensions.ExtensionGetByIdAsync(extensionGetByIdRQ).WaitAndResults();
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
			var extensions = new Extensions();
			return extensions.ExtensionAddAsync(extensionAddRQ).WaitAndResults();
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
			var extensions = new Extensions();
			return extensions.ExtensionUpdAsync(extensionUpdRQ).WaitAndResults();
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
			var extensions = new Extensions();
			return extensions.ExtensionDelAsync(extensionDelRQ).WaitAndResults();
		}
		#endregion
	}
}
