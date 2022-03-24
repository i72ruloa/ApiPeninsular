/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Api.Configuration;
using System;
using TWCore;

namespace Agsw.Peninsular.Api.Common.Server.Configuration
{
    /// <summary>
    /// Api Configuration Loader interface
    /// </summary>
    public interface IApiConfigurationLoader
    {
        /// <summary>
        /// On configuration updated event
        /// </summary>
        event EventHandler<EventArgs<ApiConfiguration>> OnConfigurationUpdated;
        /// <summary>
        /// Gets the api configuration
        /// </summary>
        /// <returns>ApiConfiguration instance</returns>
        ApiConfiguration Get();
		/// <summary>
		/// Get the current environment configuration
		/// </summary>
		/// <returns>Environment configuration</returns>
		Api.Configuration.Environment GetEnvironment();
    }
}
