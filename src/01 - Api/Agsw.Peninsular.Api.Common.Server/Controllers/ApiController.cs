/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Api.Common.Mappers;
using Agsw.Peninsular.Api.Common.Server.Mappers;
using Agsw.Peninsular.Api.Common.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Runtime.CompilerServices;
using TWCore;
using TWCore.Collections;

namespace Agsw.Peninsular.Api.Common.Server.Controllers
{
	/// <inheritdoc />
	/// <summary>
	/// Api Controller Base
	/// </summary>
	public abstract class ApiController : Controller
	{
		/// <summary>
		/// Mappers Cache
		/// </summary>
		public static readonly ConcurrentDictionary<(Type ModelType, string MappingGroupName), object> MapperCache = new ConcurrentDictionary<(Type, string), object>();
		/// <summary>
		/// Api Request
		/// </summary>
		protected readonly IApiRequest ApiRequest;

		#region .ctor
		/// <summary>
		/// Api Controller Base
		/// </summary>
		/// <param name="apiRequest">Api Request</param>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected ApiController(IApiRequest apiRequest)
		{
			ApiRequest = apiRequest;
		}
		#endregion

		#region Mappers
		/// <summary>
		/// Gets the model mapper
		/// </summary>
		/// <typeparam name="TModel">Model type</typeparam>
		/// <typeparam name="TMapper">Mapper type</typeparam>
		/// <returns>Mapper instance</returns>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected TMapper GetModelMapper<TModel, TMapper>()
			where TMapper : class, IApiModelMapper
			where TModel : IApiModel
		{
			if (ApiRequest.MappingGroup == null)
				throw new ErrorInfoWrapperException(ErrorMessages.MappingModelNotFound);
			var mapper = MapperCache.GetOrAdd((typeof(TModel), ApiRequest.MappingGroup.Name), keyTuple =>
			{
				if (!ApiRequest.MappingGroup.ModelTypes.TryGet(keyTuple.ModelType.Name, out var mTypeDefinition))
					return null;
				var mType = Core.GetType(mTypeDefinition.MapperType);
				return Array.Exists(Core.Injector.GetNames(mType), n => n == mTypeDefinition.InjectorName) ?
					Core.Injector.New(mType, mTypeDefinition.InjectorName) : null;
			});
			if (mapper == null)
				throw new ErrorInfoWrapperException(ErrorMessages.MappingModelTypeNotFound,
					$"There is not mapper for message {typeof(TMapper).Name} with name {ApiRequest.MappingGroup.Name}.");
			return (TMapper)mapper;
		}
		#endregion

		#region Methods
		/// <summary>
		/// Write a trace item into the trace storages
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected void Trace(string traceName, object traceObject, params string[] tags)
		{
			if (ApiRequest?.TraceEnabled != true) return;
			Core.Trace.Write(ApiRequest.DiagnosticsGroup, traceName, traceObject, ApiRequest.DiagnosticsTags?.Concat(tags).ToArray() ?? tags);
		}
		/// <summary>
		/// Write a trace item into the trace storages
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected void Trace(string traceName, object traceObject)
		{
			if (ApiRequest?.TraceEnabled != true) return;
			Core.Trace.Write(ApiRequest.DiagnosticsGroup, traceName, traceObject, ApiRequest.DiagnosticsTags);
		}
		/// <summary>
		/// Write a trace item into the trace storages
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected void Trace(object traceObject)
		{
			if (ApiRequest?.TraceEnabled != true) return;
			Core.Trace.Write(ApiRequest.DiagnosticsGroup, traceObject?.GetType().FullName, traceObject, ApiRequest.DiagnosticsTags);
		}

		/// <summary>
		/// Write a warning message to the log
		/// </summary>
		/// <param name="message">Warning message</param>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected void Warning(string message) => Core.Log.WarningGroup(ApiRequest.DiagnosticsGroup, message);
		/// <summary>
		/// Write a warning message to the log
		/// </summary>
		/// <param name="message">Warning message</param>
		/// <param name="arg1">First argument</param>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected void Warning(string message, object arg1) => Core.Log.WarningGroup(ApiRequest.DiagnosticsGroup, message, arg1);
		/// <summary>
		/// Write a warning message to the log
		/// </summary>
		/// <param name="message">Warning message</param>
		/// <param name="arg1">First argument</param>
		/// <param name="arg2">Second argument</param>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected void Warning(string message, object arg1, object arg2) => Core.Log.WarningGroup(ApiRequest.DiagnosticsGroup, message, arg1, arg2);
		/// <summary>
		/// Write a warning message to the log
		/// </summary>
		/// <param name="message">Warning message</param>
		/// <param name="arg1">First argument</param>
		/// <param name="arg2">Second argument</param>
		/// <param name="arg3">Third argument</param>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected void Warning(string message, object arg1, object arg2, object arg3) => Core.Log.WarningGroup(ApiRequest.DiagnosticsGroup, message, arg1, arg2, arg3);
		/// <summary>
		/// Write a warning message to the log
		/// </summary>
		/// <param name="message">Warning message</param>
		/// <param name="args">Arguments</param>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected void Warning(string message, params object[] args) => Core.Log.WarningGroup(ApiRequest.DiagnosticsGroup, message, args);

