/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Api.Caches;
using Agsw.Peninsular.Api.Common;
using Agsw.Peninsular.Api.Common.Server;
using Agsw.Peninsular.Api.Common.Server.Configuration;
using Agsw.Peninsular.Api.Common.Server.Controllers;
using Agsw.Peninsular.Api.Common.Server.Token;
using Agsw.Peninsular.Api.Configuration;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Primitives;
using Microsoft.Net.Http.Headers;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Threading.Tasks;
using TWCore;
using TWCore.Collections;
using TWCore.Diagnostics.Counters;
using TWCore.IO;
using DayOfWeek = System.DayOfWeek;
// ReSharper disable UnusedMember.Local
// ReSharper disable RedundantJumpStatement
// ReSharper disable RedundantExplicitTupleComponentName
// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable ReturnTypeCanBeEnumerable.Local

namespace Agsw.Peninsular.Api.Middlewares
{
	/// <summary>
	/// Api Request Middleware
	/// </summary>
	public class ApiRequestMiddleware
	{
		private const string TokenKey = "AuthToken";
		private const string ModelNameKey = "Model";
		private static readonly ApiSettings Settings = Core.GetSettings<ApiSettings>();
		private static readonly string[] VaryHeaders = { "Accept", "Accept-Encoding", "Origin" };
		private static SHA1 Sha1Hash = SHA1.Create();
		private static TimeSpan MaximumClientCacheTimeout = TimeSpan.FromDays(1);
		private static IntegerCounter _cacheCounter = Core.Counters.GetIntegerCounter("Api Middleware", "Cached Response");
		private static Func<string, Configuration.Environment, IpAuthorization> _getIpAuthorizationDelegate = new Func<string, Configuration.Environment, IpAuthorization>(GetIpAuthorization);

		#region Private Fields
		private readonly IApiConfigurationLoader _configLoader;
		private readonly RequestDelegate _next;
		private NameCollection<ControllerItem> _noAuthControllers = new NameCollection<ControllerItem>();
		private readonly ConcurrentDictionary<string, NameCollection<ControllerItem>> _authControllers = new ConcurrentDictionary<string, NameCollection<ControllerItem>>();
		private readonly ConcurrentDictionary<string, NameCollection<MappingGroup>> _authMappings = new ConcurrentDictionary<string, NameCollection<MappingGroup>>();
		private readonly ConcurrentDictionary<string, IpAuthorization> _ipAuthorizations = new ConcurrentDictionary<string, IpAuthorization>();
		private readonly CacheTimeoutCollection<(string Path, string Query, string ApiKey, string MappingGroup, StringValues Accept, StringValues AcceptEncoding), (KeyValuePair<string, StringValues>[] Headers, ReadOnlyMemory<byte> Body, string Etag)> _responseCache =
			CacheTimeoutCollection<(string Path, string Query, string ApiKey, string MappingGroup, StringValues Accept, StringValues AcceptEncoding), (KeyValuePair<string, StringValues>[] Headers, ReadOnlyMemory<byte> Body, string Etag)>.CreateFromLRU2Q();
		#endregion

		#region .ctor
		/// <summary>
		/// Api Request Middleware
		/// </summary>
		/// <param name="next">RequestDelegate instance</param>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ApiRequestMiddleware(RequestDelegate next)
		{
			_next = next;
			_configLoader = Core.Injector.New<IApiConfigurationLoader>();
			_configLoader.OnConfigurationUpdated += (sender, args) =>
			{
				_noAuthControllers = new NameCollection<ControllerItem>();
				_noAuthControllers.AddRange(GetNoAuthControllers(args.Item1));
				_authControllers.Clear();
				_authMappings.Clear();
				_ipAuthorizations.Clear();
				ApiController.MapperCache.Clear();
			};
			_noAuthControllers.AddRange(GetNoAuthControllers(_configLoader.Get()));
			Core.Status.AttachChild(_configLoader, this);
		}
		#endregion

