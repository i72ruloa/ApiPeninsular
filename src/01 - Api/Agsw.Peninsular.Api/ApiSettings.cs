/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using TWCore.Settings;

namespace Agsw.Peninsular.Api
{
    /// <summary>
    /// Api Settings
    /// </summary>
    public class ApiSettings : SettingsBase
    {
        /// <summary>
        /// Cache Authorization Name
        /// </summary>
        public string CacheAuthorizationName { get; set; } = "Agsw.Peninsular.Api.Cache.Authorization";

	}
}
