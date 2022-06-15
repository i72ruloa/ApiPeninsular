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
using Agsw.Peninsular.Models.QueryAnalyzer.Users;

namespace Agsw.Peninsular.Api.Controllers
{
	/// <inheritdoc />
	/// <summary>
	/// Requirements Controller
	/// </summary>
	public class QueryAnalyzerUsersController : ApiController
	{
		private static readonly QueryAnalyzerUsersControllerSettings Settings = Core.GetSettings<QueryAnalyzerUsersControllerSettings>();
		private Users _users;

		#region Nested Types
		internal class QueryAnalyzerUsersControllerSettings : ApiControllerContainerSettings
		{
			public QueryAnalyzerUsersControllerSettings()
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
		public QueryAnalyzerUsersController(IApiRequest apiRequest) : base(apiRequest)
		{
			_users = new Users();
		}
		#endregion

		#region Request/Response methods
		/// <summary>
		/// Post User GetAll request
		/// </summary>
		/// <param name="userGetAllRQ">User GetAll Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>User GetAll api response</returns>
		[HttpPost("usersgetall")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<UserGetAllRS>), 200)]
		public UserGetAllRS UserGetAll([FromBody] UserGetAllRQ userGetAllRQ, CancellationToken cancellationToken)
		{
			return _users.UserGetAllAsync(userGetAllRQ).WaitAndResults();
		}

