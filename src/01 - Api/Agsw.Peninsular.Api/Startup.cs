/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Api.Common.Server;
using Agsw.Peninsular.Api.Filters;
using Agsw.Peninsular.Api.Mappers;
using Agsw.Peninsular.Api.Middlewares;
//using Agsw.Peninsular.Budget.Business.Autocomplete;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Cors.Internal;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Swashbuckle.AspNetCore.Swagger;
using System;
using System.IO;
using TWCore;
using TWCore.Serialization;
using TWCore.Web;
// ReSharper disable UnusedAutoPropertyAccessor.Global
// ReSharper disable UnusedMember.Global
// ReSharper disable MemberCanBePrivate.Global

namespace Agsw.Peninsular.Api
{
	/// <summary>
	/// Aspnet core startup class
	/// </summary>
	public class Startup
	{
		/// <summary>
		/// Aspnet core startup class
		/// </summary>
		/// <param name="configuration">Configuration instance</param>
		public Startup(IConfiguration configuration)
		{
			Configuration = configuration;
		}

		/// <summary>
		/// Configuration
		/// </summary>
		public IConfiguration Configuration { get; }

		/// <summary>
		/// This method gets called by the runtime. Use this method to add services to the container.
		/// </summary>
		public void ConfigureServices(IServiceCollection services)
		{
			services.SetDefaultTWCoreValues(CompatibilityVersion.Version_2_2);
			services.AddCors(options =>
			{
				options.AddPolicy("AllowAllOrigins", builder =>
				{
					builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod().AllowCredentials();
				});
			});
			services.Configure<MvcOptions>(options =>
			{
				options.Filters.Add(new CorsAuthorizationFilterFactory("AllowAllOrigins"));
				options.Filters.Add<ApiFilterAttribute>();
				options.Filters.Add<OperationCancelledExceptionFilter>();
			});

			services.AddMapperModelBinderProvider();
			services.AddScoped<IApiRequest, ApiRequest>();

			services.AddSwaggerGen(options =>
			{
				options.CustomSchemaIds(type =>
				{
					var name = type
					.GetTypeName()
					.SubstringToLast(',')
					.Replace("Agsw.Peninsular.Api.Common.Server.", string.Empty)
					.Replace("Agsw.Peninsular.Api.Common.", string.Empty)
					.Replace("Agsw.Peninsular.Business.", string.Empty)
					.Replace("Agsw.Peninsular.", string.Empty)
					.Replace("[]", "Array")
					.Replace(".", "_")
					.Replace("`1", string.Empty)
					.Replace("[", "_")
					.Replace("]", string.Empty)
					.Replace("__", "_")
					.Replace("__", "_");
					while (name.IndexOf(',') > -1)
						name = name.SubstringToLast(',');
					return name;
				});
				options.SwaggerDoc("v1", new Info
				{
					Version = "v1",
					Title = "Avant-Garde Software, S.L. - Peninsular",
					//Description = "Avant-Garde Software Peninsular",
					//Contact = new Contact
					//{
					//	Name = "Avant-Garde Software",
					//	Url = "http://agsw.es/"
					//}
				});

				//options.SwaggerDoc("backofficeV2", new Info
				//{
				//	Version = "v2",
				//	Title = "Backoffice Api Version 2",
				//	Description = "Avant-Garde Software Backoffice Api Version 2",
				//	Contact = new Contact
				//	{
				//		Name = "Avant-Garde Software",
				//		Url = "http://agsw.es/"
				//	}
				//});

				//options.SwaggerDoc("dataV1", new Info
				//{
				//	Version = "v1",
				//	Title = "Data Api Version 1",
				//	Description = "Avant-Garde Software Data Api Version 1",
				//	Contact = new Contact
				//	{
				//		Name = "Avant-Garde Software",
				//		Url = "http://agsw.es/"
				//	}
				//});

				options.DocumentFilter<MapperModelDocumentFilter>();

				// Set the comments path for the Swagger JSON and UI.
				var basePath = AppContext.BaseDirectory;
				//options.IncludeXmlComments(Path.Combine(basePath, "Agsw.Peninsular.Api.xml"));
				//options.IncludeXmlComments(Path.Combine(basePath, "Agsw.Peninsular.Api.Common.xml"));
				//options.IncludeXmlComments(Path.Combine(basePath, "Agsw.Peninsular.Api.Common.Server.xml"));
				//options.IncludeXmlComments(Path.Combine(basePath, "Agsw.Peninsular.Api.Controllers.xml"));
				//options.IncludeXmlComments(Path.Combine(basePath, "Agsw.Peninsular.Business.xml"));
			});
			
		}

		/// <summary>
		/// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
		/// </summary>
		/// <param name="app"></param>
		/// <param name="env"></param>
		public void Configure(IApplicationBuilder app, IHostingEnvironment env)
		{
			if (env.IsDevelopment())
			{
				app.UseDeveloperExceptionPage();
			}
			app.UseApiRequest();
			//app.UseStaticFiles();
			app.UseResponseCompression();

			app.UseSwagger();
			app.UseSwaggerUI(c =>
			{
				c.SwaggerEndpoint("/swagger/v1/swagger.json", "Version 1");
				//c.SwaggerEndpoint("/swagger/backofficeV2/swagger.json", "Backoffice Api Version 2");
			//c.SwaggerEndpoint("/swagger/dataV1/swagger.json", "Data Api Version 1");
				c.ConfigObject.DocExpansion = Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None;
			});

			app.UseMvc();
		}
	}
}
