/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Api.Caches;
using Agsw.Peninsular.Api.Common;
using Agsw.Peninsular.Api.Common.Server;
using Agsw.Peninsular.Api.Common.Server.Configuration;
using Agsw.Peninsular.Api.Common.Server.Token;
using Agsw.Peninsular.Api.Common.Token;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using TWCore;
using TWCore.Diagnostics.Counters;
using TWCore.Serialization;

namespace Agsw.Peninsular.Api.Controllers
{
    /// <inheritdoc />
    /// <summary>
    /// Token Endpoint
    /// </summary>
    public class TokenController : Controller
    {
		private static readonly IntegerCounter ControllerRequestsCounter = Core.Counters.GetIntegerCounter("Api Controllers", "Token\\Requests");
		private static readonly IApiConfigurationLoader ConfigLoader;

        #region .ctor
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static TokenController()
        {
            ConfigLoader = Core.Injector.New<IApiConfigurationLoader>();
        }
		/// <summary>
		/// Token Endpoint
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public TokenController()
		{
			ControllerRequestsCounter.Increment();
		}
		#endregion

		/// <summary>
		/// Creates a new access token
		/// </summary>
		/// <param name="request">Token request object</param>
		/// <returns>Token response object</returns>
		/// <response code="200">Returns a token response object</response>
		//[HttpPost("token.{format}")]
        [HttpPost("token")]
        [ApiExplorerSettings(GroupName = "v1")]
        [FormatFilter]
        [ProducesResponseType(typeof(ApiResponse<TokenResponse>), 200)]
        public async Task<object> Post([FromBody] TokenRequest request)
        {
            if (request == null) {
				Core.Log.InfoDetail("Token Request was null");
                return ErrorMessages.TokenInvalidRequest;
			}
			Core.Log.InfoDetail("Token Request: " + request.SerializeToJson());


			if (string.IsNullOrWhiteSpace(request.Host) && Request.Headers.TryGetValue("Referer", out var referer))
                request.Host = referer;
            if (string.IsNullOrWhiteSpace(request.UserAgent) && Request.Headers.TryGetValue("User-Agent", out var userAgent))
                request.UserAgent = userAgent;
            if (string.IsNullOrWhiteSpace(request.IpAddress))
                request.IpAddress = HttpContext.Connection.RemoteIpAddress.ToString();

            if (string.IsNullOrWhiteSpace(request.Key))
                return ErrorMessages.AuthorizationNotFound;

            var configuration = ConfigLoader.Get();

            if (!configuration.Environments.TryGetValue(Core.EnvironmentName, out var apiEnvironment))
                return ErrorMessages.AuthorizationNotFound;

            if (!apiEnvironment.Authorizations.KeyAuthorizations.TryGetValue(request.Key, out var authorization))
                return ErrorMessages.TokenInvalidKey;

            if (!authorization.Enable)
                return ErrorMessages.AuthorizationDisabled;

            if (authorization.Schedules?.Any() == true)
            {
                var schedules = authorization.Schedules.Where(s => s.DaysOfWeek.HasFlag(GetToday())).ToArray();
                if (schedules.Length == 0)
                    return ErrorMessages.InvalidAccessBySchedule;
                else
                {
                    var currentTime = Core.Now.TimeOfDay;
                    if (!schedules.Any(s => s.StartTime <= currentTime && s.EndTime >= currentTime))
                        return ErrorMessages.InvalidAccessBySchedule;
                }
            }

            if (!request.CheckPhrase(authorization.Secret))
                return ErrorMessages.TokenInvalidRequest;

            if (authorization.ValidateHost && !authorization.Hosts.Contains("*") && !authorization.Hosts.Contains(request.Host))
                return ErrorMessages.TokenInvalidHost;
            
            if (authorization.ValidateMaxTokenPerDay)
            {
                var authTicketStorage = await AuthorizationCache.GetAuthorizationTicketAsync(authorization.Key).ConfigureAwait(false);
                AuthorizationTicket authTicket = null;
                if (authTicketStorage != null)
                    authTicket = authTicketStorage.Value as AuthorizationTicket;
                authTicket = authTicket ?? new AuthorizationTicket
                {
                    Name = authorization.Name,
                    Key = authorization.Key,
                    TokenCreationStartDate = DateTime.UtcNow
                };
                authTicket.TokenCreationLastDate = DateTime.UtcNow;
                var tCreation = authTicket.IncrementTokenCreation();
                await AuthorizationCache.SetAuthorizationTicketAsync(authorization.Key, authTicket).ConfigureAwait(false);
                if (authorization.MaxTokenPerDay < tCreation)
                    return ErrorMessages.TokenMaximumPerDayReached;
            }

            var ticket = TokenTicket.CreateTicket(authorization.Name, authorization.Key, authorization.TokenExpiration);
            ticket.IpAddress = request.IpAddress;
            ticket.Host = request.Host;
            ticket.UserAgent = request.UserAgent;

            await AuthorizationCache.SetTokenTicketAsync(ticket.Value, ticket).ConfigureAwait(false);

            return ticket.GetTokenResponse();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Configuration.DayOfWeek GetToday()
        {
            switch (DateTime.UtcNow.DayOfWeek)
            {
                case DayOfWeek.Monday:
                    return Configuration.DayOfWeek.Monday;
                case DayOfWeek.Tuesday:
                    return Configuration.DayOfWeek.Tuesday;
                case DayOfWeek.Wednesday:
                    return Configuration.DayOfWeek.Wednesday;
                case DayOfWeek.Thursday:
                    return Configuration.DayOfWeek.Thursday;
                case DayOfWeek.Friday:
                    return Configuration.DayOfWeek.Friday;
                case DayOfWeek.Saturday:
                    return Configuration.DayOfWeek.Saturday;
                case DayOfWeek.Sunday:
                    return Configuration.DayOfWeek.Sunday;
                default:
                    throw new ArgumentException();
            }
        }
    }
}
