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
	/// Lógica de interacción para Items.xaml
	/// </summary>
	public partial class Items : Window
	{
		private Item _item;
		private List<Item> _items;

		public Items()
		{
			InitializeComponent();
			this.Owner = App.Current.MainWindow;

			BtOk.IsEnabled = false;
			var itemGetAllApi = new ItemGetAllApi();
			var itemGetAllRQ = new ItemGetAllRQ { };
			var itemGetAllRS = itemGetAllApi.Post(itemGetAllRQ);
			if (itemGetAllRS.Status == "Ok" && itemGetAllRS.Response.Status == ResponseStatus.Success)
				_items = itemGetAllRS.Response.Items;
			else
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);

			LvItemRefresh();
			TbSearch.Focus();
		}

		private void LvItemRefresh()
		{
			this.Cursor = Cursors.Wait;
			List<Agsw.Peninsular.Models.Requirements.Item> items = null;
			if (string.IsNullOrWhiteSpace(TbSearch.Text))
				items = _items;
			else
			{
				items = (from c in _items
							 where c.Articulo.ToUpper().Contains(TbSearch.Text.Trim().ToUpper()) ||
								   c.Nombre.ToUpper().Contains(TbSearch.Text.Trim().ToUpper())
							 select c).ToList();
			}

			LvItems.ItemsSource = items;
			this.Cursor = Cursors.Arrow;
		}

		private void TbSearch_TextChanged(object sender, TextChangedEventArgs e)
		{
			LvItemRefresh();
		}
		private void LvItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (LvItems.SelectedItems.Count > 0)
				BtOk.IsEnabled = true;
			else
				BtOk.IsEnabled = false;
		}
		private void LvItems_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			if (LvItems.SelectedItems.Count > 0)
				BtOk_Click(BtOk, new RoutedEventArgs());
		}

		private void BtOk_Click(object sender, RoutedEventArgs e)
		{
			if (LvItems.SelectedItems.Count > 0)
				_item = (Item)LvItems.SelectedItem;
			this.Close();
		}
		private void BtCancel_Click(object sender, RoutedEventArgs e)
		{
			_item = null;
			this.Close();
		}

		public static Item ShowWindow()
		{
			var window = new Items();
			window.ShowDialog();
			return window._item;
		}
	}
}
