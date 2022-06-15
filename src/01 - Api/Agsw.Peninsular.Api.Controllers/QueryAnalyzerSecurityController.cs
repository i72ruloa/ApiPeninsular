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
using Agsw.Peninsular.Models.QueryAnalyzer.Security;
using Agsw.Peninsular.Business.QueryAnalyzer;

namespace Agsw.Peninsular.Api.Controllers
{
	/// <inheritdoc />
	/// <summary>
	/// Requirements Controller
	/// </summary>
	public class QueryAnalyzerSecurityController : ApiController
	{
		private static readonly QueryAnalyzerSecurityControllerSettings Settings = Core.GetSettings<QueryAnalyzerSecurityControllerSettings>();

		#region Nested Types
		internal class QueryAnalyzerSecurityControllerSettings : ApiControllerContainerSettings
		{
			public QueryAnalyzerSecurityControllerSettings()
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
		public QueryAnalyzerSecurityController(IApiRequest apiRequest) : base(apiRequest)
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
		[HttpPost("queryanalyzer/login")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<LoginRS>), 200)]
		public LoginRS Login([FromBody] LoginRQ loginRQ, CancellationToken cancellationToken)
		{
			var security = new Security();
			return security.LoginAsync(loginRQ).WaitAndResults();
		}

		/// <summary>
		/// Post Change Password request
		/// </summary>
		/// <param name="changePasswordRQ">Change Password Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Login api response</returns>
		[HttpPost("queryanalyzer/changepassword")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<ChangePasswordRS>), 200)]
		public ChangePasswordRS ChangePassword([FromBody] ChangePasswordRQ changePasswordRQ, CancellationToken cancellationToken)
		{
			var security = new Security();
			return security.ChangePasswordAsync(changePasswordRQ).WaitAndResults();
		}
		#endregion
	}
}
