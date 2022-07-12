/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Api.Middlewares;
using Agsw.Peninsular.Storages;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Https.Internal;
using System;
using System.Linq;
using System.Net;
using System.Text;
using TWCore;
using TWCore.Data;
using TWCore.Serialization;
using TWCore.Serialization.NSerializer;
using TWCore.Serialization.PWSerializer;
using TWCore.Services;

namespace Agsw.Peninsular.Api
{
	/// <summary>
	/// Api start
	/// </summary>
	public class Program
	{
		private static WebServiceSettings Settings { get; } = Core.GetSettings<WebServiceSettings>();

		/// <summary>
		/// Main method
		/// </summary>
		/// <param name="args">Arguments</param>
		public static void Main(string[] args)
		{
			Core.InitDefaults(false);
			SerializerManager.Register(new NBinarySerializer());
			SerializerManager.Register(new PWBinarySerializer());
			SerializerManager.SupressFileExtensionWarning = true;


			var backendRegister = Core.Injector.New<IDalRegister>("Backend");
			backendRegister.Register();

			var rawMaterialsRegister = Core.Injector.New<IDalRegister>("RawMaterials");
			rawMaterialsRegister.Register();

			var erpPeninsularRegister = Core.Injector.New<IDalRegister>("ErpPeninsular");
			erpPeninsularRegister.Register();

			//var storage = Core.Injector.New<IStorage>();
			//Core.Log.Storages.Add(new NotepadLogStorage());

			Core.RunService(() => WebService.Create<Startup>(builder => builder
				//.UseLibuv()
				.ConfigureKestrel(options =>
				{
					options.ListenAnyIP(50124);
					options.ListenAnyIP(50457, opt =>
					{
						opt.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http1AndHttp2;
						opt.UseHttps("pilato.es.pfx", Encoding.UTF8.GetString(new byte[] { 0x45, 0x6c, 0x50, 0x61, 0x74, 0x72, 0x30, 0x6e }));
					});
				})
			), args);
		}
	}
}