		/// <summary>
		/// Write a info basic message to the log
		/// </summary>
		/// <param name="message">Warning message</param>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected void InfoBasic(string message) => Core.Log.InfoBasicGroup(ApiRequest.DiagnosticsGroup, message);
		/// <summary>
		/// Write a info basic message to the log
		/// </summary>
		/// <param name="message">Warning message</param>
		/// <param name="arg1">First argument</param>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected void InfoBasic(string message, object arg1) => Core.Log.InfoBasicGroup(ApiRequest.DiagnosticsGroup, message, arg1);
		/// <summary>
		/// Write a info basic message to the log
		/// </summary>
		/// <param name="message">Warning message</param>
		/// <param name="arg1">First argument</param>
		/// <param name="arg2">Second argument</param>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected void InfoBasic(string message, object arg1, object arg2) => Core.Log.InfoBasicGroup(ApiRequest.DiagnosticsGroup, message, arg1, arg2);
		/// <summary>
		/// Write a info basic message to the log
		/// </summary>
		/// <param name="message">Warning message</param>
		/// <param name="arg1">First argument</param>
		/// <param name="arg2">Second argument</param>
		/// <param name="arg3">Third argument</param>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected void InfoBasic(string message, object arg1, object arg2, object arg3) => Core.Log.InfoBasicGroup(ApiRequest.DiagnosticsGroup, message, arg1, arg2, arg3);
		/// <summary>
		/// Write a info basic message to the log
		/// </summary>
		/// <param name="message">Warning message</param>
		/// <param name="args">Arguments</param>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected void InfoBasic(string message, params object[] args) => Core.Log.InfoBasicGroup(ApiRequest.DiagnosticsGroup, message, args);
		/// <summary>
		/// Fill the web client info part of the request
		/// </summary>
		/// <param name="request">Request instance</param>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected void FillWebClientInfo(IWebClientInfo request)
		{
			if (request.ClientInfo == null)
				request.ClientInfo = new ClientInfo();
			if (request.ClientInfo.Company == null)
				request.ClientInfo.Company = ApiRequest.ClientInfo.Company;
			if (request.ClientInfo.Division == null)
				request.ClientInfo.Division = ApiRequest.ClientInfo.Division;
			if (request.ClientInfo.Culture == null)
				request.ClientInfo.Culture = ApiRequest.ClientInfo.Culture;
			if (request.ClientInfo.Currency == null)
				request.ClientInfo.Currency = ApiRequest.ClientInfo.Currency;
			if (request.ClientInfo.NotificationsUrl == null && ApiRequest.Notifications != null)
				request.ClientInfo.NotificationsUrl = ApiRequest.Notifications.Enabled ? ApiRequest.Notifications.Url : null;

			if (request.WebInfo == null)
				request.WebInfo = new WebInfo();


			StringValues languageHeader, forwardedAcceptLanguage, forwardedHost, forwardedIp, userAgent, forwardedUserAgent, referer, forwardedReferer;

			if (request.WebInfo.Culture == null)
			{
				if (ApiRequest.Request.Headers.TryGetValue("Accept-Language", out languageHeader))
					request.WebInfo.Culture = languageHeader;
				if (ApiRequest.Request.Headers.TryGetValue("X-Forwarded-AcceptLanguage", out forwardedAcceptLanguage))
					request.WebInfo.Culture = forwardedAcceptLanguage;
			}

			if (request.WebInfo.Hostname == null)
			{
				request.WebInfo.Hostname = ApiRequest.Request.Host.HasValue ? ApiRequest.Request.Host.Value : null;

				if (ApiRequest.Request.Headers.TryGetValue("X-Forwarded-Host", out forwardedHost))
					request.WebInfo.Hostname = forwardedHost;
			}

			if (request.WebInfo.IpAddress == null)
			{
				request.WebInfo.IpAddress = ApiRequest.CurrentIpAddress;
				if (ApiRequest.Request.Headers.TryGetValue("X-Forwarded-For", out forwardedIp))
					request.WebInfo.IpAddress = forwardedIp;
			}

			if (request.WebInfo.UserAgent == null)
			{
				if (ApiRequest.Request.Headers.TryGetValue("User-Agent", out userAgent))
					request.WebInfo.UserAgent = userAgent;
				if (ApiRequest.Request.Headers.TryGetValue("X-Forwarded-UserAgent", out forwardedUserAgent))
					request.WebInfo.UserAgent = forwardedUserAgent;
			}

			if (request.WebInfo.Referer == null)
			{
				if (ApiRequest.Request.Headers.TryGetValue("Referer", out referer))
					request.WebInfo.Referer = referer;
				if (ApiRequest.Request.Headers.TryGetValue("X-Forwarded-Referer", out forwardedReferer))
					request.WebInfo.Referer = forwardedReferer;
			}

			Core.Log.AddGroupMetadata(ApiRequest.DiagnosticsGroup,
				new KeyValue("Company", ApiRequest.ClientInfo.Company),
				new KeyValue("Division", ApiRequest.ClientInfo.Division),
				new KeyValue("Culture", languageHeader),
				new KeyValue("IpAddress", ApiRequest.CurrentIpAddress),
				new KeyValue("Hostname", ApiRequest.Request.Host.HasValue ? ApiRequest.Request.Host.Value : null),
				new KeyValue("Referer", referer),
				new KeyValue("X-Forwarded-AcceptLanguage", forwardedAcceptLanguage),
				new KeyValue("X-Forwarded-For", forwardedIp),
				new KeyValue("X-Forwarded-Host", forwardedHost),
				new KeyValue("X-Forwarded-Referer", forwardedReferer)
			);
		}
		#endregion
	}
}
