using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Agsw.Peninsular.Models.Enums;
using Agsw.Peninsular.Models.Pickings;
using Peninsular.Api.Client.Api.Pickings;
using Peninsular.Windows;

namespace Peninsular.UserControls.Pickings
{
	/// <summary>
	/// Lógica de interacción para PickingPrepare.xaml
	/// </summary>
	public partial class PickingPrepare : UserControl
	{
		public delegate void EventHandler(Object sender, object e);
		public event EventHandler EhOpacity;
		private Picking _picking;
		private bool _pickingLoad = false;

		public PickingPrepare()
		{
			InitializeComponent();
		}

		private void UserControl_Loaded(object sender, RoutedEventArgs e)
		{
			DpPickingDate.SelectedDate = DateTime.Today;
			PickingDisplayPanel(1);
			LvPickingsRefresh();
		}
		protected virtual void MainOpacity(object e)
		{
			if (e != null)
			{
				if (e is double environment)
					EhOpacity(this, e);
			}
		}

		#region Pickings
		private void LvPickingsRefresh()
		{
			LvPickingsRefresh(0);
		}
		private void LvPickingsRefresh(int pickingId)
		{
			this.Cursor = Cursors.Wait;
			var settings = Settings.GetInstance();
			var pickingGetByDateApi = new PickingGetByDateApi();
			var pickingGetByDateRQ = new PickingGetByDateRQ { Date = DpPickingDate.SelectedDate.Value };
			var pickingGetByDateRS = pickingGetByDateApi.Post(pickingGetByDateRQ);
			if (pickingGetByDateRS.Status == "Ok" && pickingGetByDateRS.Response.Status == ResponseStatus.Success)
			{
				var items = new List<PickingItem>();
				foreach (var item in pickingGetByDateRS.Response.Pickings)
				{
					items.Add(new PickingItem
					{
						PickingId = item.PickingId,
						Warehouse = item.Warehouse,
						User = item.User,
						CreatedDate = item.CreatedDate.ToString("dd/MM/yyyy HH:mm"),
						ClosedDate = item.ClosedDate != DateTime.MinValue ? item.ClosedDate.ToString("dd/MM/yyyy HH:mm") : string.Empty,
						Device = item.Device,
						Status = item.Status == PickingStatus.Preparation ? "En preparación" : item.Status == PickingStatus.Ready ? "Listo" : item.Status == PickingStatus.Assigned ? "Asignado a un dispositivo" : "Completado"
					});
				}
				LvPickings.ItemsSource = items;
			}
			else
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}

			if (pickingId != 0)
			{
				foreach (var item in LvPickings.Items)
				{
					if (((PickingItem)item).PickingId == pickingId)
					{
						LvPickings.SelectedItem = item;
						break;
					}
				}
			}
			LvPickings_SelectionChanged(LvPickings, null);
			this.Cursor = Cursors.Arrow;
		}
		private void LvPickings_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (LvPickings.SelectedItems.Count > 0)
			{
				BtPickingView.IsEnabled = true;
				BtPickingDelete.IsEnabled = true;
			}
			else
			{
				BtPickingView.IsEnabled = false;
				BtPickingDelete.IsEnabled = false;
			}

