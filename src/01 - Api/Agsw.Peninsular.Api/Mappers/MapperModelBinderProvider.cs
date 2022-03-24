/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Api.Common.Mappers;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Agsw.Peninsular.Api.Mappers
{
    /// <inheritdoc />
    /// <summary>
    /// Mapper Model Binder provider
    /// </summary>
    public class MapperModelBinderProvider : IModelBinderProvider
    {
        private static readonly ConcurrentDictionary<Type, bool> ApiModelBag = new ConcurrentDictionary<Type, bool>();

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IModelBinder GetBinder(ModelBinderProviderContext context)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));

            return ApiModelBag.GetOrAdd(context.Metadata.ModelType, type => type == typeof(IApiRQModel) || type.GetInterfaces().Any(i => i == typeof(IApiRQModel))) ? 
                new MapperModelBinder() : null;
        }
    }
}
