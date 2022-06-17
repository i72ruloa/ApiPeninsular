using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Agsw.Peninsular.Models.Enums;
using Agsw.Peninsular.Models.Requirements;
using Peninsular.Api.Client.Api.Requirements;

namespace Peninsular.Windows
{
	/// <summary>
	/// Lógica de interacción para Customers.xaml
	/// </summary>
	public partial class Customers : Window
	{
		private Customer _customer;
		private List<Customer> _customers;

		public Customers(bool allCustomerButton)
		{
			InitializeComponent();
			this.Owner = App.Current.MainWindow;

			if (allCustomerButton)
				BtAll.Visibility = Visibility.Visible;
			else
				BtAll.Visibility = Visibility.Hidden;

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
			List<Customer> customers = null;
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

		private void BtAll_Click(object sender, RoutedEventArgs e)
		{
			_customer = new Customer { MovexId = 0 };
			this.Close();
		}
		private void BtOk_Click(object sender, RoutedEventArgs e)
		{
			if (LvCustomers.SelectedItems.Count > 0)
				_customer = (Customer)LvCustomers.SelectedItem;
			this.Close();
		}
		private void BtCancel_Click(object sender, RoutedEventArgs e)
		{
			_customer = null;
			this.Close();
		}

		public static Customer ShowWindow(bool allCustomerButton)
		{
			var window = new Customers(allCustomerButton);
			window.ShowDialog();
			return window._customer;
		}
	}
}
