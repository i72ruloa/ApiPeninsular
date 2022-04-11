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
		}
		private void LvPickings_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{

		}


		private void BtPickingsEdit_Click(object sender, RoutedEventArgs e)
		{

		}
		private void BtPickingsDelete_Click(object sender, RoutedEventArgs e)
		{

			if (LvPickings.SelectedItems.Count > 0)
			{
				var picking = (Picking)LvPickings.SelectedItem;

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
		}
		private void BtPickingsRefresh_Click(object sender, RoutedEventArgs e)
		{
			LvPickingsRefersh();
			LvEntriesRefersh();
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

		private void BtEntries_Click(object sender, RoutedEventArgs e)
		{
			var entryGetAllApi = new EntryGetAllApi();
			var entryGetAllRQ = new EntryGetAllRQ();
			var entryGetAllRS = entryGetAllApi.Post(entryGetAllRQ);
			if (entryGetAllRS.Status == "Ok" && entryGetAllRS.Response.Status == Agsw.Peninsular.Models.Enums.ResponseStatus.Success)
			{
			}
			else
			{
			}
		}
		private void BtDeliveries_Click(object sender, RoutedEventArgs e)
		{
			var deliveryGetByConoApi = new DeliveryGetByConoApi();
			var deliveryGetByConoRQ = new DeliveryGetByConoRQ { Cono = 1M };
			var deliveryGetByConoRS = deliveryGetByConoApi.Post(deliveryGetByConoRQ);
			if (deliveryGetByConoRS.Status == "Ok" && deliveryGetByConoRS.Response.Status == Agsw.Peninsular.Models.Enums.ResponseStatus.Success)
			{
			}
			else
			{
			}
		}

	}
}
