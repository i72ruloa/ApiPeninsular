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
			LvEntriesRefersh();
		}

		#region Pickings

		//private void LvPickingsRefersh()
		//{
		//	LvPickingsRefersh(null);
		//}
		//private void LvPickingsRefersh(Connection connection)
		//{
		//	this.Cursor = Cursors.Wait;
		//	var settings = Settings.GetInstance();

		//	var entryGetAllApi = new EntryGetAllApi();
		//	var entryGetAllRQ = new EntryGetAllRQ();
		//	var entryGetAllRS = entryGetAllApi.Post(entryGetAllRQ);
		//	if (entryGetAllRS.Status == "Ok" && entryGetAllRS.Response.Status == Agsw.Peninsular.Models.Enums.ResponseStatus.Success)
		//	{
		//	}
		//	else
		//	{
		//	}


		//	//var connectionGetAllApi = new ConnectionGetAllApi();
		//	//var connectionGetAllRQ = new ConnectionGetAllRQ { UserId = settings.UserId };
		//	//var connectionGetAllRS = connectionGetAllApi.Post(connectionGetAllRQ);
		//	//if (connectionGetAllRS.Status == "Ok" && connectionGetAllRS.Response.Status == ResponseStatus.Success)
		//	//	LvConnections.ItemsSource = connectionGetAllRS.Response.Connections;
		//	//else
		//	//{
		//	//	MainOpacity(0.5d);
		//	//	Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
		//	//	MainOpacity(1d);
		//	//}

		//	//if (connection != null)
		//	//{
		//	//	foreach (var item in LvConnections.Items)
		//	//	{
		//	//		if (((Connection)item).ConnectionId == connection.ConnectionId)
		//	//		{
		//	//			LvConnections.SelectedItem = item;
		//	//			break;
		//	//		}
		//	//	}
		//	//}
		//	//LvConnections_SelectionChanged(LvConnections, null);
		//	//this.Cursor = Cursors.Arrow;
		//}

		private void LvPickings_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
		}
		private void LvPickings_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{

		}

		#endregion

		#region Entries
		private void LvEntriesRefersh()
		{
			LvEntriesRefersh(null);
		}
		private void LvEntriesRefersh(Entry entry)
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

			if (entry != null)
			{
				foreach (var item in LvEntries.Items)
				{
					if (((Entry)item).Id_Entry == entry.Id_Entry)
					{
						LvEntries.SelectedItem = item;
						break;
					}
				}
			}
			LvEntries_SelectionChanged(LvEntries, null);
			this.Cursor = Cursors.Arrow;
		}
		private void LvEntries_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (LvEntries.SelectedItems.Count > 0)
			{
				//BtConnectionEdit.IsEnabled = true;
				//BtConnectionDelete.IsEnabled = true;
			}
			else
			{
				//BtConnectionEdit.IsEnabled = false;
				//BtConnectionDelete.IsEnabled = false;
			}
		}
		private void LvEntries_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			if (LvEntries.SelectedItems.Count > 0)
			{
				var entry = (Entry)LvEntries.SelectedItem;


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

		private void BtRefresh_Click(object sender, RoutedEventArgs e)
		{

		}
	}
}
