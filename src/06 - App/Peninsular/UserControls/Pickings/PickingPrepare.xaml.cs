using System;
using System.Collections.Generic;
using System.Linq;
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
		private bool _loading = false;

		public PickingPrepare()
		{
			InitializeComponent();
		}

		private void UserControl_Loaded(object sender, RoutedEventArgs e)
		{
			_loading = true;
			DpPickingDateFrom.SelectedDate = DateTime.Today;
			DpPickingDateTo.SelectedDate = DateTime.Today;
			_loading = false;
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
			if (_loading) return;
			this.Cursor = Cursors.Wait;
			var settings = Settings.GetInstance();

			var dateFrom = new DateTime(DpPickingDateFrom.SelectedDate.Value.Year, DpPickingDateFrom.SelectedDate.Value.Month, DpPickingDateFrom.SelectedDate.Value.Day);
			var dateTo = new DateTime(DpPickingDateTo.SelectedDate.Value.Year, DpPickingDateTo.SelectedDate.Value.Month, DpPickingDateTo.SelectedDate.Value.Day, 23, 59, 59);

			var pickingGetByDateRangeApi = new PickingGetByDateRangeApi();
			var pickingGetByDateRangeRQ = new PickingGetByDateRangeRQ { DateFrom = dateFrom, DateTo = dateTo };
			var pickingGetByDateRangeRS = pickingGetByDateRangeApi.Post(pickingGetByDateRangeRQ);
			if (pickingGetByDateRangeRS.Status == "Ok" && pickingGetByDateRangeRS.Response.Status == ResponseStatus.Success)
			{
				var items = new List<PickingItem>();
				foreach (var item in pickingGetByDateRangeRS.Response.Pickings)
				{
					items.Add(new PickingItem
					{
						PickingId = item.PickingId,
						Warehouse = item.Warehouse,
						User = item.User,
						CreatedDate = item.CreatedDate.ToString("dd/MM/yyyy HH:mm"),
						ClosedDate = item.ClosedDate != DateTime.MinValue ? item.ClosedDate.ToString("dd/MM/yyyy HH:mm") : string.Empty,
						Weight = item.Weight.ToString("###,###,##0"),
						Device = item.Device,
						Status = item.Status == PickingStatus.Preparation ? "En preparación" : item.Status == PickingStatus.Ready ? "Listo" : item.Status == PickingStatus.Assigned ? "Asignado a un dispositivo" : "Completado",
						Picking = item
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
			LvPickings.Focus();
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
			if (LvPickings.SelectedItems.Count > 0)
			{
				PickingDisplayPanel(2);
				LvCustomersRefresh();
			}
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
		private void DpPickingDateFrom_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
		{
			if (DpPickingDateTo.SelectedDate != null && DpPickingDateFrom.SelectedDate.Value > DpPickingDateTo.SelectedDate.Value)
				DpPickingDateTo.SelectedDate = DpPickingDateFrom.SelectedDate.Value;
			LvPickingsRefresh();
		}
		private void DpPickingDateTo_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
		{
			if (DpPickingDateTo.SelectedDate.Value < DpPickingDateFrom.SelectedDate.Value)
				DpPickingDateFrom.SelectedDate = DpPickingDateTo.SelectedDate.Value;
			LvPickingsRefresh();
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

		protected class PickingItem
		{
			public int PickingId { get; set; }
			public string Warehouse { get; set; }
			public string User { get; set; }
			public string CreatedDate { get; set; }
			public string ClosedDate { get; set; }
			public string Weight { get; set; }
			public string Device { get; set; }
			public string Status { get; set; }
			public Picking Picking { get; set; }
		}
		#endregion

		#region Customers
		private void LvCustomersRefresh()
		{
			LvCustomersRefresh(string.Empty, decimal.Zero);
		}
		private void LvCustomersRefresh(string customer, decimal index)
		{
			this.Cursor = Cursors.Wait;
			var settings = Settings.GetInstance();
			var picking = (PickingItem)LvPickings.SelectedItem;
			LbPickingId.Content = picking.PickingId.ToString();
			LbPickingWeight.Content = "0";

			var pickingGetByPickingIdApi = new PickingGetByPickingIdApi();
			var pickingGetByPickingIdRQ = new PickingGetByPickingIdRQ { PickingId = ((PickingItem)LvPickings.SelectedItem).PickingId };
			var pickingGetByPickingIdRS = pickingGetByPickingIdApi.Post(pickingGetByPickingIdRQ);
			if (pickingGetByPickingIdRS.Status == "Ok" && pickingGetByPickingIdRS.Response.Status == ResponseStatus.Success)
			{
				LbPickingWeight.Content = (from c in pickingGetByPickingIdRS.Response.Picking.Clientes
										   from p in c.Pedidos
										   select p.Kilos).Sum().ToString("###,###,##0");

				var items = new List<CustomerItem>();
				foreach (var item in pickingGetByPickingIdRS.Response.Picking.Clientes)
				{
					items.Add(new CustomerItem
					{
						Division = item.Division,
						Customer = $"{item.Cliente} - {item.Nombre}",
						Index = item.Index.ToString("###,###,##0"),
						Weight = item.Pedidos.Sum(i => i.Kilos).ToString("###,###,##0"),
						Cliente = item
					});
				}
				LvCustomers.ItemsSource = items;
			}
			else
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}

			if (index != 0)
			{
				foreach (var item in LvCustomers.Items)
				{
					if (((CustomerItem)item).Cliente.Cliente == customer && ((CustomerItem)item).Cliente.Index == index)
					{
						LvCustomers.SelectedItem = item;
						break;
					}
				}
			}
			LvCustomers_SelectionChanged(LvCustomers, null);
			this.Cursor = Cursors.Arrow;
		}

		private void BtCustomerAdd_Click(object sender, RoutedEventArgs e)
		{
			MainOpacity(0.5d);
			var picking = (PickingItem)LvPickings.SelectedItem;
			if (Orders.ShowWindow(picking.PickingId, picking.Warehouse))
				BtCustomerRefresh_Click(BtCustomerRefresh, new RoutedEventArgs());
			MainOpacity(1d);

		}
		private void BtCustomerDelete_Click(object sender, RoutedEventArgs e)
		{
			MainOpacity(0.5d);
			var picking = (PickingItem)LvPickings.SelectedItem;
			var customer = (CustomerItem)LvCustomers.SelectedItem;
			if (Message.ShowWindow($"¿Desea eliminar el picking {customer.Index}?", Message.MessageType.YesNo) == Message.MessageReturn.Yes)
			{
				var settings = Settings.GetInstance();
				var pickingCustomerDelApi = new PickingCustomerDelApi();
				var pickingCustomerDelRQ = new PickingCustomerDelRQ
				{
					PickingId = picking.PickingId,
					Division = customer.Cliente.Division,
					Cliente = customer.Cliente.Cliente,
					Index = customer.Cliente.Index,
					Suffix = customer.Cliente.Suffix,
				};
				var pickingCustomerDelRS = pickingCustomerDelApi.Post(pickingCustomerDelRQ);
				if (pickingCustomerDelRS.Status == "Ok" && pickingCustomerDelRS.Response.Status == ResponseStatus.Success)
					LvCustomersRefresh();
				else
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
			}
			MainOpacity(1d);
		}
		private void BtCustomerRefresh_Click(object sender, RoutedEventArgs e)
		{
			if (LvCustomers.SelectedItems.Count > 0)
			{
				var customer = (CustomerItem)LvCustomers.SelectedItem;
				LvCustomersRefresh(customer.Cliente.Cliente, customer.Cliente.Index);
			}
			else
				LvCustomersRefresh();
		}

		private void LvCustomers_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (LvCustomers.SelectedItems.Count > 0)
			{
				var customer = (CustomerItem)LvCustomers.SelectedItem;
				var orderList = new List<OrderItem>();
				foreach (var order in customer.Cliente.Pedidos)
				{
					orderList.Add(new OrderItem
					{
						Pedido = order.Pedido,
						Linea = order.Linea.ToString(),
						Articulo = order.Articulo,
						ArticuloDescripcion = order.ArticuloDescripcion,
						Medida = order.Medida.ToString("###,###,##0.00"),
						Almacen = order.Almacen,
						Ubicacion = order.Ubicacion,
						Ticket = order.Ticket,
						Colada = order.Colada,
						Kilos = order.Kilos.ToString("###,###,##0"),
						Requerimientos = order.Requerimientos.Count == 0 ? "No" : "Si",
						Order = order
					});
				}
				LvOrders.ItemsSource = orderList;
				BtCustomerDelete.IsEnabled = true;
			}
			else
			{
				LvOrders.ItemsSource = null;
				BtCustomerDelete.IsEnabled = false;
			}

			var picking = (PickingItem)LvPickings.SelectedItem;
			if (picking.Picking.Status == PickingStatus.Preparation)
				BtCustomerAdd.IsEnabled = true;
			else
			{
				BtCustomerAdd.IsEnabled = false;
				BtCustomerDelete.IsEnabled = false;
			}
		}



		private void LvOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			if (LvOrders.SelectedItems.Count > 0)
			{
				var order = (OrderItem)LvOrders.SelectedItem;
				MainOpacity(0.5d);
				Windows.Requirements.ShowWindow(order.Order.Requerimientos);
				MainOpacity(1d);
			}
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			PickingDisplayPanel(1);
			var picking = (PickingItem)LvPickings.SelectedItem;
			LvPickingsRefresh(picking.PickingId);
		}

		public class CustomerItem
		{
			public string Division { get; set; }
			public string Customer { get; set; }
			public string Index { get; set; }
			public string Weight { get; set; }
			public Customer Cliente { get; set; }
		}

		public class OrderItem
		{
			public string Pedido { get; set; }
			public string Linea { get; set; }
			public string Articulo { get; set; }
			public string ArticuloDescripcion { get; set; }
			public string Medida { get; set; }
			public string Almacen { get; set; }
			public string Ubicacion { get; set; }
			public string Ticket { get; set; }
			public string Colada { get; set; }
			public string Kilos { get; set; }
			public string Requerimientos { get; set; }
			public Order Order { get; set; }
		}
		#endregion
	}
}
