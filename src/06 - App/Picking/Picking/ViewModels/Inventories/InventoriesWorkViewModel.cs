using Peninsular.Api.Client.Api;
using Peninsular.Api.Client.Models;
using Peninsular.Api.Client.Models.Zebra;
using Picking.Models;
using Picking.Views;
using Picking.Views.Inventories;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading.Tasks;
using Xamarin.Forms;
using Peninsular.Api.Client.Models.Inventories;

namespace Picking.ViewModels
{
	[QueryProperty(nameof(ItemId), nameof(ItemId))]
	public class InventoriesWorkViewModel : BaseViewModel
	{
		public Command Close { get; }
		public Command Delete { get; }
		private string itemId;
		private string inventario;

		private Models.Inventories.Inventory _inventory;
		private Models.Inventories.Group _selectedItem;

		public ObservableCollection<Models.Inventories.Group> Items { get; }
		public Command LoadItemsCommand { get; }
		public Command AddItemCommand { get; }
		public Command<Models.Inventories.Group> ItemTapped { get; }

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
		public string Inventario
		{
			get => inventario;
			set => SetProperty(ref inventario, value);
		}

		public InventoriesWorkViewModel()
		{

			Title = "Inventario";
			Items = new ObservableCollection<Models.Inventories.Group>();
			LoadItemsCommand = new Command(async () => await ExecuteLoadItemsCommand());

			ItemTapped = new Command<Models.Inventories.Group>(OnItemSelected);

			AddItemCommand = new Command(OnAddItem);

			Close = new Command(OnCloseClicked);
			Delete = new Command(OnDeleteClicked);
		}

		private async void OnCloseClicked(object obj)
		{
			var response = await Shell.Current.DisplayAlert("Aviso", "¿Desea cerrar el inventario?", "Si", "No");
			if (response)
			{
				var inventory = Inventories.GetInventory(int.Parse(itemId));

				var inventoryCloseApi = new InventoryCloseApi();
				var inventoryCloseRQ = new InventoryCloseRQ { InventoryId = inventory.InventoryId, Items = new System.Collections.Generic.List<Peninsular.Api.Client.Models.Inventories.Item>() };

				foreach (var group in inventory.Groups)
				{
					foreach (var item in group.Articulos)
					{
						inventoryCloseRQ.Items.Add(new Peninsular.Api.Client.Models.Inventories.Item
						{
							Ticket = item.Ticket,
							Origin = (InventoryOrigin)item.Origin,
							Articulo = item.Articulo,
							ArticuloDescripcion = item.ArticuloDescripcion,
							Medida = item.Medida,
							AleacionI = item.AleacionI,
							AleacionE = item.AleacionE,
							Kilos = item.Kilos,
							Colada = item.Colada,
							Pedido = item.Pedido,
							Linea = item.Linea,
							Fecha = item.Fecha,
							Cliente = item.Cliente,
							ClienteNombre = item.ClienteNombre,
							ClienteFinal = item.ClienteFinal,
							ClienteFinalNombre = item.ClienteFinalNombre,
							Read = item.Read
						});
					}
				}

				var inventoryCloseRS = inventoryCloseApi.Post(inventoryCloseRQ);
				if (inventoryCloseRS.Status == "Ok" && inventoryCloseRS.Response.Status == ResponseStatus.Success)
				{
					inventory.Status = Models.Inventories.Status.Delete;
					Inventories.SaveInstance();
					await Shell.Current.Navigation.PopAsync();
				}
				else
				{
					await Shell.Current.DisplayAlert("Error", "Error al cerrar el inventario.", "Ok");
				}

				await Shell.Current.Navigation.PopAsync();
			}
		}
		private async void OnDeleteClicked(object obj)
		{
			var response = await Shell.Current.DisplayAlert("Aviso", "¿Desea eliminar el inventario?", "Si", "No");
			if (response)
			{
				var inventory = Inventories.GetInventory(int.Parse(itemId));
				inventory.Status = Models.Inventories.Status.Delete;
				Inventories.SaveInstance();
				await Shell.Current.Navigation.PopAsync();
			}
		}

		async Task ExecuteLoadItemsCommand()
		{
			IsBusy = true;

			try
			{
				Items.Clear();
				foreach (var group in _inventory.Groups)
				{
					var leidos = 0;
					var sinLeer = 0;
					var nuevos = 0;
					foreach (var item in group.Articulos)
					{
						if (item.Origin == Models.Inventories.InventoryOrigin.Movex && item.Read != DateTime.MinValue)
							leidos++;
						if (item.Origin == Models.Inventories.InventoryOrigin.Movex && item.Read == DateTime.MinValue)
							sinLeer++;
						if (item.Origin == Models.Inventories.InventoryOrigin.Device)
							nuevos++;
					}
					group.Leidos = leidos.ToString("###,###,###");
					group.SinLeer = sinLeer.ToString("###,###,###");
					group.Nuevos = nuevos.ToString("###,###,###");

					Items.Add(group);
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

			//var zebra = Zebra.GetInstance();
			//zebra.Enabled = true;
		}
		public void OnDisappearing()
		{
			//var zebra = Zebra.GetInstance();
			//zebra.Enabled = false;
			//_isLive = false;
		}

		public Models.Inventories.Group SelectedItem
		{
			get => _selectedItem;
			set
			{
				SetProperty(ref _selectedItem, value);
				OnItemSelected(value);
			}
		}

		private async void OnAddItem(object obj)
		{
			await Shell.Current.GoToAsync(nameof(InventoriesGetPage));
		}

		async void OnItemSelected(Models.Inventories.Group item)
		{
			if (item == null)
				return;

			// This will push the InventoriesReadPage onto the navigation stack
			await Shell.Current.GoToAsync($"{nameof(InventoriesReadPage)}?{nameof(InventoriesReadViewModel.ItemId)}={_inventory.InventoryId + "|" + item.Medida}");
		}

		public async void LoadItemId(string itemId)
		{
			try
			{
				_inventory = Inventories.GetInventory(int.Parse(itemId));
				if (_inventory != null)
				{
					Inventario = $"Inventario {_inventory.InventoryId} - {_inventory.Warehouse}";
				}
			}
			catch (Exception)
			{
				Debug.WriteLine("Failed to Load Item");
			}
		}

	}
}
