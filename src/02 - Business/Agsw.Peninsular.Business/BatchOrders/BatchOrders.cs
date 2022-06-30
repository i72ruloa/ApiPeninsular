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
// ReSharper disable UnusedMember.Global

namespace Agsw.Peninsular.Business.BatchOrders
{
	/// <inheritdoc />
	/// <summary>
	/// Business Batch Orders
	/// </summary>
	public class BatchOrders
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
		public BatchOrders()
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
		public async Task<BatchOrdersRS> BatchOrdersAsync(BatchOrdersRQ batchOrdersRQ)
		{
			var queues = Queues.GetInstance();

			var batchOrdersRS = new BatchOrdersRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("Batch Orders request process", LogLevel.Stats))
			{
				try
				{
					#region Verifica que la petición solicitada está en la cola
					if (!queues.BatchOrders.Contains(batchOrdersRQ))
					{
						batchOrdersRS.Status = ResponseStatus.Error;
						batchOrdersRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = "Request is not in queue" });
						batchOrdersRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return batchOrdersRS;
					}
					#endregion

					#region Espera el la petición solicitada esté la primera en la cola
					while (batchOrdersRQ != queues.BatchOrders.Peek())
					{
						Thread.Sleep(100);
					}
					#endregion

					#region Comprobaciones
					var errorMessages = new List<string>();

					#region Comprueba que la compañía existe
					var cmncmp = _dalCMNCMP.GetByCono(batchOrdersRQ.Company);
					if (cmncmp == null)
						errorMessages.Add($"No existe la compañía {batchOrdersRQ.Company.ToString().PadLeft(3, '0')}.");
					#endregion

					#region Comprueba que la división existe
					var cmndiv = _dalCMNDIV.GetByConoDivi(batchOrdersRQ.Company, batchOrdersRQ.Division);
					if (cmndiv == null)
						errorMessages.Add($"No existe la división {batchOrdersRQ.Division} para la compañía {batchOrdersRQ.Company.ToString().PadLeft(3, '0')}.");
					#endregion

					#region Comprueba que el cliente existe

					var ocusma = _dalOCUSMA.GetByConoCuno(batchOrdersRQ.Company, batchOrdersRQ.Customer);
					if (ocusma == null)
						errorMessages.Add($"El cliente {batchOrdersRQ.Customer} no existe en la compañía {batchOrdersRQ.Company.ToString().PadLeft(3, '0')}.");
					#endregion

					#region Comprueba que la dirección de entrega existe
					var ocusad = _dalOCUSAD.GetByConoCunoAdrtAdid(batchOrdersRQ.Company, batchOrdersRQ.Customer, 1M, batchOrdersRQ.DeliveryAddress);
					if (ocusad == null)
						errorMessages.Add($"La dirección de entrega {batchOrdersRQ.DeliveryAddress} no existe para el cliente {batchOrdersRQ.Customer} de la compañía {batchOrdersRQ.Company.ToString().PadLeft(3, '0')}.");
					#endregion

					#region Comprueba que el almacén existe
					var mitwhl = _dalMITWHL.GetByConoWhlo(batchOrdersRQ.Company, batchOrdersRQ.Warehouse);
					if (mitwhl == null)
						errorMessages.Add($"El almacén {batchOrdersRQ.Warehouse} no existe en la compañía {batchOrdersRQ.Company.ToString().PadLeft(3, '0')}.");
					#endregion

					#region Comprueba que el tipo de pedido existe
					var ootype = _dalOOTYPE.GetByConoOrtp(batchOrdersRQ.Company, batchOrdersRQ.OrderType);
					if (ootype == null)
						errorMessages.Add($"El tipo de pedido {batchOrdersRQ.OrderType} no existe en la compañía {batchOrdersRQ.Company.ToString().PadLeft(3, '0')}.");
					#endregion

					#region Comprueba que el pedido de cliente no existe
					var pdduplica = _dalOXLINE.GetCustomerNumber(batchOrdersRQ.Company, batchOrdersRQ.Facility, batchOrdersRQ.CustomerOrder);
					if (pdduplica > 0)
					{
						errorMessages.Add($"Pedido {batchOrdersRQ.OrderType} esta duplicado el númrto del pedido cliente {batchOrdersRQ.CustomerOrder}.");
						Core.Log.InfoBasic($"Pedido {batchOrdersRQ.OrderType} esta duplicado el númrto del pedido cliente {batchOrdersRQ.CustomerOrder}.");
					}
					
