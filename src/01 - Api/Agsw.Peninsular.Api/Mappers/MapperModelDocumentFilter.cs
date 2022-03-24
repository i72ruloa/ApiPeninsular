/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Api.Common.Server.Configuration;
using Agsw.Peninsular.Api.Common.Server.Mappers;
using Agsw.Peninsular.Api.Configuration;
using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Linq;
using TWCore;

namespace Agsw.Peninsular.Api.Mappers
{
	/// <summary>
	/// Mapper Model Swagger document filter
	/// </summary>
	public class MapperModelDocumentFilter : IDocumentFilter
	{
		private ApiConfiguration _apiConfiguration;

		/// <summary>
		/// Mapper Model Swagger document filter
		/// </summary>
		public MapperModelDocumentFilter()
		{
			var configLoader = Core.Injector.New<IApiConfigurationLoader>();
			_apiConfiguration = configLoader.Get();
		}

		/// <summary>
		/// Apply Method
		/// </summary>
		/// <param name="swaggerDoc">Swagger document</param>
		/// <param name="context">Document filter context</param>
		public void Apply(SwaggerDocument swaggerDoc, DocumentFilterContext context)
		{
			if (_apiConfiguration?.MappingsGroups == null) return;
			var modelTypes = _apiConfiguration.MappingsGroups.SelectMany(g => g.ModelTypes);
			foreach (var modelType in modelTypes)
			{
				var mapperType = Core.GetType(modelType.MapperType);
				if (mapperType == null) continue;
				var mapperInstance = Core.Injector.New(mapperType, modelType.InjectorName);
				if (mapperInstance == null) continue;
				if (mapperInstance is IApiModelMapper modelMapper && modelMapper.ShowOnSwaggerDefinition)
				{
					var rqModelType = modelMapper.GetRequestModelType();
					var rsModelType = modelMapper.GetResponseModelType();

					Core.Log.InfoBasic("Registering Request Model: {0}", rqModelType.Name);
					context.SchemaRegistry.GetOrRegister(rqModelType);
					Core.Log.InfoBasic("Registering Response Model: {0}", rsModelType.Name);
					context.SchemaRegistry.GetOrRegister(rsModelType);
				}
			}
			Core.Log.InfoBasic("Documents registered");
		}
	}
}
