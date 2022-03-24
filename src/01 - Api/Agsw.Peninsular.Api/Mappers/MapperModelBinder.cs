/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Api.Common;
using Agsw.Peninsular.Api.Common.Server;
using Agsw.Peninsular.Api.Common.Server.Mappers;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using TWCore;
using TWCore.Serialization;

namespace Agsw.Peninsular.Api.Mappers
{
	/// <inheritdoc />
	/// <summary>
	/// Mapper Model Binder
	/// </summary>
	public class MapperModelBinder : IModelBinder
    {
        private static readonly ConcurrentDictionary<(Type MapperType, string InstanceName), bool> MappersExist = new ConcurrentDictionary<(Type MapperType, string InstanceName), bool>();
        private static readonly ConcurrentDictionary<(Type MapperType, string InstanceName), IApiModelMapper> MapperDictionary = new ConcurrentDictionary<(Type MapperType, string InstanceName), IApiModelMapper>();
        private static readonly ConcurrentDictionary<string, ISerializer> SerializerByFormat = new ConcurrentDictionary<string, ISerializer>(StringComparer.OrdinalIgnoreCase);

        /// <inheritdoc />
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            if (bindingContext == null)
                throw new ArgumentNullException(nameof(bindingContext));

            var context = bindingContext.HttpContext;
            var apiRequest = context.RequestServices.GetService<IApiRequest>();

            if (apiRequest.Error != null) return Task.CompletedTask;
            
            if (apiRequest.MappingGroup == null)
            {
                apiRequest.Error = ErrorMessages.MappingModelNotFound;
                return Task.CompletedTask;
            }

            var modelType = bindingContext.ModelMetadata.ModelType;
            if (!apiRequest.MappingGroup.ModelTypes.TryGetValue(modelType.Name, out var modelTypeDefinition))
            {
                apiRequest.Error = ErrorMessages.MappingModelTypeNotFound;
                return Task.CompletedTask;
            }

            var mapperType = Core.GetType(modelTypeDefinition.MapperType);
            if (mapperType == null)
            {
                apiRequest.Error = ErrorMessages.MappingModelMapperTypeNotFound;
                return Task.CompletedTask;
            }

            if (!MappersExist.GetOrAdd((mapperType, modelTypeDefinition.InjectorName), tuple => Array.Exists(Core.Injector.GetNames(tuple.MapperType), n => n == tuple.InstanceName)))
            {
                apiRequest.Error = ErrorMessages.MappingModelInstanceTypeNotFound;
                return Task.CompletedTask;
            }

            var mapper = MapperDictionary.GetOrAdd((mapperType, modelTypeDefinition.InjectorName), key => (IApiModelMapper)Core.Injector.New(key.MapperType, key.InstanceName));
            if (mapper == null)
            {
                apiRequest.Error = ErrorMessages.MappingModelInstanceTypeNotCreated;
                return Task.CompletedTask;
            }

            var request = context.Request;

            if (request.ContentLength == null)
                return Task.CompletedTask;

            ISerializer serializer;
            var formatFilter = bindingContext.ValueProvider.GetValue("format").FirstValue;
            if (formatFilter != null)
                serializer = SerializerByFormat.GetOrAdd(formatFilter, ffilter => SerializerManager.GetByFileExtension("." + ffilter));
            else
            {
                if (request.ContentType == null)
                    return Task.CompletedTask;
                serializer = SerializerByFormat.GetOrAdd(request.ContentType, SerializerManager.GetByMimeType);
            }

            if (serializer == null)
            {
                apiRequest.Error = ErrorMessages.MappingModelSerializerNotFound;
                return Task.CompletedTask;
            }
            try
            {
                var model = serializer.Deserialize(request.Body, mapper.GetRequestModelType());
                bindingContext.Result = ModelBindingResult.Success(model);
            }
            catch (Exception ex)
            {
                Core.Log.Write(ex);
                apiRequest.Error = new ErrorInfo(ErrorMessages.MappingModelSerializerError.Id, ErrorMessages.MappingModelSerializerError.Description + " [" + serializer.MimeTypes[0] + "]", new[] { ex.Message });
            }
            return Task.CompletedTask;
        }
    }
}
