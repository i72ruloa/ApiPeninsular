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
using Peninsular.Api.Client.Api;
using Peninsular.Windows;
using Agsw.Peninsular.Models.Zebra;
using Agsw.Peninsular.Models.Zebra.Entries;
using Agsw.Peninsular.Models.Zebra.Deliveries;
using Agsw.Peninsular.Models.Zebra.Pickings;

namespace Peninsular.UserControls
{
	/// <summary>
	/// Lógica de interacción para Pickings.xaml
	/// </summary>
	public partial class Pickings : UserControl
	{
		public delegate void EventHandler(Object sender, object e);
		public event EventHandler EhOpacity;

		public Pickings()
		{
			InitializeComponent();
		}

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
			PickingDisplayPanel(1);
			DpDate.SelectedDate = DateTime.Today;
			LvPickingsRefersh();
			LvEntriesRefersh();
		}

		#region Pickings
		private void LvPickingsRefersh()
		{
			LvPickingsRefersh(Guid.Empty);
		}
		private void LvPickingsRefersh(Guid id_picking)
		{
			this.Cursor = Cursors.Wait;
			var pickingGetByDateApi = new PickingGetByDateApi();
			var pickingGetByDateRQ = new PickingGetByDateRQ { Date = DpDate.SelectedDate.Value };
			var pickingGetByDateRS = pickingGetByDateApi.Post(pickingGetByDateRQ);
			if (pickingGetByDateRS.Status == "Ok" && pickingGetByDateRS.Response.Status == Agsw.Peninsular.Models.Enums.ResponseStatus.Success)
				LvPickings.ItemsSource = pickingGetByDateRS.Response.Pickings;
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
					if (((Picking)item).Id == id_picking)
					{
						LvPickings.SelectedItem = item;
						break;
					}
				}
			}
			LvPickings_SelectionChanged(LvEntries, null);
			this.Cursor = Cursors.Arrow;
		}
		private void LvPickings_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (LvPickings.SelectedItems.Count > 0)
			{
				BtPickingDelivery.IsEnabled = true;
				BtPickingDelete.IsEnabled = true;
			}
			else
			{
				BtPickingDelivery.IsEnabled = false;
				BtPickingDelete.IsEnabled = false;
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
				LvDelyveryRefersh((Picking)LvPickings.SelectedItem);
			}
		}
		private void BtPickingDelete_Click(object sender, RoutedEventArgs e)
		{

			if (LvPickings.SelectedItems.Count > 0)
			{
				MainOpacity(0.5d);
				var picking = (Picking)LvPickings.SelectedItem;
				if (Message.ShowWindow($"¿Desea eliminar el picking {picking.Id_Entry}?", Message.MessageType.YesNo) == Message.MessageReturn.Yes)
				{
					var pickingDelApi = new PickingDelApi();
					var pickingDelRQ = new PickingDelRQ { Id_Picking = picking.Id };
					var pickingDelRS = pickingDelApi.Post(pickingDelRQ);
					if (pickingDelRS.Status == "Ok" && pickingDelRS.Response.Status == Agsw.Peninsular.Models.Enums.ResponseStatus.Success)
					{
						LvPickingsRefersh();
						LvEntriesRefersh();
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
		private void BtPickingRefresh_Click(object sender, RoutedEventArgs e)
		{
			if (LvPickings.SelectedItems.Count > 0)
				LvPickingsRefersh(((Picking)LvPickings.SelectedItem).Id);
			else
				LvPickingsRefersh();

			if (LvEntries.SelectedItems.Count > 0)
				LvEntriesRefersh(((Entry)LvEntries.SelectedItem).Id_Entry);
			else
				LvEntriesRefersh();
		}

		private void PickingDisplayPanel(int panel)
		{
			switch (panel)
			{
				case 1:
					PickingPanel1.Visibility = Visibility.Visible;
					PickingPanel2.Visibility = Visibility.Collapsed;
					break;
				case 2:
					PickingPanel1.Visibility = Visibility.Collapsed;
					PickingPanel2.Visibility = Visibility.Visible;
					break;
			}
		}
		private void DpDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
		{
			LvPickingsRefersh();
		}
		#endregion

		#region Entries
		private void LvEntriesRefersh()
		{
			LvEntriesRefersh(0);
		}
		private void LvEntriesRefersh(int id_entry)
		{
			this.Cursor = Cursors.Wait;
			var entryGetAllApi = new EntryGetAllApi();
			var entryGetAllRQ = new EntryGetAllRQ();
			var entryGetAllRS = entryGetAllApi.Post(entryGetAllRQ);
			if (entryGetAllRS.Status == "Ok" && entryGetAllRS.Response.Status == Agsw.Peninsular.Models.Enums.ResponseStatus.Success)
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
				var pickingAddRQ = new PickingAddRQ { Id_Entry = entry.Id_Entry };
				var pickingAddRS = pickingAddApi.Post(pickingAddRQ);
				if (pickingAddRS.Status == "Ok" && pickingAddRS.Response.Status == Agsw.Peninsular.Models.Enums.ResponseStatus.Success)
				{
					LvPickingsRefersh(pickingAddRS.Response.Id_Picking);
					LvEntriesRefersh();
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
		private void LvDelyveryRefersh(Picking picking)
		{
			LvDelyveryRefersh(picking, string.Empty);
		}
		private void LvDelyveryRefersh(Picking picking, string delivery)
		{
			this.Cursor = Cursors.Wait;
			LbDeliveryIdEntry.Content = picking.Id_Entry.ToString();
			LbDeliveryTransporter.Content = $"{picking.Id_Transporter} - {picking.Name_Transporter}";
			LbDeliveryNif.Content = picking.Nif;
			LbDeliveryPlate.Content = picking.Plate_1;
			if (!string.IsNullOrEmpty(picking.Plate_2))
				LbDeliveryPlate.Content += $" - {picking.Plate_2}";
			LbDeliveryWeight.Content = picking.Weight.ToString("###,###,##0");

			this.Cursor = Cursors.Arrow;
		}

		private void BtDeliveryAdd_Click(object sender, RoutedEventArgs e)
		{
			MainOpacity(0.5d);
			Deliveries.ShowWindow((Picking)LvPickings.SelectedItem);
			MainOpacity(1d);
		}
		private void BtDeliveryDelete_Click(object sender, RoutedEventArgs e)
		{

		}
		private void BtDeliveryDetail_Click(object sender, RoutedEventArgs e)
		{

		}
		private void BtDeliveryRefresh_Click(object sender, RoutedEventArgs e)
		{
			LvDelyveryRefersh((Picking)LvPickings.SelectedItem);
		}

		private void BtBack_Click(object sender, RoutedEventArgs e)
		{
			PickingDisplayPanel(1);
		}

		#endregion
	}
}