		#region Invoke Method
		/// <summary>
		/// Middleware Invokes
		/// </summary>
		/// <param name="context">HttpContext</param>
		/// <returns>Task</returns>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public async Task Invoke(HttpContext context)
		{
			var apiRequest = context.RequestServices.GetService<IApiRequest>();
			await PrepareApiRequestAsync(context, apiRequest).ConfigureAwait(false);
			if (context.RequestAborted.IsCancellationRequested) return;
			if (context.Request.Method == "GET" && await CacheRequests(context, apiRequest).ConfigureAwait(false))
			{
				_cacheCounter.Increment();
				return;
			}
			await _next(context).ConfigureAwait(false);
		}
		#endregion

		#region PrepareApiRequestAsync
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private async Task PrepareApiRequestAsync(HttpContext context, IApiRequest request)
		{
			var apiRequest = (ApiRequest)request;
			apiRequest.RequestDate = DateTime.UtcNow;
			apiRequest.Request = context.Request;
			
			var apiConfiguration = _configLoader.Get();

			#region Validate ApiConfiguration Null
			if (apiConfiguration == null)
			{
				apiRequest.Error = ErrorMessages.ApiConfigurationNotFound;
				return;
			}
			#endregion

			#region Validate Environment
			var apiEnvironment = _configLoader.GetEnvironment();
			if (apiEnvironment == null)
			{
				apiRequest.Error = ErrorMessages.EnvironmentConfigurationNotFound;
				return;
			}
			#endregion

			#region Validate Environment IpAddress Access
			var currentIpAddress = context.Connection.RemoteIpAddress.ToString();
			if (!ValidateIpAddress(apiEnvironment.IpAddresses, currentIpAddress))
			{
				apiRequest.Error = ErrorMessages.InvalidIpAddress;
				return;
			}
			#endregion

			#region Features Flags
			var featuresFlags = new NameCollection<FeatureFlag>();
			apiRequest.FeaturesFlags = featuresFlags;

			if (apiConfiguration.FeaturesFlags?.Count > 0)
			{
				featuresFlags.AddRange(apiConfiguration.FeaturesFlags);
			}
			if (apiEnvironment.FeaturesFlags?.Count > 0)
			{
				if (featuresFlags.Count == 0)
				{
					featuresFlags.AddRange(apiEnvironment.FeaturesFlags);
				}
				else
				{
					foreach (var item in apiEnvironment.FeaturesFlags)
					{
						featuresFlags.Remove(item.Name);
						featuresFlags.Add(item);
					}
				}
			}
			#endregion

			apiRequest.ProviderHooks = apiConfiguration.ProviderHooks;
			apiRequest.CurrentIpAddress = currentIpAddress;

			var clientIpAddress = currentIpAddress;
			if (context.Request.Headers.TryGetValue("X-Forwarded-For", out var forwardedIp))
				clientIpAddress = forwardedIp;

			apiRequest.ClientIpAddress = clientIpAddress;
			apiRequest.Controllers = _noAuthControllers;

			if (context.RequestAborted.IsCancellationRequested) return;

			var tokenValue = context.GetQueryOrHeaderValue(TokenKey);

			#region Authorization By Token
			if (tokenValue != null)
			{
				var tokenTicketStorage = await AuthorizationCache.GetTokenTicketAsync(tokenValue).ConfigureAwait(false);

				#region Validate Cached TokenTicket
				if (tokenTicketStorage == null)
				{
					apiRequest.Error = ErrorMessages.TokenNotFound;
					Core.Log.InfoDetail("Token Received: " + tokenValue);
					return;
				}
				if (!(tokenTicketStorage.Value is TokenTicket tokenTicket))
				{
					apiRequest.Error = ErrorMessages.TokenTicketInvalid;
					return;
				}
				#endregion

				apiRequest.Token = tokenTicket;

				#region Validate Authorization Key
				if (!apiEnvironment.Authorizations.KeyAuthorizations.TryGetValue(tokenTicket.Key, out var authorization))
				{
					apiRequest.Error = ErrorMessages.AuthorizationNotFound;
					return;
				}
				if (!authorization.Enable)
				{
					apiRequest.Error = ErrorMessages.AuthorizationDisabled;
					return;
				}
				#endregion

				#region Validate Authorization IpAddress Access
				if (!ValidateIpAddress(authorization.IpAddresses, currentIpAddress))
				{
					apiRequest.Error = ErrorMessages.InvalidIpAddress;
					return;
				}
				#endregion

				#region Validate Token Expiration
				if (authorization.ValidateTokenExpiration && tokenTicket.IsExpired)
				{
					apiRequest.Error = ErrorMessages.TokenExpired;
					return;
				}
				#endregion

				#region Validate Token Host
				if (authorization.ValidateHost && authorization.Hosts?.Contains("*") != true)
				{
					var currentHost = context.Request.Host.Host;
					if (currentHost != tokenTicket.Host &&
						(authorization.Hosts == null ||
						 authorization.Hosts.IndexOf(currentHost, StringComparer.OrdinalIgnoreCase) < 0))
					{
						apiRequest.Error = ErrorMessages.TokenInvalidHost;
						return;
					}
				}
				#endregion

				#region Validate Token IpAddress
				if (authorization.ValidateIpAddress && currentIpAddress != tokenTicket.IpAddress)
				{
					apiRequest.Error = ErrorMessages.TokenInvalidIpAddress;
					return;
				}
				#endregion

				#region Validate Token UserAgent
				if (authorization.ValidateUserAgent && context.Request.Headers.TryGetValue("User-Agent", out var userAgent) && userAgent != tokenTicket.UserAgent)
				{
					apiRequest.Error = ErrorMessages.TokenInvalidUserAgent;
					return;
				}
				#endregion

				#region Validate Token Maximum Requests Per Token
				if (authorization.ValidateMaxRequestsPerToken && tokenTicket.RequestCount >= authorization.MaxRequestsPerToken)
				{
					apiRequest.Error = ErrorMessages.TokenMaximumRequestPerDayReached;
					return;
				}
				#endregion

				#region Validate Authorization Schedules
				if (authorization.Schedules?.Any() == true)
				{
					var schedules = authorization.Schedules.Where(s => s.DaysOfWeek.HasFlag(GetToday())).ToArray();
					if (schedules.Length == 0)
					{
						apiRequest.Error = ErrorMessages.InvalidAccessBySchedule;
						return;
					}
					var currentTime = Core.Now.TimeOfDay;
					if (!schedules.Any(s => s.StartTime <= currentTime && s.EndTime >= currentTime))
					{
						apiRequest.Error = ErrorMessages.InvalidAccessBySchedule;
						return;
					}
				}
				#endregion


				apiRequest.KeyAuthorization = authorization;
				apiRequest.AuthName = authorization.Name;
				apiRequest.ApiKey = authorization.Key;
				apiRequest.TransactionMode = authorization.TransactionMode;
				apiRequest.TraceEnabled = authorization.EnableTrace;
				apiRequest.StatsEnabled = authorization.EnableStats;
				apiRequest.ClientInfo = authorization.ClientInfo;
				apiRequest.Notifications = authorization.Notifications;
				apiRequest.Controllers = _authControllers.GetOrAdd(tokenTicket.Key, (_, tuple) =>
				{
					var nc = new NameCollection<ControllerItem>();
					nc.AddRange(GetAuthControllers(tuple.ApiConfiguration, tuple.Authorization).Concat(tuple.NoAuthControllers));
					return nc;
				}, (ApiConfiguration: apiConfiguration, Authorization: authorization, NoAuthControllers: _noAuthControllers));
				//var mappingGroups = _authMappings.GetOrAdd(tokenTicket.Key, (_, tuple) =>
				//{
				//	var nc = new NameCollection<MappingGroup>();
				//	nc.AddRange(GetMappingGroups(tuple.ApiConfiguration, tuple.Authorization));
				//	return nc;
				//}, (ApiConfiguration: apiConfiguration, Authorization: authorization));
				//var mappingGroupName = context.GetQueryOrHeaderValue(ModelNameKey)?.ToUpperInvariant() ?? mappingGroups[0].Name;
				//if (mappingGroups.TryGetValue(mappingGroupName, out var mappingGroup))
					//apiRequest.MappingGroup = mappingGroup;

				#region Features Flags
				if (authorization.FeaturesFlags?.Count > 0)
				{
					if (featuresFlags.Count == 0)
					{
						featuresFlags.AddRange(authorization.FeaturesFlags);
					}
					else
					{
						foreach (var item in authorization.FeaturesFlags)
						{
							featuresFlags.Remove(item.Name);
							featuresFlags.Add(item);
						}
					}
				}
				#endregion

				#region Validate DebugInfo
				apiRequest.DebugInfoEnabled = authorization.DebugInfo;
				if (authorization.DebugInfo && !ValidateIpAddress(authorization.DebugInfoClientIpAddresses, clientIpAddress))
					apiRequest.DebugInfoEnabled = false;
				#endregion

				context.Response.Headers.TryAdd("Connection", authorization.EnableKeepAlive ? "keep-alive" : "close");
				return;
			}
			#endregion

			#region Authorization By IpAddress
			if (apiEnvironment.Authorizations.IpAuthorizations?.Count > 0)
			{
				var ipAuthorization = _ipAuthorizations.GetOrAdd(currentIpAddress, _getIpAuthorizationDelegate, apiEnvironment);

				if (ipAuthorization != null)
				{
					#region Validate Authorization Schedules
					if (ipAuthorization.Schedules?.Any() == true)
					{
						var schedules = ipAuthorization.Schedules.Where(s => (s.DaysOfWeek & GetToday()) != 0).ToArray();
						if (schedules.Length == 0)
						{
							apiRequest.Error = ErrorMessages.InvalidAccessBySchedule;
							return;
						}
						if (!schedules.Any((s, currentTime) => s.StartTime <= currentTime && s.EndTime >= currentTime, Core.Now.TimeOfDay))
						{
							apiRequest.Error = ErrorMessages.InvalidAccessBySchedule;
							return;
						}
					}
					#endregion

					apiRequest.IpAuthorization = ipAuthorization;
					apiRequest.AuthName = ipAuthorization.Name;
					apiRequest.TransactionMode = ipAuthorization.TransactionMode;
					apiRequest.TraceEnabled = ipAuthorization.EnableTrace;
					apiRequest.StatsEnabled = ipAuthorization.EnableStats;
					apiRequest.ClientInfo = ipAuthorization.ClientInfo;
					apiRequest.Notifications = ipAuthorization.Notifications;
					apiRequest.Controllers = _authControllers.GetOrAdd(currentIpAddress, (_, tuple) =>
					{
						var nc = new NameCollection<ControllerItem>();
						nc.AddRange(GetAuthControllers(tuple.ApiConfiguration, tuple.Authorization).Concat(tuple.NoAuthControllers));
						return nc;
					}, (ApiConfiguration: apiConfiguration, Authorization: ipAuthorization, NoAuthControllers: _noAuthControllers));
					//var mappingGroups = _authMappings.GetOrAdd(currentIpAddress, (_, tuple) =>
					//{
					//	var nc = new NameCollection<MappingGroup>();
					//	nc.AddRange(GetMappingGroups(tuple.ApiConfiguration, tuple.Authorization));
					//	return nc;
					//}, (ApiConfiguration: apiConfiguration, Authorization: ipAuthorization));
					//var mappingGroupName = context.GetQueryOrHeaderValue(ModelNameKey)?.ToUpperInvariant() ?? mappingGroups[0].Name;
					//if (mappingGroups.TryGetValue(mappingGroupName, out var mappingGroup))
					//	apiRequest.MappingGroup = mappingGroup;
					//else if (mappingGroups.TryGetValue(mappingGroupName.ToLowerInvariant(), out mappingGroup))
					//	apiRequest.MappingGroup = mappingGroup;
					//else if (mappingGroups.TryGetValue(mappingGroupName.ToUpperInvariant(), out mappingGroup))
					//	apiRequest.MappingGroup = mappingGroup;

					#region Features Flags
					if (ipAuthorization.FeaturesFlags?.Count > 0)
					{
						if (featuresFlags.Count == 0)
						{
							featuresFlags.AddRange(ipAuthorization.FeaturesFlags);
						}
						else
						{
							foreach (var item in ipAuthorization.FeaturesFlags)
							{
								featuresFlags.Remove(item.Name);
								featuresFlags.Add(item);
							}
						}
					}
					#endregion

					#region Validate DebugInfo
					apiRequest.DebugInfoEnabled = ipAuthorization.DebugInfo;
					if (ipAuthorization.DebugInfo && !ValidateIpAddress(ipAuthorization.DebugInfoClientIpAddresses, clientIpAddress))
						apiRequest.DebugInfoEnabled = false;
					#endregion

					context.Response.Headers.TryAdd("Connection", ipAuthorization.EnableKeepAlive ? "keep-alive" : "close");
					return;
				}
			}
			#endregion
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static IpAuthorization GetIpAuthorization(string remoteIp, Configuration.Environment apiEnv)
		{
			foreach (var ipAuth in apiEnv.Authorizations.IpAuthorizations)
			{
				if (ipAuth.IpAddresses == null) continue;
				foreach (var allowedIp in ipAuth.IpAddresses)
					if (EqualIpAddress(allowedIp.Value, remoteIp))
						return ipAuth;
			}
			return null;
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool EqualIpAddress(string mask, string value)
		{
			if (value == null) return false;
			if (value.StartsWith("::ffff:", StringComparison.Ordinal))
				value = value.Substring(7);
			if (mask == value) return true;
			if (mask == "*") return true;
			if (mask.IndexOf('*') <= -1) return false;
			var maskPart = mask.Split('.');
			var valuePart = value.Split('.');
			if (maskPart.Length != valuePart.Length) return false;
			for (var i = 0; i < maskPart.Length; i++)
			{
				if (maskPart[i] == "*") continue;
				if (maskPart[i] != valuePart[i]) return false;
			}
			return true;
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool ValidateIpAddress(List<IpAddressValue> ipAddresses, string currentIp)
		{
			if (ipAddresses == null) return true;
			foreach (var ipAddress in ipAddresses)
			{
				if (ipAddress == null) continue;
				if (EqualIpAddress(ipAddress.Value, currentIp))
					return true;
			}
			return false;
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool ValidateIpAddress(IpAddressesCollection ipAddress, string currentIp)
		{
			if (ipAddress == null) return true;
			if (ipAddress.Acceptances?.Any() == true)
			{
				foreach (var maskIp in ipAddress.Acceptances)
					if (EqualIpAddress(maskIp.Value, currentIp))
						return true;
			}
			if (ipAddress.Denials?.Any() == true)
			{
				foreach (var maskIp in ipAddress.Denials)
					if (EqualIpAddress(maskIp.Value, currentIp))
						return false;
			}
			return true;
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static ControllerItem[] GetNoAuthControllers(ApiConfiguration apiConfiguration)
		{
			return apiConfiguration.ControllersGroups
				.SelectMany(i => i.Controllers)
				.Where(i => !i.AuthorizationRequired)
				.Concat(new ControllerItem { Name = "TokenController", AuthorizationRequired = false, VerbsXml = "POST" })
				.DistinctBy(i => i.Name)
				.ToArray();
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static ControllerItem[] GetAuthControllers(ApiConfiguration apiConfiguration, KeyAuthorization authorization)
		{
			var cGroup = from acg in authorization.ControllersGroups
						 where apiConfiguration.ControllersGroups.Contains(acg.Name)
						 select apiConfiguration.ControllersGroups[acg.Name];
			return cGroup.SelectMany(i => i.Controllers).Where(i => i.AuthorizationRequired).DistinctBy(i => i.Name).ToArray();
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static ControllerItem[] GetAuthControllers(ApiConfiguration apiConfiguration, IpAuthorization authorization)
		{
			var cGroup = from acg in authorization.ControllersGroups
						 where apiConfiguration.ControllersGroups.Contains(acg.Name)
						 select apiConfiguration.ControllersGroups[acg.Name];
			return cGroup.SelectMany(i => i.Controllers).Where(i => i.AuthorizationRequired).DistinctBy(i => i.Name).ToArray();
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static MappingGroup[] GetMappingGroups(ApiConfiguration apiConfiguration, KeyAuthorization authorization)
		{
			var cGroup = from acg in authorization.MappingsGroups
						 where apiConfiguration.MappingsGroups.Contains(acg.Name)
						 select apiConfiguration.MappingsGroups[acg.Name];
			return cGroup.DistinctBy(i => i.Name).ToArray();
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static MappingGroup[] GetMappingGroups(ApiConfiguration apiConfiguration, IpAuthorization authorization)
		{
			var cGroup = from acg in authorization.MappingsGroups
						 where apiConfiguration.MappingsGroups.Contains(acg.Name)
						 select apiConfiguration.MappingsGroups[acg.Name];
			return cGroup.DistinctBy(i => i.Name).ToArray();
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
		#endregion

		#region CacheRequests
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private async Task<bool> CacheRequests(HttpContext context, IApiRequest apiRequest)
		{
			var request = context.Request;
			var response = context.Response;

			var key = (
				Path: request.Path.Value,
				Query: request.QueryString.Value,
				ApiKey: apiRequest.ApiKey,
				MappingGroup: apiRequest.MappingGroup?.Name,
				Accept: request.Headers["Accept"],
				AcceptEncoding: request.Headers["Accept-Encoding"]);

			if (_responseCache.TryGetValue(key, out var cacheValue))
			{
				response.Headers.TryAdd("Access-Control-Allow-Origin", request.Headers["Origin"]);
				foreach (var header in cacheValue.Headers)
				{
					if (header.Key.Contains("Access-Control-Allow-Origin", StringComparison.OrdinalIgnoreCase)) continue;
					response.Headers.TryAdd(header.Key, header.Value);
				}

				if (request.Headers.TryGetValue(HeaderNames.IfNoneMatch, out var etag) && cacheValue.Etag == etag)
				{
					response.StatusCode = StatusCodes.Status304NotModified;
					response.Headers[HeaderNames.ContentLength] = "0";
					response.ContentType = null;
					response.Body = null;
					return true;
				}

				response.ContentLength = cacheValue.Body.Length;
				await response.Body.WriteAsync(cacheValue.Body, context.RequestAborted).ConfigureAwait(false);
				return true;
			}

			var responseStream = response.Body;
			using (var ms = new MemoryStream())
			{
				response.Body = ms;
				await _next(context).ConfigureAwait(false);
				var memoryValue = new ReadOnlyMemory<byte>(ms.GetBuffer(), 0, (int)ms.Length);
				if (response.StatusCode == 200 && apiRequest.CacheTime > TimeSpan.Zero)
				{
					var checksum = CalculateChecksum(ms);
					response.Headers[HeaderNames.ETag] = checksum;
					_responseCache.TryAdd(key, (response.Headers.ToArray(), memoryValue, checksum), apiRequest.CacheTime);
					if (request.Headers.TryGetValue(HeaderNames.IfNoneMatch, out var etag) && checksum == etag)
					{
						response.StatusCode = StatusCodes.Status304NotModified;
						response.Headers[HeaderNames.ContentLength] = "0";
						response.ContentType = null;
						response.Body = null;
						return true;
					}
				}
				response.GetTypedHeaders().CacheControl = new CacheControlHeaderValue
				{
					Public = true,
					MaxAge = TimeSpan.FromMilliseconds(Math.Min(MaximumClientCacheTimeout.TotalMilliseconds, apiRequest.CacheTime.TotalMilliseconds))
				};
				response.Headers[HeaderNames.Vary] = VaryHeaders;
				if (response.StatusCode != 304)
				{
					await responseStream.WriteAsync(memoryValue, context.RequestAborted).ConfigureAwait(false);
					response.Body = responseStream;
				}
			}
			return true;
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static string CalculateChecksum(MemoryStream ms)
		{
			ms.Position = 0;
			var bytes = Sha1Hash.ComputeHash(ms);
			return WebEncoders.Base64UrlEncode(bytes);
		}
		#endregion
	}

	/// <summary>
	/// Api Request Middleware Extensions
	/// </summary>
	public static class ApiRequestMiddlewareExtensions
	{
		/// <summary>
		/// Use Api Request Middleware
		/// </summary>
		/// <param name="builder">ApplicationBuilder instance</param>
		/// <returns>ApplicationBuilder instance</returns>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IApplicationBuilder UseApiRequest(this IApplicationBuilder builder)
			=> builder.UseMiddleware<ApiRequestMiddleware>();
	}
}
