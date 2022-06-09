using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Agsw.Peninsular.Models.Enums;
using Agsw.Peninsular.Models.Masters;
using Peninsular.Api.Client.Api.Masters;

namespace Peninsular.Windows
{
    /// <summary>
    /// Lógica de interacción para Warehouses.xaml
    /// </summary>
    public partial class Warehouses : Window
    {
		private Warehouse _warehouse;
		private List<Warehouse> _warehouses;

		public Warehouses()
        {
            InitializeComponent();
			this.Owner = App.Current.MainWindow;

			BtOk.IsEnabled = false;
			var warehouseGetAllApi = new WarehouseGetAllApi();
			var warehouseGetAllRQ = new WarehouseGetAllRQ { };
			var WarehouseGetAllRS = warehouseGetAllApi.Post(warehouseGetAllRQ);
			if (WarehouseGetAllRS.Status == "Ok" && WarehouseGetAllRS.Response.Status == ResponseStatus.Success)
				_warehouses = WarehouseGetAllRS.Response.Warehouses;
			else
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);

			LvWarehouseRefresh();
			TbSearch.Focus();
		}
		private void LvWarehouseRefresh()
		{
			this.Cursor = Cursors.Wait;
			List<Warehouse> warehouses = null;
			if (string.IsNullOrWhiteSpace(TbSearch.Text))
				warehouses = _warehouses;
			else
			{
				warehouses = (from c in _warehouses
							 where c.Reference.ToUpper().Contains(TbSearch.Text.Trim().ToUpper()) ||
								   c.Name.ToUpper().Contains(TbSearch.Text.Trim().ToUpper())
							 select c).ToList();
			}

			LvWarehouses.ItemsSource = warehouses;
			this.Cursor = Cursors.Arrow;
		}

		private void TbSearch_TextChanged(object sender, TextChangedEventArgs e)
		{
			LvWarehouseRefresh();
		}
		private void LvWarehouses_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (LvWarehouses.SelectedItems.Count > 0)
				BtOk.IsEnabled = true;
			else
				BtOk.IsEnabled = false;
		}
		private void LvWarehouses_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			if (LvWarehouses.SelectedItems.Count > 0)
				BtOk_Click(BtOk, new RoutedEventArgs());
		}

		private void BtOk_Click(object sender, RoutedEventArgs e)
		{
			if (LvWarehouses.SelectedItems.Count > 0)
				_warehouse = (Warehouse)LvWarehouses.SelectedItem;
			this.Close();
		}
		private void BtCancel_Click(object sender, RoutedEventArgs e)
		{
			_warehouse = null;
			this.Close();
		}

		public static Warehouse ShowWindow()
		{
			var window = new Warehouses();
			window.ShowDialog();
			return window._warehouse;
		}
	}
}