			if (LvPickings.SelectedItems.Count > 0 && ((PickingItem)LvPickings.SelectedItem).Status != "En preparación")
				BtPickingDelete.IsEnabled = false;
		}
		private void LvPickings_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			BtPickingView_Click(BtPickingView, new RoutedEventArgs());
		}

		private void BtPickingAdd_Click(object sender, RoutedEventArgs e)
		{
			var warehouse = Warehouses.ShowWindow();
			if (warehouse != null)
			{
				this.Cursor = Cursors.Wait;
				var settings = Settings.GetInstance();
				var pickingNewApi = new PickingNewApi();
				var pickingNewRQ = new PickingNewRQ { UserId = settings.UserId, Warehouse = warehouse.Reference };
				var pickingNewRS = pickingNewApi.Post(pickingNewRQ);
				if (pickingNewRS.Status == "Ok" && pickingNewRS.Response.Status == ResponseStatus.Success)
				{
					LvPickingsRefresh(pickingNewRS.Response.PickingId);
				}
				else
				{
					MainOpacity(0.5d);
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
					MainOpacity(1d);
				}
				this.Cursor = Cursors.Arrow;
			}
		}
		private void BtPickingView_Click(object sender, RoutedEventArgs e)
		{
			//if (LvPickings.SelectedItems.Count > 0)
			//{
			//	this.Cursor = Cursors.Wait;
			//	_pickingLoad = true;
			//	var pickingGetByPickingIdApi = new PickingGetByPickingIdApi();
			//	var pickingGetByPickingIdRQ = new PickingGetByPickingIdRQ { PickingId = ((PickingItem)LvPickings.SelectedItem).PickingId };
			//	var pickingGetByPickingIdRS = pickingGetByPickingIdApi.Post(pickingGetByPickingIdRQ);
			//	if (pickingGetByPickingIdRS.Status == "Ok" && pickingGetByPickingIdRS.Response.Status == ResponseStatus.Success)
			//	{
			//		_picking = pickingGetByPickingIdRS.Response.Picking;
			//		CbPickingLeidos.IsChecked = true;
			//		CbPickingSinLeer.IsChecked = true;
			//		CbPickingNuevos.IsChecked = true;
			//		PickingDisplayPanel(2);
			//		LvPickingsDetailRefresh();
			//	}
			//	else
			//	{
			//		MainOpacity(0.5d);
			//		Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
			//		MainOpacity(1d);
			//	}
			//	_pickingLoad = false;
			//	this.Cursor = Cursors.Arrow;
			//}
		}
		private void BtPickingDelete_Click(object sender, RoutedEventArgs e)
		{
			MainOpacity(0.5d);
			var picking = (PickingItem)LvPickings.SelectedItem;
			if (Message.ShowWindow($"¿Desea eliminar el picking {picking.PickingId}?", Message.MessageType.YesNo) == Message.MessageReturn.Yes)
			{
				var settings = Settings.GetInstance();
				var pickingDelApi = new PickingDelApi();
				var pickingDelRQ = new PickingDelRQ { PickingId = picking.PickingId };
				var pickingDelRS = pickingDelApi.Post(pickingDelRQ);
				if (pickingDelRS.Status == "Ok" && pickingDelRS.Response.Status == ResponseStatus.Success)
					LvPickingsRefresh();
				else
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
			}
			MainOpacity(1d);
		}
		private void BtPickingRefresh_Click(object sender, RoutedEventArgs e)
		{
			if (LvPickings.SelectedItems.Count > 0)
				LvPickingsRefresh(((PickingItem)LvPickings.SelectedItem).PickingId);
			else
				LvPickingsRefresh();
		}

		private void MnPickingStatusPreparation_Click(object sender, RoutedEventArgs e)
		{
			var pickingId = ((PickingItem)LvPickings.SelectedItem).PickingId;
			UpdateStatus(pickingId, PickingStatus.Preparation);
			LvPickingsRefresh(pickingId);
		}
		private void MnPickingStatusReady_Click(object sender, RoutedEventArgs e)
		{
			var pickingId = ((PickingItem)LvPickings.SelectedItem).PickingId;
			UpdateStatus(pickingId, PickingStatus.Ready);
			LvPickingsRefresh(pickingId);
		}
		private void MnPickingStatusAssigned_Click(object sender, RoutedEventArgs e)
		{
			var pickingId = ((PickingItem)LvPickings.SelectedItem).PickingId;
			UpdateStatus(pickingId, PickingStatus.Assigned);
			LvPickingsRefresh(pickingId);
		}
		private void MnPickingStatusCompleted_Click(object sender, RoutedEventArgs e)
		{
			var pickingId = ((PickingItem)LvPickings.SelectedItem).PickingId;
			UpdateStatus(pickingId, PickingStatus.Completed);
			LvPickingsRefresh(pickingId);
		}
		private void UpdateStatus(int pickingId, PickingStatus status)
		{
			this.Cursor = Cursors.Arrow;
			var pickingUpdStatusApi = new PickingUpdStatusApi();
			var pickingUpdStatusRQ = new PickingUpdStatusRQ { PickingId = pickingId, Status = status };
			var pickingUpdStatusRS = pickingUpdStatusApi.Post(pickingUpdStatusRQ);
			if (pickingUpdStatusRS.Status != "Ok" || pickingUpdStatusRS.Response.Status != ResponseStatus.Success)
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}
			this.Cursor = Cursors.Wait;
		}
		private void DpPickingDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
		{
			LvPickingsRefresh();
		}

		private void PickingDisplayPanel(int panel)
		{
			switch (panel)
			{
				case 1:
					PickingPanel1.Visibility = Visibility.Visible;
					//PickingPanel2.Visibility = Visibility.Collapsed;
					break;
				case 2:
					PickingPanel1.Visibility = Visibility.Collapsed;
					//PickingPanel2.Visibility = Visibility.Visible;
					break;
			}
		}

		protected class PickingItem
		{
			public int PickingId { get; set; }
			public string Warehouse { get; set; }
			public string User { get; set; }
			public string CreatedDate { get; set; }
			public string ClosedDate { get; set; }
			public string Device { get; set; }
			public string Status { get; set; }
		}

		#endregion

	}
}
