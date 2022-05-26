using Agsw.Peninsular.Models.Enums;
using Agsw.Peninsular.Models.Requirements;
using Peninsular.Api.Client.Api.Requirements;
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
using System.Windows.Shapes;

namespace Peninsular.Windows
{
	/// <summary>
	/// Lógica de interacción para Customer.xaml
	/// </summary>
	public partial class Customer : Window
	{
		private Agsw.Peninsular.Models.Requirements.Customer _customer;
		private List<Agsw.Peninsular.Models.Requirements.Customer> _customers;

		public Customer()
		{
			InitializeComponent();
			this.Owner = App.Current.MainWindow;

			BtOk.IsEnabled = false;
			var customerGetAllApi = new CustomerGetAllApi();
			var customerGetAllRQ = new CustomerGetAllRQ { };
			var CustomerGetAllRS = customerGetAllApi.Post(customerGetAllRQ);
			if (CustomerGetAllRS.Status == "Ok" && CustomerGetAllRS.Response.Status == ResponseStatus.Success)
				_customers = CustomerGetAllRS.Response.Customers;
			else
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);

			LvCustomerRefresh();
			TbSearch.Focus();
		}

		private void LvCustomerRefresh()
		{
			this.Cursor = Cursors.Wait;
			List<Agsw.Peninsular.Models.Requirements.Customer> customers = null;
			if (string.IsNullOrWhiteSpace(TbSearch.Text))
				customers = _customers;
			else
			{
				customers = (from c in _customers
							 where c.MovexId.ToString().Contains(TbSearch.Text.Trim()) ||
								   c.Name.ToUpper().Contains(TbSearch.Text.Trim().ToUpper()) ||
								   c.Nif.ToUpper().Contains(TbSearch.Text.Trim().ToUpper())
							 select c).ToList();
			}

			LvCustomers.ItemsSource = customers;
			this.Cursor = Cursors.Arrow;
		}

		private void TbSearch_TextChanged(object sender, TextChangedEventArgs e)
		{
			LvCustomerRefresh();
		}
		private void LvCustomers_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (LvCustomers.SelectedItems.Count > 0)
				BtOk.IsEnabled = true;
			else
				BtOk.IsEnabled = false;
		}
		private void LvCustomers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			if (LvCustomers.SelectedItems.Count > 0)
				BtOk_Click(BtOk, new RoutedEventArgs());
		}

		private void BtOk_Click(object sender, RoutedEventArgs e)
		{
			if (LvCustomers.SelectedItems.Count > 0)
				_customer = (Agsw.Peninsular.Models.Requirements.Customer)LvCustomers.SelectedItem;
			this.Close();
		}
		private void BtCancel_Click(object sender, RoutedEventArgs e)
		{
			_customer = null;
			this.Close();
		}

		public static Agsw.Peninsular.Models.Requirements.Customer ShowWindow()
		{
			var window = new Customer();
			window.ShowDialog();
			return window._customer;
		}
	}
}
