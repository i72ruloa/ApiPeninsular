/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Api.Caches;
using Agsw.Peninsular.Api.Common;
using Agsw.Peninsular.Api.Common.Server;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using TWCore;
using TWCore.Diagnostics.Counters;

namespace Agsw.Peninsular.Api.Filters
{
	/// <inheritdoc />
	/// <summary>
	/// Api Authorization filter attribute
	/// </summary>
	public class ApiFilterAttribute : ActionFilterAttribute
	{
		private static IntegerCounter RequestValidationErrorCounter = Core.Counters.GetIntegerCounter("Api Actions", "Request Validation Error");
		private static IntegerCounter ErrorResponseCounter = Core.Counters.GetIntegerCounter("Api Actions", "Error Responses");
		private static IntegerCounter OkResponseCounter = Core.Counters.GetIntegerCounter("Api Actions", "Ok Responses");

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static async ValueTask<bool> PreValidate(ActionExecutingContext context)
		{
			var apiRequest = context.HttpContext.RequestServices.GetService<IApiRequest>();
			if (apiRequest == null) return true;
			if (!context.RouteData.Values.TryGetValue("Controller", out var controllerName)) return true;

			if (apiRequest.Error != null)
			{
				context.Result = new ObjectResult(ApiResponse<object>.CreateErrorResponse(apiRequest.Error)) { DeclaredType = typeof(ApiResponse<object>) };
				Core.Log.Warning(apiRequest.Error.Id);
				return false;
			}

			var controllerNameString = controllerName.ToString();

			if (!apiRequest.Controllers.TryGetValue(controllerNameString, out var controller) &&
				!apiRequest.Controllers.TryGetValue(controllerNameString + "Controller", out controller))
			{
				var oResult = new ObjectResult(ApiResponse<object>.CreateErrorResponse(ErrorMessages.TransactionUnauthorized))
				{
					DeclaredType = typeof(ApiResponse<object>)
				};
				context.Result = oResult;
				Core.Log.Warning(ErrorMessages.TransactionUnauthorized.Id);
				return false;
			}
			if (!controller.Verbs.Contains("*") && !controller.Verbs.Contains(context.HttpContext.Request.Method))
			{
				var oResult = new ObjectResult(ApiResponse<object>.CreateErrorResponse(ErrorMessages.TransactionUnauthorized))
				{
					DeclaredType = typeof(ApiResponse<object>)
				};
				context.Result = oResult;
				Core.Log.Warning(ErrorMessages.TransactionUnauthorized.Id);
				return false;
			}

			if (apiRequest.Token != null && apiRequest.KeyAuthorization?.ValidateMaxRequestsPerToken == true)
			{
				apiRequest.Token.IncrementRequestCount();
				await AuthorizationCache.SetTokenTicketAsync(apiRequest.Token.Value, apiRequest.Token).ConfigureAwait(false);
			}

			return true;
		}

		private static readonly ConcurrentDictionary<Type, Type> ResponseTypes = new ConcurrentDictionary<Type, Type>();

		/// <inheritdoc />
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
		{
			ActionExecutedContext executedContext = null;

			if (!await PreValidate(context).ConfigureAwait(false))
			{
				RequestValidationErrorCounter.Increment();
				return;
			}

			try
			{
				executedContext = await next().ConfigureAwait(false);

				if (executedContext.Exception != null)
				{
					ErrorResponseCounter.Increment();
					HandleException(context, executedContext, executedContext.Exception);
					return;
				}

				if (executedContext.Result is ObjectResult oResult)
				{
					if (oResult.Value is ErrorInfo eItem)
					{
						executedContext.Result = new ObjectResult(ApiResponse<object>.CreateErrorResponse(eItem)) { DeclaredType = typeof(ApiResponse<object>) };
						ErrorResponseCounter.Increment();
						Core.Log.InfoBasic(eItem.Id);
						return;
					}
					//if (oResult.Value is IBusinessResponse bResponse)
					//{
					//	if (bResponse.Status == Budget.Models.Enums.ResponseStatus.Error)
					//	{
					//		ErrorResponseCounter.Increment();
					//		HandleException(context, executedContext, new ErrorInfoWrapperException(new ErrorInfo(ErrorMessages.BusinessError, bResponse.Messages.ToArray())));
					//		return;
					//	}
					//	oResult.Value = bResponse.Response;
					//}
					//if (oResult.Value is IEngineResponse eResponse && eResponse.Status == Budget.Models.Enums.ResponseStatus.Error)
					//{
					//	ErrorResponseCounter.Increment();
					//	HandleException(context, executedContext, new ErrorInfoWrapperException(new ErrorInfo(ErrorMessages.EngineError, eResponse.Messages.Select(i => i.Message).ToArray())));
					//	return;
					//}

					if (!(oResult.Value is IApiResponse))
					{
						var type = oResult.Value?.GetType() ?? oResult.DeclaredType;
						var responseType = ResponseTypes.GetOrAdd(type, mType => typeof(ApiResponse<>).MakeGenericType(mType));
						var apiResponse = Activator.CreateInstance(responseType, oResult.Value);
						var nResult = new ObjectResult(apiResponse) { DeclaredType = responseType };
						executedContext.Result = nResult;
					}

					OkResponseCounter.Increment();
				}
			}
			catch (Exception ex)
			{
				HandleException(context, executedContext, ex);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void HandleException(ActionExecutingContext context, ActionExecutedContext executedContext, Exception ex)
		{
			var apiRequest = context.HttpContext?.RequestServices?.GetService<IApiRequest>();
			var group = apiRequest?.DiagnosticsGroup;
			var tags = apiRequest?.DiagnosticsTags;

			ErrorInfo errorItem = null;

			if (ex.Data != null && !ex.Data.IsReadOnly)
			{
				ex.Data["Group"] = group;
				if (tags != null)
				{
					for (var i = 0; i < tags.Length; i++)
						ex.Data["Tag" + i] = tags[i];
				}
			}

			if (ex is ErrorInfoWrapperException errorInfoException)
			{
				errorItem = errorInfoException.Error;
				if (errorItem.Id == ErrorMessages.BusinessError.Id)
					Core.Log.Write(TWCore.Diagnostics.Log.LogLevel.Warning, null, errorInfoException.Message, group, ex);
				else
					Core.Log.ErrorGroup(ex, group, errorInfoException.Message);
			}
			else if (ex.Data != null && ex.Data.Contains("id") && ex.Data.Contains("description"))
			{
				Core.Log.ErrorGroup(ex, group, ex?.Message);
				var id = ex.Data["id"]?.ToString();
				var description = ex.Data["description"]?.ToString();
				if (id != null)
					errorItem = new ErrorInfo(id, description);
			}
			else
				Core.Log.ErrorGroup(ex, group, ex?.Message);

			if (errorItem == null)
				errorItem = new ErrorInfo("UnhandledException", "An unhandled exception has been throw on the request. " + ex.Message);

			var result = new ObjectResult(ApiResponse<object>.CreateErrorResponse(errorItem)) { DeclaredType = typeof(ApiResponse<object>) };
			if (executedContext != null)
			{
				executedContext.ExceptionHandled = true;
				executedContext.Exception = null;
				executedContext.Result = result;
			}
			else
				context.Result = result;
		}
	}
}
