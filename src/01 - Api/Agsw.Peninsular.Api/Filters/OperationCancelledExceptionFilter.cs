/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Api.Common.Server;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using TWCore;

namespace Agsw.Peninsular.Api.Filters
{
    /// <inheritdoc />
    /// <summary>
    /// Filter to handle the operation cancellation
    /// </summary>
    public class OperationCancelledExceptionFilter : ExceptionFilterAttribute
    {
        /// <inheritdoc />
        public override void OnException(ExceptionContext context)
        {
            if (!(context.Exception is OperationCanceledException)) return;

			var apiRequest = context.HttpContext?.RequestServices?.GetService<IApiRequest>();

			if (!string.IsNullOrEmpty(apiRequest?.DiagnosticsGroup))
				Core.Log.WarningGroup(apiRequest.DiagnosticsGroup, $"Request on \"{context.HttpContext.Request.Path}\" was cancelled.");
			else
				Core.Log.Warning($"Request on \"{context.HttpContext.Request.Path}\" was cancelled.");

            context.ExceptionHandled = true;
            context.Result = new StatusCodeResult(400);
        }
    }
}
