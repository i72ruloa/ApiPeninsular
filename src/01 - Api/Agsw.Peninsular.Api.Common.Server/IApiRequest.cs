/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Api.Common.Server.Token;
using Agsw.Peninsular.Api.Configuration;
using Microsoft.AspNetCore.Http;
using System;
using TWCore.Collections;

namespace Agsw.Peninsular.Api.Common.Server
{
    /// <summary>
    /// Api request interface
    /// </summary>
    public interface IApiRequest
    {
        /// <summary>
        /// Request date
        /// </summary>
        DateTime RequestDate { get; set; }
        /// <summary>
        /// Request time
        /// </summary>
        double RequestTime { get; set; }
        /// <summary>
        /// Auth name
        /// </summary>
        string AuthName { get; set; }
        /// <summary>
        /// Api key
        /// </summary>
        string ApiKey { get; set; }
        /// <summary>
        /// Current IpAddress
        /// </summary>
        string CurrentIpAddress { get; set; }
		/// <summary>
		/// Client IpAddress
		/// </summary>
		string ClientIpAddress { get; set; }
		/// <summary>
		/// Token Ticket
		/// </summary>
		TokenTicket Token { get; set; }
        /// <summary>
        /// Client Info
        /// </summary>
        ClientInfo ClientInfo { get; set; }
        /// <summary>
        /// Controllers
        /// </summary>
        NameCollection<ControllerItem> Controllers { get; set; }
        /// <summary>
        /// Error info
        /// </summary>
        ErrorInfo Error { get; set; }
        /// <summary>
        /// Trace enabled
        /// </summary>
        bool TraceEnabled { get; set; }
        /// <summary>
        /// Stats enabled
        /// </summary>
        bool StatsEnabled { get; set; }
        /// <summary>
        /// Mapping group
        /// </summary>
        MappingGroup MappingGroup { get; set; }
        /// <summary>
        /// Key Authorization
        /// </summary>
        KeyAuthorization KeyAuthorization { get; set; }
        /// <summary>
        /// Ip Authorization
        /// </summary>
        IpAuthorization IpAuthorization { get; set; }
        /// <summary>
        /// Http Request
        /// </summary>
        HttpRequest Request { get; set; }
        /// <summary>
        /// Transaction Mode
        /// </summary>
        TransactionMode TransactionMode { get; set; }
        /// <summary>
        /// Cache time
        /// </summary>
        TimeSpan CacheTime { get; set; }
		/// <summary>
		/// Diagnostics group
		/// </summary>
		string DiagnosticsGroup { get; set; }
		/// <summary>
		/// Diagnostics tags
		/// </summary>
		string[] DiagnosticsTags { get; set; }
		/// <summary>
		/// Debug info
		/// </summary>
		bool DebugInfoEnabled { get; set; }
		/// <summary>
		/// Notifications
		/// </summary>
		Notifications Notifications { get; set; }
		/// <summary>
		/// Provider hooks
		/// </summary>
		NameCollection<HookItem> ProviderHooks { get; set; }
		/// <summary>
		/// Is feature enabled
		/// </summary>
		/// <param name="name">Name of the feature</param>
		/// <returns>True if the feature is enabled; otherwise false.</returns>
		bool IsFeatureEnabled(string name);
		/// <summary>
		/// Try to get the feature flag
		/// </summary>
		/// <param name="name">Name of the feature</param>
		/// <param name="enabled">Current value of the feature</param>
		/// <returns>True if the feature is defined in the config file; otherwise false.</returns>
		bool TryGetFeature(string name, out bool enabled);
	}
}
