using Peninsular.Api.Client.Api;
using Peninsular.Api.Client.Models;
using Peninsular.Api.Client.Models.Zebra;
using Picking.Models;
using Picking.Views;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Picking.ViewModels
{
	[QueryProperty(nameof(ItemId), nameof(ItemId))]
	public class Pickings2OrdersViewModel : BaseViewModel
	{
		private Models.Picking2.Order _selectedItem;
		private Models.Picking2.Picking _picking;
		private Models.Picking2.Customer _customer;
		private string _showStatus;
		private bool _isLive = false;

		public ObservableCollection<Models.Picking2.Order> Items { get; }
		public Command LoadItemsCommand { get; }
		public Command<Models.Picking2.Order> ItemTapped { get; }

		private string itemId;
		private string customer;
		private string packages;

		public string ItemId
		{
			get
			{
				return itemId;
			}
			set
			{
				itemId = value;
				LoadItemId(value);
			}
		}
		public string Customer
		{
			get => customer;
			set => SetProperty(ref customer, value);
		}
		public string Packages
		{
			get => packages;
			set => SetProperty(ref packages, value);
		}

		public Pickings2OrdersViewModel()
		{
			Title = "Seleccionar ticket";
			Items = new ObservableCollection<Models.Picking2.Order>();
			LoadItemsCommand = new Command(async () => await ExecuteLoadItemsCommand());

			ItemTapped = new Command<Models.Picking2.Order>(OnItemSelected);
		}

		async Task ExecuteLoadItemsCommand()
		{
			IsBusy = true;

			try
			{
				Items.Clear();

				var readed = 0;
				var total = 0;
				foreach (var pedido in _customer.Pedidos)
				{
					if (pedido.Scanned) readed++;
					total++;

					if (_showStatus != "Pendientes" && pedido.Scanned) continue;

					pedido.Peso = pedido.Kilos.ToString("###,###,##0");
					if (pedido.Requerimientos != null && pedido.Requerimientos.Count > 0)
						pedido.Requerimiento = "Si";
					Items.Add(pedido);
				}
				Packages = $"Bultos leidos {readed} de {total}";
			}
			catch (Exception ex)
			{
				Debug.WriteLine(ex);
			}
			finally
			{
				IsBusy = false;
			}
		}

		public void OnAppearing()
		{
			IsBusy = true;
			SelectedItem = null;
		}
		public void OnDisappearing()
		{
			//var zebra = Zebra.GetInstance();
			//zebra.Enabled = false;
			//_isLive = false;
		}

		public async void OnShow(string status)
		{
			_showStatus = status;
			await ExecuteLoadItemsCommand();
		}

		public Models.Picking2.Order SelectedItem
		{
			get => _selectedItem;
			set
			{
				SetProperty(ref _selectedItem, value);
				OnItemSelected(value);
			}
		}

		async void OnItemSelected(Models.Picking2.Order item)
		{
			if (item == null)
				return;

			var itemId = $"{_picking.PickingId}|{_customer.Division}|{_customer.Cliente}|{_customer.Index}|{_customer.Suffix}|{item.Ticket}";
			await Shell.Current.GoToAsync($"{nameof(Pickings2RequirementsPage)}?{nameof(Pickings2RequirementsViewModel.ItemId)}={itemId}");
		}

		public async void LoadItemId(string itemId)
		{
			try
			{
				var keys = itemId.Split('|');
				_picking = Pickings2.GetPicking(int.Parse(keys[0]));
				_customer = _picking.Customers.FirstOrDefault(i => i.Division == keys[1] &&
																   i.Cliente == keys[2] &&
																   i.Index == Convert.ToDecimal(keys[3]) &&
																   i.Suffix == Convert.ToDecimal(keys[4]));

				if (_customer != null)
					Customer = $"{_customer.Cliente} - {_customer.Nombre}";

			}
			catch (Exception)
			{
				Debug.WriteLine("Failed to Load Item");
			}
		}
	}
}
