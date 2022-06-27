/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TWCore;
using TWCore.Diagnostics.Log;
using Agsw.Peninsular.Models.Enums;
using Agsw.Peninsular.Models;
using Agsw.Peninsular.Data.Movex.Entities;
using Agsw.Peninsular.Data.Movex.Interfaces;
using Agsw.Peninsular.Data.Movex.Db2;
using Agsw.Peninsular.Models.BatchOrders;
using System.Threading;
using System.Diagnostics;
using System.IO;
using Agsw.Peninsular.Models.Utils;
// ReSharper disable UnusedMember.Global

namespace Agsw.Peninsular.Business.Utils
{
	/// <inheritdoc />
	/// <summary>
	/// Business Batch Orders
	/// </summary>
	public class UpdateOrders
	{
		private IDalCMNCMP _dalCMNCMP;
		private IDalCMNDIV _dalCMNDIV;
		private IDalOCUSMA _dalOCUSMA;
		private IDalOCUSAD _dalOCUSAD;
		private IDalMITWHL _dalMITWHL;
		private IDalOOTYPE _dalOOTYPE;
		private IDalMITMAS _dalMITMAS;
		private IDalMITMPR _dalMITMPR;
		private IDalOXCNTR _dalOXCNTR;
		private IDalOXHEAD _dalOXHEAD;
		private IDalOXLINE _dalOXLINE;
		private IDalOSYTXH _dalOSYTXH;
		private IDalOSYTXL _dalOSYTXL;
		private IDalHEDGIN _dalHEDGIN;
		private IDalTRAHED _dalTRAHED;
		private IDalOOLINM _dalOOLINM;
		private IDalOOLINE _dalOOLINE;

		private readonly OrdersSettings Settings = Core.GetSettings<OrdersSettings>();

		/// <summary>
		/// BatchOrders
		/// </summary>
		public UpdateOrders()
		{
			_dalCMNCMP = new DalCMNCMP();
			_dalCMNDIV = new DalCMNDIV();
			_dalOCUSMA = new DalOCUSMA();
			_dalOCUSAD = new DalOCUSAD();
			_dalMITWHL = new DalMITWHL();
			_dalOOTYPE = new DalOOTYPE();
			_dalMITMAS = new DalMITMAS();
			_dalMITMPR = new DalMITMPR();
			_dalOXCNTR = new DalOXCNTR();
			_dalOXHEAD = new DalOXHEAD();
			_dalOXLINE = new DalOXLINE();
			_dalOSYTXH = new DalOSYTXH();
			_dalOSYTXL = new DalOSYTXL();
			_dalHEDGIN = new DalHEDGIN();
			_dalTRAHED = new DalTRAHED();
			_dalOOLINM = new DalOOLINM();
			_dalOOLINE = new DalOOLINE();
		}

		/// <inheritdoc />
		/// <summary>
		/// Batch Orders
		/// </summary>
		public UpdateOOlineRS UpdateOrder(UpdateOOlineRQ UpdateRQ)
		{
			//var queues = Queues.GetInstance();

			var updateOrderRS = new UpdateOOlineRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Utils request process", LogLevel.Stats))
			{
				try
				{

					var lines = _dalOOLINE.GetByConoOrno(UpdateRQ.Company, UpdateRQ.OrderNumber);
					var numline = lines.Count;

					#region Modificar campo ucos para quitar error en contabilizacion.

					for (var i = 1; i < numline+1; i++)
					{
						_dalOOLINE.UpdateUcos(UpdateRQ.Company, UpdateRQ.OrderNumber, i);
						//Limpiar campo precio coste.
					}

					#endregion

				}
				catch (Exception ex)
				{
					updateOrderRS.Status = ResponseStatus.Warning;
					updateOrderRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}

				finally
				{
					updateOrderRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Order's lines update" });
					updateOrderRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return updateOrderRS;
		}
	}
}


