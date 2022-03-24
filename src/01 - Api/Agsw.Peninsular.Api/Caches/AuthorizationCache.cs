/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Api.Common.Server.Token;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using TWCore;
using TWCore.Cache;
using TWCore.Cache.Client;
using TWCore.Services;

namespace Agsw.Peninsular.Api.Caches
{
    /// <summary>
    /// Authorization cache static class
    /// </summary>
    public static class AuthorizationCache
    {
        private static readonly ApiSettings Settings = Core.GetSettings<ApiSettings>();
        
        /// <summary>
        /// Cache pool client
        /// </summary>
        public static CacheClientPoolAsync Cache { get; }

        #region .ctor
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static AuthorizationCache()
        {
            Cache = Core.Services.GetCacheClientAsync(Settings.CacheAuthorizationName).WaitAndResults();
        }
        #endregion

        #region Token Ticket
        /// <summary>
        /// Get the token ticket from cache
        /// </summary>
        /// <param name="token">Token value</param>
        /// <returns>Cache storage item</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Task<StorageItem> GetTokenTicketAsync(string token)
            => Cache.GetAsync("Token." + token);

        /// <summary>
        /// Sets the token ticket to the cache
        /// </summary>
        /// <param name="token">Token value</param>
        /// <param name="ticket">Token ticket instance</param>
        /// <returns>Task with the set result</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Task<bool> SetTokenTicketAsync(string token, TokenTicket ticket) =>
            Cache.SetAsync("Token." + token, ticket);
        #endregion

        #region Authorization Ticket
        /// <summary>
        /// Get the authorization ticket from cache
        /// </summary>
        /// <param name="key">Authorization key</param>
        /// <returns>Cache storage item</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Task<StorageItem> GetAuthorizationTicketAsync(string key) 
            => Cache.GetAsync("Authorization." + key);

        /// <summary>
        /// Sets the authorization ticket to the cache
        /// </summary>
        /// <param name="key">Authorization key</param>
        /// <param name="ticket">Authorization ticket</param>
        /// <returns>Task with the set result</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Task<bool> SetAuthorizationTicketAsync(string key, AuthorizationTicket ticket) =>
            Cache.SetAsync("Authorization." + key, ticket);
        #endregion
    }
}