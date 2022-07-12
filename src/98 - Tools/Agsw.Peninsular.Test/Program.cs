/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using TWCore;
using TWCore.Data;
using Agsw.Peninsular.Data.Movex.Entities;
using Agsw.Peninsular.Data.Movex.Interfaces;
using Agsw.Peninsular.Data.Movex.Db2;
using Agsw.Peninsular.Data.Interfaces.REQ;
using Agsw.ErpPeninsular.Data.Interfaces;

// ReSharper disable UnusedParameter.Local
// ReSharper disable ClassNeverInstantiated.Global

namespace Agsw.Peninsular.Data.Backend.Test
{
	internal class Program
	{
		private static void Main(string[] args)
		{
			Core.InitDefaults();
			var backendRegister = Core.Injector.New<IDalRegister>("Backend");
			backendRegister.Register();
			//var _dalConnection = Core.Injector.New<IDalConnection>();
			//var connections = _dalConnection.GetAll();

			//var RawMaterialsRegister = Core.Injector.New<IDalRegister>("RawMaterials");
			//RawMaterialsRegister.Register();
			//var _dalZebraUser = Core.Injector.New<IDalZebraUser>();
			//var zebraUser = _dalZebraUser.GetByAccount("MMM");




			var erpPeninsularRegister = Core.Injector.New<IDalRegister>("ErpPeninsular");
			erpPeninsularRegister.Register();
			var _dalColada = Core.Injector.New<IDalColada>();
			var aleaciones = _dalColada.GetByColada("22F2157");









			//var _dalList = Core.Injector.New<IDalList>();
			//var _dalListValue = Core.Injector.New<IDalListValue>();

			//var lists = _dalList.GetAll().ToList();
			//var listValues = _dalListValue.GetByListId(lists[0].ListId);



			//IDalSTOCK dalSTOCK = new DalSTOCK();
			//var stocks = dalSTOCK.GetByConoWhlo(1M, "PDL");
		}
	}
}
