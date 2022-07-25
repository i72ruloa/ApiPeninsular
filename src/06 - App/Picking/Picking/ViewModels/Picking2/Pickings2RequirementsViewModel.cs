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
	public class Pickings2RequirementsViewModel : BaseViewModel
	{
		private Models.Picking2.Requirement _selectedItem;
		private Models.Picking2.Picking _picking;
		private Models.Picking2.Customer _customer;
		private Models.Picking2.Order _order;

		public ObservableCollection<Models.Picking2.Requirement> Items { get; }
		public Command LoadItemsCommand { get; }
		public Command<Models.Picking2.Requirement> ItemTapped { get; }

		private string itemId;
		private string customer;
		private string item;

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
		public string Item
		{
			get => item;
			set => SetProperty(ref item, value);
		}

		public Pickings2RequirementsViewModel()
		{
			Title = "Requerimientos";
			Items = new ObservableCollection<Models.Picking2.Requirement>();
			LoadItemsCommand = new Command(async () => await ExecuteLoadItemsCommand());

			ItemTapped = new Command<Models.Picking2.Requirement>(OnItemSelected);
		}

		async Task ExecuteLoadItemsCommand()
		{
			IsBusy = true;

			try
			{
				Items.Clear();

				foreach (var requerimiento in _order.Requerimientos)
				{
					Items.Add(requerimiento);
				}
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

		public Models.Picking2.Requirement SelectedItem
		{
			get => _selectedItem;
			set
			{
				SetProperty(ref _selectedItem, value);
				OnItemSelected(value);
			}
		}

		async void OnItemSelected(Models.Picking2.Requirement item)
		{
			if (item == null)
				return;

			//var itemId = $"{_picking.Id}|{_delivery.Cono}|{_delivery.Divi}|{_delivery.Cuno}|{_delivery.Orno}|{_delivery.Dlix}|{item.Ponr}|{item.Itno}";
			//await Shell.Current.GoToAsync($"{nameof(PickingsTicketsPage)}?{nameof(PickingsTicketsViewModel.ItemId)}={itemId}");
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
				{ 
					Customer = $"{_customer.Cliente} - {_customer.Nombre}";

					_order = _customer.Pedidos.FirstOrDefault(i => i.Ticket == keys[5]);
					if (_order != null)
						Item = $"{_order.Articulo} - {_order.ArticuloDescripcion}";
				}
			}
			catch (Exception)
			{
				Debug.WriteLine("Failed to Load Item");
			}
		}
	}
}
