/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Api.Mappers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Agsw.Peninsular.Api
{
    /// <summary>
    /// Api Extensions
    /// </summary>
    public static class Extensions
    {
        /// <summary>
        /// Adds the mapper model binder provider
        /// </summary>
        /// <param name="services">ServiceCollection instance</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AddMapperModelBinderProvider(this IServiceCollection services)
        {
            services.Configure<MvcOptions>(options =>
            {
                var binderToFind = options.ModelBinderProviders.FirstOrDefault(x => x.GetType() == typeof(SimpleTypeModelBinderProvider));
                if (binderToFind == null) return;

                var index = options.ModelBinderProviders.IndexOf(binderToFind);
                options.ModelBinderProviders.Insert(index, new MapperModelBinderProvider());
            });
        }

        /// <summary>
        /// Gets a value from Query or Header of the Request
        /// </summary>
        /// <param name="context">HttpContext instance</param>
        /// <param name="key">Key to retrieve</param>
        /// <returns>Retrieved value or null</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetQueryOrHeaderValue(this HttpContext context, string key)
        {
            if (!context.Request.Query.TryGetValue(key, out var value))
                context.Request.Headers.TryGetValue(key, out value);
            if (string.IsNullOrWhiteSpace(value)) return null;
            return value;
        }
    }
}
