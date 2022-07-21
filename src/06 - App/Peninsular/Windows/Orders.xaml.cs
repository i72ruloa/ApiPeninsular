using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Agsw.Peninsular.Models.Pickings;
using Peninsular.Api.Client.Api.Pickings;

namespace Peninsular.Windows
{
	/// <summary>
	/// Lógica de interacción para Orders.xaml
	/// </summary>
	public partial class Orders : Window
	{
		private int _pickingId;
		private string _warehouse;
		private bool _ret;

		public Orders()
		{
			InitializeComponent();
			this.Owner = App.Current.MainWindow;
		}

		private void Window_Loaded(object sender, RoutedEventArgs e)
		{
			this.Cursor = Cursors.Wait;
			var orderGetByConoWhloApi = new OrderGetByConoWhloApi();
			var orderGetByConoWhloRQ = new OrderGetByConoWhloRQ { PickingId = _pickingId, Whlo = _warehouse };
			var orderGetByConoWhloRS = orderGetByConoWhloApi.Post(orderGetByConoWhloRQ);
			if (orderGetByConoWhloRS.Status == "Ok" && orderGetByConoWhloRS.Response.Status == Agsw.Peninsular.Models.Enums.ResponseStatus.Success)
			{
				var customerList = new List<CustomerList>();
				var customers = orderGetByConoWhloRS.Response.Clientes;
				foreach (var cus in customers)
				{
					var customer = new CustomerList
					{
						Division = cus.Division,
						Customer = $"{cus.Cliente} - {cus.Nombre}",
						Index = cus.Index.ToString("###,###,##0"),
						Weight = cus.Pedidos.Sum(i => i.Kilos).ToString("###,###,##0"),
						Cliente = cus
					};
					customerList.Add(customer);
				}
				LvCustomers.ItemsSource = customerList;
			}
			else
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
			BtSelect.IsEnabled = false;
			this.Cursor = Cursors.Arrow;
		}

		private void LvCustomers_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (LvCustomers.Items.Count > 0)
			{
				BtSelect.IsEnabled = true;

				var customer = (CustomerList)LvCustomers.SelectedItem;
					var orderList = new List<OrderList>();
				foreach (var order in customer.Cliente.Pedidos)
				{
					orderList.Add(new OrderList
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
					});
				}
				LvOrders.ItemsSource = orderList;
			}
			else
				BtSelect.IsEnabled = false;
		}
		private void LvCustomers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			BtSelect_Click(BtSelect, new RoutedEventArgs());
		}

		private void BtSelect_Click(object sender, RoutedEventArgs e)
		{
			if (LvCustomers.Items.Count > 0)
			{
				this.Cursor = Cursors.Wait;
				var orderAddApi = new OrderAddApi();
				var orderAddRQ = new OrderAddRQ {  PickingId = _pickingId, Clientes = new List<Customer>() };

				foreach (CustomerList item in LvCustomers.SelectedItems)
					orderAddRQ.Clientes.Add(item.Cliente);

				var orderAddRS = orderAddApi.Post(orderAddRQ);
				if (orderAddRS.Status == "Ok" && orderAddRS.Response.Status == Agsw.Peninsular.Models.Enums.ResponseStatus.Success)
				{
					_ret = true;
					this.Close();
				}
				else
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				BtSelect.IsEnabled = false;
				this.Cursor = Cursors.Arrow;
			}

		}
		private void BtCancel_Click(object sender, RoutedEventArgs e)
		{
			_ret = false;
			this.Close();
		}

		public static bool ShowWindow(int pickingId, string warehouse)
		{
			var window = new Orders();
			window._pickingId = pickingId;
			window._warehouse = warehouse;
			window.ShowDialog();
			return window._ret;
		}

		public class CustomerList
		{
			public string Division { get; set; }
			public string Customer { get; set; }
			public string Index { get; set; }
			public string Weight { get; set; }
			public Customer Cliente { get; set; }
		}

		public class OrderList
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
		}
	}
}
