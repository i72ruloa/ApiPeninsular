using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Peninsular.Api.Client.Api;
using Peninsular.Windows;
using Agsw.Peninsular.Models.Zebra.Entries;
using Agsw.Peninsular.Models.Zebra.Deliveries;
using Agsw.Peninsular.Models.Zebra.Pickings;
using Agsw.Peninsular.Models.Enums;
using System.IO;
using System.Windows.Media.Imaging;
using Agsw.Peninsular.Models.QueryAnalyzer.Security;
using Microsoft.VisualBasic;

namespace Peninsular.UserControls.Pickings
{
	/// <summary>
	/// Lógica de interacción para PickingCheck.xaml
	/// </summary>
	public partial class PickingCheck : UserControl
	{
		public delegate void EventHandler(Object sender, object e);
		public event EventHandler EhOpacity;
		private User _user;
		private List<string> _picturesFile;
		private List<byte[]> _picturesBytes;
		private int _picturesIndex;
		public PickingCheck(User user)
		{
			InitializeComponent();
			_user = user;

			var file = Path.Combine(Environment.CurrentDirectory + "\\Assets\\Icons", "arrow-previous.png");
			var biImg = new BitmapImage();
			var ms = new MemoryStream(File.ReadAllBytes(file));
			biImg.BeginInit();
			biImg.StreamSource = ms;
			biImg.EndInit();
			var imgSrc = biImg as ImageSource;
			BtPicturePrevious.Source = imgSrc;

			file = Path.Combine(Environment.CurrentDirectory + "\\Assets\\Icons", "arrow-next.png");
			biImg = new BitmapImage();
			ms = new MemoryStream(File.ReadAllBytes(file));
			biImg.BeginInit();
			biImg.StreamSource = ms;
			biImg.EndInit();
			imgSrc = biImg as ImageSource;
			BtPictureNext.Source = imgSrc;
		}
		private bool _loading = false;

		protected virtual void MainOpacity(object e)
		{
			if (e != null)
			{
				if (e is double environment)
					EhOpacity(this, e);
			}
		}
		private void UserControl_Loaded(object sender, RoutedEventArgs e)
		{
			_loading = true;
			DpDateFrom.SelectedDate = DateTime.Today;
			DpDateTo.SelectedDate = DateTime.Today;
			_loading = false;
			PickingDisplayPanel(1);
			LvPickingsRefresh();
			LvEntriesRefresh();
		}

		#region Pickings
		private void LvPickingsRefresh()
		{
			LvPickingsRefresh(Guid.Empty);
		}
		private void LvPickingsRefresh(Guid id_picking)
		{
			if (_loading) return;
			this.Cursor = Cursors.Wait;

			var dateFrom = new DateTime(DpDateFrom.SelectedDate.Value.Year, DpDateFrom.SelectedDate.Value.Month, DpDateFrom.SelectedDate.Value.Day);
			var dateTo = new DateTime(DpDateTo.SelectedDate.Value.Year, DpDateTo.SelectedDate.Value.Month, DpDateTo.SelectedDate.Value.Day, 23, 59, 59);

			var pickingGetByDateRangeApi = new PickingGetByDateRangeApi();
			var pickingGetByDateRangeRQ = new PickingGetByDateRangeRQ { DateFrom = dateFrom, DateTo = dateTo };
			var pickingGetByDateRangeRS = pickingGetByDateRangeApi.Post(pickingGetByDateRangeRQ);
			if (pickingGetByDateRangeRS.Status == "Ok" && pickingGetByDateRangeRS.Response.Status == ResponseStatus.Success)
			{
				var pickingList = new List<PickingList>();
				foreach (var picking in pickingGetByDateRangeRS.Response.Pickings)
				{
					pickingList.Add(new PickingList
					{
						Date = picking.Timestamp.ToString("dd/MM/yyyy"),
						Id = picking.Id,
						Id_Entry = picking.Id_Entry,
						Id_Company = picking.Id_Company,
						Transporter = $"{picking.Id_Transporter} - {picking.Name_Transporter}",
						Nif = picking.Nif,
						Plate1 = picking.Plate_1,
						Plate2 = picking.Plate_2,
						Code = picking.Code,
						Weight = picking.Weight.ToString("###,###,##0"),
						StatusText = picking.Status == ZebraPickingStatus.Preparation ? "En preparación" : picking.Status == ZebraPickingStatus.Ready ? "Listo" : picking.Status == ZebraPickingStatus.Assigned ? "Asignado a un dispositivo" : "Completado",
						Device = picking.Device,
						Status = picking.Status
					});
				}
				LvPickings.ItemsSource = pickingList;
			}
			else
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}

