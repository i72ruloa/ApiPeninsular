/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using TWCore.Settings;

namespace Agsw.Peninsular.Api.Common.Server.Controllers
{
    /// <summary>
    /// Api Controller Container Settings
    /// </summary>
    public abstract class ApiControllerContainerSettings : SettingsBase
    {
        /// <summary>
        /// Queue name
        /// </summary>
        public string QueueName { get; set; }
        /// <summary>
        /// Cache name
        /// </summary>
        public string CacheName { get; set; }
        /// <summary>
        /// Cache prefix
        /// </summary>
        public string CachePrefix { get; set; } = "";
        //public int QueueLocalCacheCapacity { get; set; } = 256;
        /// <summary>
        /// Enable response
        /// </summary>
        public bool EnableResponse { get; set; }
		/// <summary>
		/// Cache Client Group
		/// </summary>
		public string CacheClientGroup { get; set; }
        /// <summary>
        /// Response timeout in secongs
        /// </summary>
        public int WaitForResponseTimeoutInSec { get; set; } = 120;
        /// <summary>
        /// Response age in minutes
        /// </summary>
        public int MaximumResponseAgeInMinutes { get; set; } = 60;
        /// <summary>
        /// Response delay while waiting results
        /// </summary>
        public int ResponseDelayWaitingResults { get; set; } = 1000;
    }
}
