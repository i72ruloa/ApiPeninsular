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
using Agsw.RawMaterials.Data.Interfaces;
using Agsw.Requirements.Data.Interfaces;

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

			var RequirementsRegister = Core.Injector.New<IDalRegister>("Requirements");
			RequirementsRegister.Register();

			var _dalList = Core.Injector.New<IDalList>();
			var _dalListValue = Core.Injector.New<IDalListValue>();

			var lists = _dalList.GetAll().ToList();
			var listValues = _dalListValue.GetByListId(lists[0].ListId);

			var test5 = string.Empty;

			
			//IDalOXCNTR dalOXCNTR = new DalOXCNTR();
			//IDalOXHEAD dalOXHEAD = new DalOXHEAD();
			//IDalOOLINE dalOXLINE = new DalOXLINE();
			//IDalOXADRE dalOXADRE = new DalOXADRE();

			//var numeroPedidoTmp = "9000014";

			//dalOXCNTR.Insert(new OXCNTR
			//{
			//	EVCONO = 900M,
			//	EVORNO = numeroPedidoTmp,
			//	EVCUNO = "2000213",
			//	EVOPT1 = "1",
			//	EVSTAT = "10",
			//	EVID05 = "OIS078S1",
			//	EVRGDT = decimal.Parse(DateTime.Today.ToString("yyyyMMdd")),
			//	EVRGTM = decimal.Zero,
			//	EVLMDT = decimal.Parse(DateTime.Today.ToString("yyyyMMdd")),
			//	EVCHNO = 1M,
			//	EVCHID = "MANUEL"
			//});

			//dalOXHEAD.Insert(new OXHEAD
			//{
			//	OACONO = 900M,
			//	OAORNO = numeroPedidoTmp,
			//	OAORTP = "NOR",
			//	OAWHLO = "PDL",
			//	OACUNO = "2000213",
			//	OAORDT = decimal.Parse(DateTime.Today.ToString("yyyyMMdd")),
			//	OARLDT = decimal.Parse(DateTime.Today.AddDays(10).ToString("yyyyMMdd")),
			//	OARLHM = decimal.Zero,
			//	OARLDZ = decimal.Parse(DateTime.Today.AddDays(10).ToString("yyyyMMdd")),
			//	OARLHZ = decimal.Zero,
			//	OARGDT = decimal.Parse(DateTime.Today.ToString("yyyyMMdd")),
			//	OARGTM = decimal.Parse(DateTime.Now.AddHours(-1).ToString("HHmmss")),
			//	OALMDT = decimal.Parse(DateTime.Today.ToString("yyyyMMdd")),
			//	OACHNO = 1M,
			//	OACHID = "MANUEL"
			//});

			//dalOXLINE.Insert(new OXLINE
			//{
			//	OBCONO = 900M,
			//	OBORNO = numeroPedidoTmp,
			//	OBWHLO = "PDL",
			//	OBPONR = 10M,
			//	OBPOSX = decimal.Zero,
			//	OBITNO = "R0350008",
			//	OBORQT = 10M,
			//	OBORQA = 10M,
			//	OBSAPR = 100.65M,
			//	OBSPUN = "KG",
			//	OBDWDT = decimal.Parse(DateTime.Today.AddDays(10).ToString("yyyyMMdd")),
			//	OBPLDT = decimal.Parse(DateTime.Today.AddDays(10).ToString("yyyyMMdd")),
			//	OBPROJ = "99999",
			//	OBELNO = string.Empty,
			//	OBRGDT = decimal.Parse(DateTime.Today.ToString("yyyyMMdd")),
			//	OBRGTM = decimal.Zero,
			//	OBLMDT = decimal.Parse(DateTime.Today.ToString("yyyyMMdd")),
			//	OBCHNO = 1M,
			//	OBCHID = "MANUEL"
			//});
		}
	}
}