			if (id_picking != Guid.Empty)
			{
				foreach (var item in LvPickings.Items)
				{
					if (((PickingList)item).Id == id_picking)
					{
						LvPickings.SelectedItem = item;
						break;
					}
				}
			}
			LvPickings_SelectionChanged(LvEntries, null);
			this.Cursor = Cursors.Arrow;
			LvPickings.Focus();
		}
		private void LvPickings_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (LvPickings.SelectedItems.Count > 0)
			{
				var picking = (PickingList)LvPickings.SelectedItem;

				BtPickingDelivery.IsEnabled = true;
				MnPickingDelivery.IsEnabled = true;
				BtPickingPicture.IsEnabled = true;
				MnPickingPicture.IsEnabled = true;
				BtPickingLog.IsEnabled = true;
				MnPickingLog.IsEnabled = true;
				MnPickingStatus.IsEnabled = true;
				if (picking.Status == ZebraPickingStatus.Preparation)
				{
					BtPickingDelete.IsEnabled = true;
					MnPickingDelete.IsEnabled = true;
				}
				else
				{
					BtPickingDelete.IsEnabled = false;
					MnPickingDelete.IsEnabled = false;
				}
			}
			else
			{
				BtPickingDelivery.IsEnabled = false;
				MnPickingDelivery.IsEnabled = false;
				BtPickingPicture.IsEnabled = false;
				MnPickingPicture.IsEnabled = false;
				BtPickingLog.IsEnabled = false;
				MnPickingLog.IsEnabled = false;
				BtPickingDelete.IsEnabled = false;
				MnPickingDelete.IsEnabled = false;
				MnPickingStatus.IsEnabled = false;
			}
		}
		private void LvPickings_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			BtPickingDelivery_Click(BtPickingDelivery, new RoutedEventArgs());
		}

		private void BtPickingDelivery_Click(object sender, RoutedEventArgs e)
		{
			if (LvPickings.SelectedItems.Count > 0)
			{
				PickingDisplayPanel(2);
				LvDeliveryRefresh((PickingList)LvPickings.SelectedItem);
			}
		}
		private void BtPickingDelete_Click(object sender, RoutedEventArgs e)
		{

			if (LvPickings.SelectedItems.Count > 0)
			{
				MainOpacity(0.5d);
				var picking = (PickingList)LvPickings.SelectedItem;
				if (Message.ShowWindow($"¿Desea eliminar el picking {picking.Id_Entry}?", Message.MessageType.YesNo) == Message.MessageReturn.Yes)
				{
					var pickingDelApi = new PickingDelApi();
					var pickingDelRQ = new PickingDelRQ { Id_Picking = picking.Id };
					var pickingDelRS = pickingDelApi.Post(pickingDelRQ);
					if (pickingDelRS.Status == "Ok" && pickingDelRS.Response.Status == ResponseStatus.Success)
					{
						LvPickingsRefresh();
						LvEntriesRefresh();
					}
					else
					{
						MainOpacity(0.5d);
						Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
						MainOpacity(1d);
					}
				}
				MainOpacity(1d);
			}
		}
		private void BtPickingPicture_Click(object sender, RoutedEventArgs e)
		{
			PickingDisplayPanel(3);

			var picking = (PickingList)LvPickings.SelectedItem;
			LbPictureIdEntry.Content = picking.Id_Entry.ToString();
			LbPictureTransporter.Content = picking.Transporter;
			LbPictureNif.Content = picking.Nif;
			LbPicturePlate.Content = picking.Plate1;
			if (!string.IsNullOrEmpty(picking.Plate2))
				LbPicturePlate.Content += $" - {picking.Plate2}";
			LbPictureWeight.Content = picking.Weight;

			ImPicture.Source = null;
			var pickingGetPicturesApi = new PickingGetPicturesApi();
			var pickingGetPicturesRQ = new PickingGetPicturesRQ { Id_Picking = picking.Id };
			var pickingGetPicturesRS = pickingGetPicturesApi.Post(pickingGetPicturesRQ);
			if (pickingGetPicturesRS.Status == "Ok" && pickingGetPicturesRS.Response.Status == ResponseStatus.Success)
			{
				_picturesFile = pickingGetPicturesRS.Response.Pictures;
				_picturesIndex = -1;
				if (_picturesFile.Count > 0)
				{
					_picturesIndex = 0;
					var pickingGetPictureApi = new PickingGetPictureApi();
					var pickingGetPictureRQ = new PickingGetPictureRQ { Id_Picking = picking.Id, Picture = _picturesFile[0] };
					var pickingGetPictureRS = pickingGetPictureApi.Post(pickingGetPictureRQ);
					if (pickingGetPictureRS.Status == "Ok" && pickingGetPictureRS.Response.Status == ResponseStatus.Success)
					{
						_picturesBytes = new List<byte[]>
						{
							pickingGetPictureRS.Response.Picture
						};

						var biImg = new BitmapImage();
						var ms = new MemoryStream(_picturesBytes[0]);
						biImg.BeginInit();
						biImg.StreamSource = ms;
						biImg.EndInit();
						var imgSrc = biImg as ImageSource;
						ImPicture.Source = imgSrc;
					}
				}
				PictureBottonStatus();
			}
			else
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}
		}
		private void BtPickingLog_Click(object sender, RoutedEventArgs e)
		{
			PickingDisplayPanel(4);

			var picking = (PickingList)LvPickings.SelectedItem;
			LbLogIdEntry.Content = picking.Id_Entry.ToString();
			LbLogTransporter.Content = picking.Transporter;
			LbLogNif.Content = picking.Nif;
			LbLogPlate.Content = picking.Plate1;
			if (!string.IsNullOrEmpty(picking.Plate2))
				LbLogPlate.Content += $" - {picking.Plate2}";
			LbLogWeight.Content = picking.Weight;

			var pickingGetLogsApi = new PickingGetLogsApi();
			var pickingGetLogsRQ = new PickingGetLogsRQ { Id_Picking = picking.Id };
			var pickingGetLogsRS = pickingGetLogsApi.Post(pickingGetLogsRQ);
			if (pickingGetLogsRS.Status == "Ok" && pickingGetLogsRS.Response.Status == ResponseStatus.Success)
			{
				var logList = new List<LogList>();
				foreach (var log in pickingGetLogsRS.Response.Logs)
				{
					logList.Add(new LogList
					{
						Timestamp = log.Timestamp.ToString("dd/MM/yyyy HH:mm:ss"),
						Category = log.Category.ToString(),
						Message = log.Text
					});
				}
				LvLogs.ItemsSource = logList;
			}
			else
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}
		}
		private void BtPickingRefresh_Click(object sender, RoutedEventArgs e)
		{
			if (LvPickings.SelectedItems.Count > 0)
				LvPickingsRefresh(((PickingList)LvPickings.SelectedItem).Id);
			else
				LvPickingsRefresh();

			if (LvEntries.SelectedItems.Count > 0)
				LvEntriesRefresh(((Entry)LvEntries.SelectedItem).Id_Entry);
			else
				LvEntriesRefresh();
		}
		private void MnPickingDelivery_Click(object sender, RoutedEventArgs e)
		{
			BtPickingDelivery_Click(BtPickingDelivery, new RoutedEventArgs());
		}
		private void MnPickingDelete_Click(object sender, RoutedEventArgs e)
		{
			BtPickingDelete_Click(BtPickingDelete, new RoutedEventArgs());
		}
		private void MnPickingPicture_Click(object sender, RoutedEventArgs e)
		{
			BtPickingPicture_Click(BtPickingPicture, new RoutedEventArgs());
		}
		private void MnPickingLog_Click(object sender, RoutedEventArgs e)
		{
			BtPickingLog_Click(BtPickingLog, new RoutedEventArgs());
		}
		private void MnPickingRefresh_Click(object sender, RoutedEventArgs e)
		{
			BtPickingRefresh_Click(BtPickingRefresh, new RoutedEventArgs());
		}
		private void MnPickingStatusPreparation_Click(object sender, RoutedEventArgs e)
		{
			PickingStatusChange(ZebraPickingStatus.Preparation);
		}
		private void MnPickingStatusReady_Click(object sender, RoutedEventArgs e)
		{
			PickingStatusChange(ZebraPickingStatus.Ready);
		}
		private void MnPickingStatusAssigned_Click(object sender, RoutedEventArgs e)
		{
			PickingStatusChange(ZebraPickingStatus.Assigned);
		}
		private void MnPickingStatusCompleted_Click(object sender, RoutedEventArgs e)
		{
			PickingStatusChange(ZebraPickingStatus.Completed);

			//if (LvPickings.SelectedItems.Count > 0)
			//{
			//	var picking = (PickingList)LvPickings.SelectedItem;
			//	var pickingCloseApi = new PickingCloseApi();
			//	var pickingCloseRQ = new PickingCloseRQ { Id_Picking = picking.Id, Pictures = new List<byte[]>(), Logs = new List<string>() };

			//	pickingCloseRQ.Logs.Add("Test 1");
			//	pickingCloseRQ.Logs.Add("Test 2");
			//	pickingCloseRQ.Logs.Add("Test 3");

			//	var picture1 = File.ReadAllBytes(@"C:\Temp\Logo1.png");
			//	pickingCloseRQ.Pictures.Add(picture1); 
			//	pickingCloseRQ.Pictures.Add(picture1); 
			//	pickingCloseRQ.Pictures.Add(picture1);

			//	var pickingCloseRS = pickingCloseApi.Post(pickingCloseRQ);
			//	if (pickingCloseRS.Status == "Ok" && pickingCloseRS.Response.Status == ResponseStatus.Success)
			//		LvPickingsRefersh();
			//	else
			//	{
			//		MainOpacity(0.5d);
			//		Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
			//		MainOpacity(1d);
			//	}
			//}

		}
		private void BtPicturePrevious_MouseDown(object sender, MouseButtonEventArgs e)
		{
			if (_picturesIndex > 0)
			{
				_picturesIndex--;
				var biImg = new BitmapImage();
				var ms = new MemoryStream(_picturesBytes[_picturesIndex]);
				biImg.BeginInit();
				biImg.StreamSource = ms;
				biImg.EndInit();

				var imgSrc = biImg as ImageSource;
				ImPicture.Source = imgSrc;
			}

			PictureBottonStatus();
		}
		private void BtPictureNext_MouseDown(object sender, MouseButtonEventArgs e)
		{
			if (_picturesIndex < _picturesFile.Count - 1)
			{
				_picturesIndex++;

				if (_picturesBytes.Count - 1 < _picturesIndex)
				{
					var picking = (PickingList)LvPickings.SelectedItem;
					var pickingGetPictureApi = new PickingGetPictureApi();
					var pickingGetPictureRQ = new PickingGetPictureRQ { Id_Picking = picking.Id, Picture = _picturesFile[_picturesIndex] };
					var pickingGetPictureRS = pickingGetPictureApi.Post(pickingGetPictureRQ);
					if (pickingGetPictureRS.Status == "Ok" && pickingGetPictureRS.Response.Status == ResponseStatus.Success)
					{
						_picturesBytes.Add(pickingGetPictureRS.Response.Picture);
					}
				}

				var biImg = new BitmapImage();
				var ms = new MemoryStream(_picturesBytes[_picturesIndex]);
				biImg.BeginInit();
				biImg.StreamSource = ms;
				biImg.EndInit();
				var imgSrc = biImg as ImageSource;
				ImPicture.Source = imgSrc;
			}

			PictureBottonStatus();
		}
		private void PictureBottonStatus()
		{
			if (_picturesIndex == -1 || _picturesIndex == 0)
				BtPicturePrevious.Visibility= Visibility.Hidden;
			else
				BtPicturePrevious.Visibility = Visibility.Visible;

			if (_picturesIndex == _picturesFile.Count - 1)
				BtPictureNext.Visibility = Visibility.Hidden;
			else
				BtPictureNext.Visibility = Visibility.Visible;

			LbPicture.Content = $"Foto {_picturesIndex + 1} de {_picturesFile.Count}";
		}
		private void PickingStatusChange(ZebraPickingStatus status)
		{
			if (LvPickings.SelectedItems.Count > 0)
			{
				var picking = (PickingList)LvPickings.SelectedItem;
				var pickingUpdStatusApi = new PickingUpdStatusApi();
				var pickingUpdStatusRQ = new PickingUpdStatusRQ { Id_Picking = picking.Id, Status = status };
				var pickingUpdStatusRS = pickingUpdStatusApi.Post(pickingUpdStatusRQ);
				if (pickingUpdStatusRS.Status == "Ok" && pickingUpdStatusRS.Response.Status == ResponseStatus.Success)
					LvPickingsRefresh();
				else
				{
					MainOpacity(0.5d);
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
					MainOpacity(1d);
				}
			}
		}

		private void PickingDisplayPanel(int panel)
		{
			switch (panel)
			{
				case 1:
					PickingPanel1.Visibility = Visibility.Visible;
					PickingPanel2.Visibility = Visibility.Collapsed;
					PickingPanel3.Visibility = Visibility.Collapsed;
					PickingPanel4.Visibility = Visibility.Collapsed;
					break;
				case 2:
					PickingPanel1.Visibility = Visibility.Collapsed;
					PickingPanel2.Visibility = Visibility.Visible;
					PickingPanel3.Visibility = Visibility.Collapsed;
					PickingPanel4.Visibility = Visibility.Collapsed;
					break;
				case 3:
					PickingPanel1.Visibility = Visibility.Collapsed;
					PickingPanel2.Visibility = Visibility.Collapsed;
					PickingPanel3.Visibility = Visibility.Visible;
					PickingPanel4.Visibility = Visibility.Collapsed;
					break;
				case 4:
					PickingPanel1.Visibility = Visibility.Collapsed;
					PickingPanel2.Visibility = Visibility.Collapsed;
					PickingPanel3.Visibility = Visibility.Collapsed;
					PickingPanel4.Visibility = Visibility.Visible;
					break;
			}
		}
		private void DpDateFrom_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
		{
			if (DpDateTo.SelectedDate != null && DpDateFrom.SelectedDate.Value > DpDateTo.SelectedDate.Value)
				DpDateTo.SelectedDate = DpDateFrom.SelectedDate.Value;
			LvPickingsRefresh();
		}
		private void DpDateTo_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
		{
			if (DpDateTo.SelectedDate.Value < DpDateFrom.SelectedDate.Value)
				DpDateFrom.SelectedDate = DpDateTo.SelectedDate.Value;
			LvPickingsRefresh();
		}

		public class PickingList
		{
			public string Date { get; set; }
			public Guid Id { get; set; }
			public int Id_Entry { get; set; }
			public int Id_Company { get; set; }
			public string Transporter { get; set; }
			public string Nif { get; set; }
			public string Plate1 { get; set; }
			public string Plate2 { get; set; }
			public string Code { get; set; }
			public string Weight { get; set; }
			public string StatusText { get; set; }
			public string Device { get; set; }
			public ZebraPickingStatus Status { get; set; }
		}

		public class LogList
		{
			public string Timestamp { get; set; }
			public string Category { get; set; }
			public string Message { get; set; }
		}
		#endregion

		#region Entries
		private void LvEntriesRefresh()
		{
			LvEntriesRefresh(0);
		}
		private void LvEntriesRefresh(int id_entry)
		{
			this.Cursor = Cursors.Wait;
			var entryGetAllApi = new EntryGetAllApi();
			var entryGetAllRQ = new EntryGetAllRQ();
			var entryGetAllRS = entryGetAllApi.Post(entryGetAllRQ);
			if (entryGetAllRS.Status == "Ok" && entryGetAllRS.Response.Status == ResponseStatus.Success)
				LvEntries.ItemsSource = entryGetAllRS.Response.Entries;
			else
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}

			if (id_entry != 0)
			{
				foreach (var item in LvEntries.Items)
				{
					if (((Entry)item).Id_Entry == id_entry)
					{
						LvEntries.SelectedItem = item;
						break;
					}
				}
			}
			this.Cursor = Cursors.Arrow;
		}
		private void LvEntries_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			if (LvEntries.SelectedItems.Count > 0)
			{
				var entry = (Entry)LvEntries.SelectedItem;

				var pickingAddApi = new PickingAddApi();
				var pickingAddRQ = new PickingAddRQ { Id_Entry = entry.Id_Entry, User = _user.Account };
				var pickingAddRS = pickingAddApi.Post(pickingAddRQ);
				if (pickingAddRS.Status == "Ok" && pickingAddRS.Response.Status == ResponseStatus.Success)
				{
					LvPickingsRefresh(pickingAddRS.Response.Id_Picking);
					LvEntriesRefresh();
				}
				else
				{
					MainOpacity(0.5d);
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
					MainOpacity(1d);
				}
			}
		}
		#endregion

		#region Deliveries
		private void LvDeliveryRefresh(PickingList picking)
		{
			LvDeliveryRefresh(picking, string.Empty);
		}
		private void LvDeliveryRefresh(PickingList picking, string delivery)
		{
			this.Cursor = Cursors.Wait;
			LbDeliveryIdEntry.Content = picking.Id_Entry.ToString();
			LbDeliveryTransporter.Content = picking.Transporter;
			LbDeliveryNif.Content = picking.Nif;
			LbDeliveryNif.Content = picking.Id_Company;
			LbDeliveryPlate.Content = picking.Plate1;
			if (!string.IsNullOrEmpty(picking.Plate2))
				LbDeliveryPlate.Content += $" - {picking.Plate2}";

			var eeliveryGetByPickingApi = new DeliveryGetByPickingApi();
			var deliveryGetByPickingRQ = new DeliveryGetByPickingRQ { Id_Picking = picking.Id };
			var deliveryGetByPickingRS = eeliveryGetByPickingApi.Post(deliveryGetByPickingRQ);
			if (deliveryGetByPickingRS.Status == "Ok" && deliveryGetByPickingRS.Response.Status == ResponseStatus.Success)
			{
				var key = string.Empty;
				var deliveryList = new List<DeliveryList>();
				var deliveries = deliveryGetByPickingRS.Response.Deliveries;
				var totalWeight = decimal.Zero;

				foreach (var dl in deliveries)
				{
					if (key != $"{dl.Cono}|{dl.Divi}|{dl.Cuno}|{dl.Orno}|{dl.Dlix}")
					{
						var weight = deliveries.Where(i => i.Cono == dl.Cono && i.Divi == dl.Divi && i.Cuno == dl.Cuno && i.Orno == dl.Orno && i.Dlix == dl.Dlix).Sum(i => i.Trqt);
						totalWeight += weight;

						deliveryList.Add(new DeliveryList
						{
							Company = dl.Cono,
							Division = dl.Divi,
							Customer = $"{dl.Cuno} - {dl.Cunm}",
							Delivery = $"{dl.Orno} - {dl.Dlix.ToString("####0")}",
							Weight = weight.ToString("###,###,##0"),
							Cuno = dl.Cuno,
							Orno = dl.Orno,
							Dlix = dl.Dlix,
							Tag = deliveries.Where(i => i.Cono == dl.Cono && i.Divi == dl.Divi && i.Cuno == dl.Cuno && i.Orno == dl.Orno && i.Dlix == dl.Dlix).ToList()
						});
						key = $"{dl.Cono}|{dl.Divi}|{dl.Cuno}|{dl.Orno}|{dl.Dlix}";
					}
				}
				LvDeliveries.ItemsSource = deliveryList;
				LbDeliveryWeight.Content = totalWeight.ToString("###,###,##0");
			}
			else
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}
			LvDeliveries_SelectionChanged(LvDeliveries, null);
			this.Cursor = Cursors.Arrow;
		}
		private void LvDeliveries_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (LvDeliveries.SelectedItems.Count == 0)
			{
				BtDeliveryDelete.IsEnabled = false;
				LvOrderLines.ItemsSource = null;
			}
			else
			{
				BtDeliveryDelete.IsEnabled = true;
				var delivery = (DeliveryList)LvDeliveries.SelectedItem;
				var lines = delivery.Tag.Where(i => i.Cono == delivery.Company && i.Divi == delivery.Division && i.Cuno == delivery.Cuno && i.Orno == delivery.Orno && i.Dlix == delivery.Dlix).OrderBy(i => i.Ponr).ToList();
				var lineList = new List<LineList>();
				var key = string.Empty;
				foreach (var line in lines)
				{
					if (key != $"{line.Ponr}|{line.Itno}")
					{
						lineList.Add(new LineList
						{
							Line = line.Ponr,
							Code = line.Itno,
							Item = line.Fuds,
							Weight = delivery.Tag.Where(i => i.Cono == delivery.Company && i.Divi == delivery.Division && i.Cuno == delivery.Cuno && i.Orno == delivery.Orno && i.Dlix == delivery.Dlix && i.Ponr == line.Ponr && i.Itno == line.Itno).Sum(i => i.Trqt).ToString("###,###,##0")
						});
						key = $"{line.Ponr}|{line.Itno}";
					}
				}
				LvOrderLines.ItemsSource = lineList;
			}

			var picking = (PickingList)LvPickings.SelectedItem;
			if (picking.Status == ZebraPickingStatus.Preparation)
				BtDeliveryAdd.IsEnabled = true;
			else
			{
				BtDeliveryAdd.IsEnabled = false;
				BtDeliveryDelete.IsEnabled = false;
			}
		}
		private void LvDeliveries_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{

		}
		private void LvOrderLines_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (LvOrderLines.SelectedItems.Count == 0)
				LvTickets.ItemsSource = null;
			else
			{
				var delivery = (DeliveryList)LvDeliveries.SelectedItem;
				var line = (LineList)LvOrderLines.SelectedItem;
				var tickets = delivery.Tag.Where(i => i.Cono == delivery.Company && i.Divi == delivery.Division && i.Cuno == delivery.Cuno && i.Orno == delivery.Orno && i.Dlix == delivery.Dlix && i.Ponr == line.Line && i.Itno == line.Code).OrderBy(i => i.Bano).ToList();
				var ticketList = new List<TicketList>();
				foreach (var ticket in tickets)
				{
					ticketList.Add(new TicketList
					{
						Ticket = ticket.Bano,
						Reference = ticket.Bref,
						Weight = ticket.Trqt.ToString("###,###,##0"),
						ReportTimestamp = ticket.ReportTimestamp.ToString("dd/MM/yyyy HH:mm:ss"),
						ReportWeight = ticket.ReportWeight.ToString("###,###,##0")
					});
				}
				LvTickets.ItemsSource = ticketList;
			}
		}

		private void BtDeliveryAdd_Click(object sender, RoutedEventArgs e)
		{
			MainOpacity(0.5d);
			if (Deliveries.ShowWindow(((PickingList)LvPickings.SelectedItem).Id))
				LvDeliveryRefresh((PickingList)LvPickings.SelectedItem);
			MainOpacity(1d);
		}
		private void BtDeliveryDelete_Click(object sender, RoutedEventArgs e)
		{
			if (LvPickings.SelectedItems.Count > 0)
			{
				MainOpacity(0.5d);
				var delivery = (DeliveryList)LvDeliveries.SelectedItem;
				if (Message.ShowWindow($"¿Desea quitar la entrega {delivery.Delivery}?", Message.MessageType.YesNo) == Message.MessageReturn.Yes)
				{
					this.Cursor = Cursors.Wait;
					var deliveryDelByPickingApi = new DeliveryDelByPickingDeliveryApi();
					var deliveryDelByPickingRQ = new DeliveryDelByPickingDeliveryRQ
					{
						Id_Picking = ((PickingList)LvPickings.SelectedItem).Id,
						Cono = delivery.Company,
						Divi = delivery.Division,
						Cuno = delivery.Cuno,
						Orno = delivery.Orno,
						Dlix = delivery.Dlix
					};
					var deliveryDelByPickingRS = deliveryDelByPickingApi.Post(deliveryDelByPickingRQ);
					if (deliveryDelByPickingRS.Status == "Ok" && deliveryDelByPickingRS.Response.Status == ResponseStatus.Success)
					{
						LvDeliveryRefresh((PickingList)LvPickings.SelectedItem);
					}
					else
					{
						MainOpacity(0.5d);
						Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
						MainOpacity(1d);
					}
					this.Cursor = Cursors.Arrow;
				}
				MainOpacity(1d);
			}
		}
		private void BtDeliveryRefresh_Click(object sender, RoutedEventArgs e)
		{
			LvDeliveryRefresh((PickingList)LvPickings.SelectedItem);
		}

		private void BtBack_Click(object sender, RoutedEventArgs e)
		{
			PickingDisplayPanel(1);
			var picking = (PickingList)LvPickings.SelectedItem;
			LvPickingsRefresh(picking.Id);
		}

		public class DeliveryList
		{
			public int Company { get; set; }
			public string Division { get; set; }
			public string Customer { get; set; }
			public string Delivery { get; set; }
			public string Weight { get; set; }
			public int Cuno { get; set; }
			public string Orno { get; set; }
			public int Dlix { get; set; }
			public List<Delivery> Tag { get; set; }
		}
		public class LineList
		{
			public int Line { get; set; }
			public string Code { get; set; }
			public string Item { get; set; }
			public string Weight { get; set; }
		}
		public class TicketList
		{
			public string Ticket { get; set; }
			public string Reference { get; set; }
			public string Weight { get; set; }
			public string ReportTimestamp { get; set; }
			public string ReportWeight { get; set; }
		}
		#endregion
	}
}