					#endregion

					#region Comprueba que los artículos existen
					var itemsUnitMeasure = new Dictionary<string, string>();
					foreach (var line in batchOrdersRQ.Lines)
					{
						var mitmas = _dalMITMAS.GetByConoItno(batchOrdersRQ.Company, line.Item);
						if (mitmas == null)
							errorMessages.Add($"El artículo {line.Item} no existe en la compañía {batchOrdersRQ.Company.ToString().PadLeft(3, '0')}.");
						else
						{
							if (!itemsUnitMeasure.ContainsKey(mitmas.MMITNO))
							{
								var mitmpr = _dalMITMPR.GetByConoItno(batchOrdersRQ.Company, line.Item);
								if (mitmpr != null)
									itemsUnitMeasure.Add(mitmas.MMITNO, mitmpr.MMSPUN);
								else
									itemsUnitMeasure.Add(mitmas.MMITNO, mitmas.MMUNMS);
							}
						}

						if (line.SaleType == "PLENO")
						{
							if (string.IsNullOrEmpty(line.OrderMetal))
								line.OrderMetal = "99999";
							else
							{
								#region Comprueba que el pedido metal existe
								if (line.OrderMetal != "99999")
								{
									var hedgin = _dalHEDGIN.GetByConoDiviBonoCuno(batchOrdersRQ.Company, batchOrdersRQ.Division, line.OrderMetal.Trim(), batchOrdersRQ.Customer.Trim());
									if (hedgin == null)
										errorMessages.Add($"El pedido metal {line.OrderMetal} no existe en la compañía {batchOrdersRQ.Company.ToString().PadLeft(3, '0')}.");
									else if (hedgin.HGSTAT != "20")
										errorMessages.Add($"El pedido metal {line.OrderMetal} no está en estado 20 en la compañía {batchOrdersRQ.Company.ToString().PadLeft(3, '0')}.");
								}
								#endregion
							}
						}
						else
						{
							#region Comprueba que la cuenta de transformación exista
							if (!string.IsNullOrEmpty(line.TransAccount))
							{
								var trahed = _dalTRAHED.GetByConoDiviTrnoCuno(batchOrdersRQ.Company, batchOrdersRQ.Division, line.TransAccount.Trim(), batchOrdersRQ.Customer.Trim());
								if (trahed == null)
									errorMessages.Add($"La cuenta de transformación {line.TransAccount} no existe para el cliente {batchOrdersRQ.Customer} de la compañía {batchOrdersRQ.Company.ToString().PadLeft(3, '0')}.");
								else if (trahed.THSTAT != "20")
									errorMessages.Add($"La cuenta de transformación {line.TransAccount} no está en estado 20 para el cliente {batchOrdersRQ.Customer} de la compañía {batchOrdersRQ.Company.ToString().PadLeft(3, '0')}.");
							}
							else
								errorMessages.Add($"La cuenta transformación {line.TransAccount} no está informada.");
							#endregion
						}

						if (line.PlanningDate == DateTime.MinValue)
						{
							line.PlanningDate = line.DeliveryDate.AddDays(((int)line.DeliveryDate.DayOfWeek + 2) * (-1));
							if (ocusma.OKCSCD != "ESP")
								line.PlanningDate = line.PlanningDate.AddDays(-7);
						}
					}
					#endregion