		/// <summary>
		/// Post User GetById request
		/// </summary>
		/// <param name="userGetByIdRQ">User GetById Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>User GetById api response</returns>
		[HttpPost("usersgetbyid")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<UserGetByIdRS>), 200)]
		public UserGetByIdRS UserGetById([FromBody] UserGetByIdRQ userGetByIdRQ, CancellationToken cancellationToken)
		{
			return _users.UserGetByIdAsync(userGetByIdRQ).WaitAndResults();
		}

		/// <summary>
		/// Post User Add request
		/// </summary>
		/// <param name="userAddRQ">User Add Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>User GetById api response</returns>
		[HttpPost("usersadd")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<UserAddRS>), 200)]
		public UserAddRS UserAdd([FromBody] UserAddRQ userAddRQ, CancellationToken cancellationToken)
		{
			return _users.UserAddAsync(userAddRQ).WaitAndResults();
		}

		/// <summary>
		/// Post User Upd request
		/// </summary>
		/// <param name="userUpdRQ">User Upd Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>User GetById api response</returns>
		[HttpPost("usersupd")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<UserUpdRS>), 200)]
		public UserUpdRS UserUpd([FromBody] UserUpdRQ userUpdRQ, CancellationToken cancellationToken)
		{
			return _users.UserUpdAsync(userUpdRQ).WaitAndResults();
		}

		/// <summary>
		/// Post User Del request
		/// </summary>
		/// <param name="userDelRQ">User Del Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>User GetById api response</returns>
		[HttpPost("usersdel")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<UserDelRS>), 200)]
		public UserDelRS UserDel([FromBody] UserDelRQ userDelRQ, CancellationToken cancellationToken)
		{
			return _users.UserDelAsync(userDelRQ).WaitAndResults();
		}

		/// <summary>
		/// Post User Set Password request
		/// </summary>
		/// <param name="userSetPasswordRQ">User SetPassword Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>User GetById api response</returns>
		[HttpPost("userssetpassword")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<UserSetPasswordRS>), 200)]
		public UserSetPasswordRS UserSetPassword([FromBody] UserSetPasswordRQ userSetPasswordRQ, CancellationToken cancellationToken)
		{
			return _users.UserSetPasswordAsync(userSetPasswordRQ).WaitAndResults();
		}

		///// <summary>
		///// Post User Groups GetById request
		///// </summary>
		///// <param name="userGroupGetByIdRQ">User GetById Api request model</param>
		///// <param name="cancellationToken">Cancellation token</param>
		///// <returns>User GetById api response</returns>
		//[HttpPost("usergroupsgetbyid")]
		//[ApiExplorerSettings(GroupName = "v1")]
		//[FormatFilter]
		//[ProducesResponseType(typeof(ApiResponse<UserGroupGetByIdRS>), 200)]
		//public UserGroupGetByIdRS UserGroupsGetById([FromBody] UserGroupGetByIdRQ userGroupGetByIdRQ, CancellationToken cancellationToken)
		//{
		//	var users = new Users();
		//	return users.UserGroupGetByIdAsync(userGroupGetByIdRQ).WaitAndResults();
		//}

		///// <summary>
		///// Post User Groups Upd request
		///// </summary>
		///// <param name="userGroupUpdRQ">User Groups Upd Api request model</param>
		///// <param name="cancellationToken">Cancellation token</param>
		///// <returns>User GetById api response</returns>
		//[HttpPost("usergroupsupd")]
		//[ApiExplorerSettings(GroupName = "v1")]
		//[FormatFilter]
		//[ProducesResponseType(typeof(ApiResponse<UserGroupUpdRS>), 200)]
		//public UserGroupUpdRS UserGroupUpd([FromBody] UserGroupUpdRQ userGroupUpdRQ, CancellationToken cancellationToken)
		//{
		//	var users = new Users();
		//	return users.UserGroupUpdAsync(userGroupUpdRQ).WaitAndResults();
		//}

		///// <summary>
		///// Post User Queries GetById request
		///// </summary>
		///// <param name="userQueryGetByIdRQ">User GetById Api request model</param>
		///// <param name="cancellationToken">Cancellation token</param>
		///// <returns>User GetById api response</returns>
		//[HttpPost("userqueriesgetbyid")]
		//[ApiExplorerSettings(GroupName = "v1")]
		//[FormatFilter]
		//[ProducesResponseType(typeof(ApiResponse<UserQueryGetByIdRS>), 200)]
		//public UserQueryGetByIdRS UserQueriesGetById([FromBody] UserQueryGetByIdRQ userQueryGetByIdRQ, CancellationToken cancellationToken)
		//{
		//	var users = new Users();
		//	return users.UserQueryGetByIdAsync(userQueryGetByIdRQ).WaitAndResults();
		//}

		///// <summary>
		///// Post User Queries Upd request
		///// </summary>
		///// <param name="userQueryUpdRQ">User Queries Upd Api request model</param>
		///// <param name="cancellationToken">Cancellation token</param>
		///// <returns>User GetById api response</returns>
		//[HttpPost("userqueriesupd")]
		//[ApiExplorerSettings(GroupName = "v1")]
		//[FormatFilter]
		//[ProducesResponseType(typeof(ApiResponse<UserQueryUpdRS>), 200)]
		//public UserQueryUpdRS UserQueryUpd([FromBody] UserQueryUpdRQ userQueryUpdRQ, CancellationToken cancellationToken)
		//{
		//	var users = new Users();
		//	return users.UserQueryUpdAsync(userQueryUpdRQ).WaitAndResults();
		//}

		/// <summary>
		/// Post User Authorizations GetById request
		/// </summary>
		/// <param name="userAuthorizationGetByIdRQ">User GetById Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>User GetById api response</returns>
		[HttpPost("userauthorizationsgetbyid")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<UserAuthorizationGetByIdRS>), 200)]
		public UserAuthorizationGetByIdRS UserAuthorizationsGetById([FromBody] UserAuthorizationGetByIdRQ userAuthorizationGetByIdRQ, CancellationToken cancellationToken)
		{
			var users = new Users();
			return users.UserAuthorizationGetByIdAsync(userAuthorizationGetByIdRQ).WaitAndResults();
		}

		/// <summary>
		/// Post User Authorizations Upd request
		/// </summary>
		/// <param name="userAuthorizationUpdRQ">User Authorizations Upd Api request model</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>User GetById api response</returns>
		[HttpPost("userauthorizationsupd")]
		[ApiExplorerSettings(GroupName = "v1")]
		[FormatFilter]
		[ProducesResponseType(typeof(ApiResponse<UserAuthorizationUpdRS>), 200)]
		public UserAuthorizationUpdRS UserAuthorizationUpd([FromBody] UserAuthorizationUpdRQ userAuthorizationUpdRQ, CancellationToken cancellationToken)
		{
			var users = new Users();
			return users.UserAuthorizationUpdAsync(userAuthorizationUpdRQ).WaitAndResults();
		}
		#endregion
	}
}