					if (errorMessages.Count > 0)
					{
						batchOrdersRS.Status = ResponseStatus.Error;
						foreach (var message in errorMessages)
							batchOrdersRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = message });
						batchOrdersRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return batchOrdersRS;
					}
					#endregion

					#region Recupera el último número de pedido temporal
					var bachtOrderNumber = _dalOXCNTR.GetLastOrderNumberByCono(batchOrdersRQ.Company);
					#endregion

					#region Inserta registro de control
					_dalOXCNTR.Insert(new OXCNTR
					{
						EVCONO = batchOrdersRQ.Company,
						EVORNO = bachtOrderNumber,
						EVCUNO = batchOrdersRQ.Customer,
						EVOPT1 = "1",
						EVSTAT = "10",
						EVID05 = "OIS279S1",
						EVRGDT = decimal.Parse(DateTime.Today.ToString("yyyyMMdd")),
						EVRGTM = decimal.Zero,
						EVLMDT = decimal.Parse(DateTime.Today.ToString("yyyyMMdd")),
						EVCHNO = 1M,
						EVCHID = batchOrdersRQ.User
					});
					#endregion

					#region Inserta registro de cabecera
					_dalOXHEAD.Insert(new OXHEAD
					{
						OACONO = batchOrdersRQ.Company,
						OAORNO = bachtOrderNumber,
						OAFACI = batchOrdersRQ.Facility,
						OAORTP = batchOrdersRQ.OrderType,
						OADIVI = batchOrdersRQ.Division,
						OAWHLO = batchOrdersRQ.Warehouse,
						OACUNO = batchOrdersRQ.Customer,
						OAYREF = "Certificado de calidad",
						OAORDT = decimal.Parse(batchOrdersRQ.OrderDate.ToString("yyyyMMdd")),
						OARLDT = decimal.Parse(batchOrdersRQ.DeliveryDate.ToString("yyyyMMdd")),
						OARLHM = decimal.Zero,
						OARLDZ = decimal.Parse(batchOrdersRQ.DeliveryDate.AddDays(10).ToString("yyyyMMdd")),
						OARLHZ = decimal.Zero,
						OARGDT = decimal.Parse(DateTime.Today.ToString("yyyyMMdd")),
						OARGTM = decimal.Zero,
						OABREC = "WEB",
						OACUOR = batchOrdersRQ.CustomerOrder,
 						OAAGNT = batchOrdersRQ.User,
						OALMDT = decimal.Parse(DateTime.Today.ToString("yyyyMMdd")),
						OAADID = batchOrdersRQ.DeliveryAddress,
						OACHNO = 1M,
						OACHID = batchOrdersRQ.User
					});
					#endregion

					#region Inserta registros de líneas
					foreach (var line in batchOrdersRQ.Lines)
					{ 
						#region Inserta registros de texto
						var id = decimal.Zero;
						if (!string.IsNullOrWhiteSpace(line.Remarks))
						{
							id = _dalOSYTXH.GetLastIdByCono(batchOrdersRQ.Company);

							#region Inserta registro de cabecera de texto
							_dalOSYTXH.Insert(new OSYTXH
							{
								THCONO = batchOrdersRQ.Company,
								THTXID = id,
								THTXVR = "CO02",
								THTXEI = decimal.Zero,
								THFILE = "OOLINE00",
								THKFLD = bachtOrderNumber,
								THRGDT = decimal.Parse(DateTime.Today.ToString("yyyyMMdd")),
								THRGTM = decimal.Zero,
								THLMDT = decimal.Parse(DateTime.Today.ToString("yyyyMMdd")),
								THCHNO = 1M,
								THCHID = batchOrdersRQ.User
							});
							#endregion

							#region Inserta registros de líneas de texto
							var texts = CutText(line.Remarks);
							var sort = decimal.Zero;
							foreach (var text in texts)
							{
								_dalOSYTXL.Insert(new OSYTXL
								{
									TLCONO = batchOrdersRQ.Company,
									TLTXID = id,
									TLTXVR = "CO02",
									TLLINO = ++sort,
									TLTX60 = text
								});
							}
							#endregion
						}
						#endregion

						_dalOXLINE.Insert(new OXLINE
						{
							OBCONO = batchOrdersRQ.Company,
							OBORNO = bachtOrderNumber,
							OBWHLO = batchOrdersRQ.Warehouse,
							OBPONR = line.Number * 10,
							OBSACD = 1000,
							OBPOSX = decimal.Zero,
							OBITNO = line.Item,
							OBORQT = line.Quantity,
							OBORQA = line.Quantity,
							OBSAPR = (line.Price + line.Extra)/ 1000 ,
							OBPRMO = "8",
							OBSPUN = itemsUnitMeasure[line.Item],
							OBDWDT = decimal.Parse(line.DeliveryDate.ToString("yyyyMMdd")),
							OBPLDT = decimal.Parse(line.PlanningDate.ToString("yyyyMMdd")),
							OBPROJ = line.OrderMetal,
							OBELNO = line.TransAccount,
							OBPOTX = id,
							OBRGDT = decimal.Parse(DateTime.Today.ToString("yyyyMMdd")),
							OBRGTM = decimal.Zero,
							OBLMDT = decimal.Parse(DateTime.Today.ToString("yyyyMMdd")),
							OBCHNO = 1M,
							OBCHID = batchOrdersRQ.User
						});

					}
					#endregion

					batchOrdersRS.BachtOrderNumber = bachtOrderNumber;

					#region Lanza el pedido por Lotes
					Core.Log.InfoDetail(Environment.CurrentDirectory);
					var users = Settings.Users.Split(';');
					if (Array.IndexOf(users, batchOrdersRQ.User.ToUpper()) >= 0)
					{
						var startInfo = new ProcessStartInfo
						{
							CreateNoWindow = false,
							UseShellExecute = false,
							//FileName = Path.Combine(Environment.CurrentDirectory + @"\bin\Debug\netcoreapp2.2", "Agsw.Peninsular.AS400.exe"),
							FileName = Path.Combine(Environment.CurrentDirectory, "Agsw.Peninsular.AS400.exe"),
							WindowStyle = ProcessWindowStyle.Hidden
						};
						startInfo.ArgumentList.Add(batchOrdersRQ.Company.ToString().PadLeft(3, '0'));
						startInfo.ArgumentList.Add(bachtOrderNumber);
						try
						{
							if (Settings.BachOrdersWait)
							{
								using (var exeProcess = Process.Start(startInfo))
								{
									exeProcess.WaitForExit();
									var exitCode = exeProcess.ExitCode.ToString();
									batchOrdersRS.BachtOrderStatus = exitCode.Substring(0, 2);
									batchOrdersRS.OrderNumber = exitCode.Substring(2);

									#region Inserta registros observaciones
									foreach (var line in batchOrdersRQ.Lines)
									{

										//	if (!string.IsNullOrEmpty(line.Observations))
										//	{
										if (line.Observations.Length > 14)
											line.Observations = line.Observations.Substring(0, 14);

										_dalOOLINM.Insert(new OOLINM
										{
											OMCONO = batchOrdersRQ.Company,
											OMORNO = batchOrdersRS.OrderNumber,
											OMPONR = line.Number,
											OMPOSX = decimal.Zero,
											OMPOTR = 0,
											OMDIEX = decimal.Zero,
											OMOBMR = line.Observations,
											OMRGDT = decimal.Parse(DateTime.Today.ToString("yyyyMMdd")),
											OMRGTM = decimal.Zero,
											OMLMDT = decimal.Parse(DateTime.Today.ToString("yyyyMMdd")),
											OMCHNO = 1M,
											OMCHID = batchOrdersRQ.User
										});
										//Modificar campo ucos para quitar error en contabilizacion.
										//Logs.Log.Warning($"Unit of measurement {mitmas.MMPUUN} for item {line.Item.Trim()} does not exist for line {line.LineNumber}");
										Core.Log.InfoBasic($"OOline a modificar: {batchOrdersRS.OrderNumber} linea {line.Number}");
										var result = _dalOOLINE.UpdateUcos(batchOrdersRQ.Company, batchOrdersRS.OrderNumber, line.Number);
										Core.Log.InfoBasic($"Registros modificados:{result}");
									}
									//}
									#endregion
							
								}
							}
							else
								Process.Start(startInfo);
						}
						catch (Exception ex)
						{
							batchOrdersRS.Status = ResponseStatus.Warning;
							batchOrdersRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
							Core.Log.Write(ex);
						}
					}
					#endregion

					batchOrdersRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					batchOrdersRS.Status = ResponseStatus.Error;
					batchOrdersRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					queues.BatchOrders.Dequeue();
					batchOrdersRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return batchOrdersRS;
		}


		private List<string> CutText(string text)
		{
			text = text.Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');
			var texts = new List<string>();

			while (text.Length > 60)
			{
				var txt60 = text.Substring(0, 60);
				var idx = txt60.LastIndexOf(" ");
				txt60 = text.Substring(0, idx);
				texts.Add(txt60);
				text = text.Substring(idx).Trim();
			}

			texts.Add(text);
			return texts;
		}
	}
}
