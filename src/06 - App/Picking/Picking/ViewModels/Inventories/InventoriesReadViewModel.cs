using Peninsular.Api.Client.Api;
using Peninsular.Api.Client.Models;
using Peninsular.Api.Client.Models.Inventories;
using Peninsular.Api.Client.Models.Zebra;
using Picking.Models;
using Picking.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Picking.ViewModels
{
	[QueryProperty(nameof(ItemId), nameof(ItemId))]
	public class InventoriesReadViewModel : BaseViewModel
	{
		private string itemId;
		private string inventario;
		private Models.Inventories.Item _selectedItem;
		private Models.Inventories.Inventory _inventory;
		private List<Models.Inventories.Item> _items;
		private string _showStatus;
		private bool _isLive = false;

		public ObservableCollection<Models.Inventories.Item> Items { get; }
		public Command LoadItemsCommand { get; }
		public Command<Models.Inventories.Item> ItemTapped { get; }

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
		public Models.Inventories.Item SelectedItem
		{
			get => _selectedItem;
			set
			{
				SetProperty(ref _selectedItem, value);
				OnItemSelected(value);
			}
		}

		public InventoriesReadViewModel()
		{
			Title = "Inventario";
			Items = new ObservableCollection<Models.Inventories.Item>();
			LoadItemsCommand = new Command(async () => await ExecuteLoadItemsCommand());

			ItemTapped = new Command<Models.Inventories.Item>(OnItemSelected);

			//_isLive = true;
			//var zebra = Zebra.GetInstance();
			//zebra.Data = string.Empty;

			//Device.StartTimer(new TimeSpan(0, 0, 0, 0, 100), () =>
			//{
			//	Device.BeginInvokeOnMainThread(async () =>
			//	{
			//		zebra = Zebra.GetInstance();
			//		if (zebra.Enabled)
			//		{
			//			if (!string.IsNullOrEmpty(zebra.Data))
			//			{
			//				var result = RetrieveScan(zebra.Data.Split((char)0x1d).ToList());
			//				if (string.IsNullOrEmpty(result.Item1))
			//					result = RetrieveScan(zebra.Data.Split('|').ToList());

			//				if (CheckTicket(result.Item1, result.Item2))
			//					await ExecuteLoadItemsCommand();
			//				else
			//				{
			//					zebra.Enabled = false;
			//					var response = await Shell.Current.DisplayAlert("Aviso", $"El ticket {result.Item1} no pertenece a este inventario. ¿Desea agregarlo?", "Si", "No");
			//					if (response)
			//					{
			//						var inventoryGetTicketApi = new InventoryGetTicketApi();
			//						var inventoryGetTicketRQ = new InventoryGetTicketRQ
			//						{
			//							Warehouse=_inventory.Warehouse,
			//							Ticket = result.Item1
			//						};
			//						var inventoryGetTicketRS = inventoryGetTicketApi.Post(inventoryGetTicketRQ);
			//						if (inventoryGetTicketRS.Status == "Ok" && inventoryGetTicketRS.Response.Status == ResponseStatus.Success)
			//						{
			//							var group = _inventory.Groups.FirstOrDefault(i => i.Medida == inventoryGetTicketRS.Response.Medida.ToString("###,###,##0.00"));
			//							if (group != null)
			//							{ 
			//								group.Articulos.Add(new Models.Inventories.Item
			//								{
			//									Ori = "D",
			//									Ticket = inventoryGetTicketRS.Response.Ticket,
			//									Origin = Models.Inventories.InventoryOrigin.Device,
			//									Articulo = inventoryGetTicketRS.Response.Articulo,
			//									ArticuloDescripcion = inventoryGetTicketRS.Response.ArticuloDescripcion,
			//									Medida = inventoryGetTicketRS.Response.Medida,
			//									AleacionI = inventoryGetTicketRS.Response.AleacionI,
			//									AleacionE = inventoryGetTicketRS.Response.AleacionE,
			//									Kilos = inventoryGetTicketRS.Response.Kilos,
			//									Colada = inventoryGetTicketRS.Response.Colada,
			//									Pedido = inventoryGetTicketRS.Response.Colada,
			//									Linea = inventoryGetTicketRS.Response.Linea,
			//									Fecha = inventoryGetTicketRS.Response.Fecha,
			//									Cliente = inventoryGetTicketRS.Response.Cliente,
			//									ClienteNombre = inventoryGetTicketRS.Response.ClienteNombre,
			//									ClienteFinal = inventoryGetTicketRS.Response.ClienteFinal,
			//									ClienteFinalNombre = inventoryGetTicketRS.Response.ClienteFinalNombre,
			//									Read = DateTime.Now,
			//									Scanned = true
			//								});

			//								await ExecuteLoadItemsCommand();
			//							}
			//							else
			//								await Shell.Current.DisplayAlert("Error", $"El ticket {result.Item1} no tiene la medida {inventoryGetTicketRS.Response.Medida.ToString("###,###,##0.00")}.", "Ok");
			//						}
			//						else
			//						{
			//							await Shell.Current.DisplayAlert("Error", $"El ticket {result.Item1} no existe en este almacén.", "Ok");
			//						}
			//					}
			//					zebra.Enabled = true;
			//				}

			//				zebra.Data = string.Empty;
			//			}
			//		}
			//	});
			//	return _isLive;
			//});
		}

		private Tuple<string, int> RetrieveScan(List<string> scanTexts)
		{
			var ticket = string.Empty;
			var quantity = 0;

			foreach (var scanText in scanTexts)
			{
				if (!string.IsNullOrEmpty(scanText))
				{
					if (scanText.Substring(0, 1) == "S")
						ticket = scanText.Substring(1);
					if (scanText.Substring(0, 1) == "Q")
						Int32.TryParse(scanText.Substring(1), out quantity);

					if (!string.IsNullOrEmpty(ticket) && quantity != 0)
						break;
				}
			}

			//return Tuple.Create("981482", 5000);
			//return Tuple.Create("981659", 5000);
			//return Tuple.Create("984180", 5000);
			////return Tuple.Create("984181", 5000);
			return Tuple.Create(ticket, quantity);
		}
		private bool CheckTicket(string ticket, int weight)
		{
			var ret = false;
			foreach (var item in _items)
			{
				if (item.Ticket.Trim() == ticket.Trim())
				{
					item.Read = DateTime.Now;
					item.Scanned = true;
					ret = true;
					_inventory.Status = Models.Inventories.Status.Changed;
					break;
				}
			}

			var settings = Settings.GetInstance();
			if (settings.Autosave == 0)
				Settings.SaveInstance();

			return ret;
		}

		async Task ExecuteLoadItemsCommand()
		{
			IsBusy = true;

			try
			{
				Items.Clear();

				var readed = 0;
				var total = 0;
				foreach (var item in _items)
				{
					if (item.Read != DateTime.MinValue) readed++;
					total++;

					if (_showStatus != "Pendientes" && item.Read != DateTime.MinValue) continue;

					Items.Add(new Models.Inventories.Item
					{
						Ori = item.Origin == Models.Inventories.InventoryOrigin.Movex ? "M" : "D",
						Ticket = item.Ticket,
						Articulo = item.Articulo,
						ArticuloDescripcion = item.ArticuloDescripcion,
						Scanned = item.Scanned
					});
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

		public async void OnShow(string status)
		{
			_showStatus = status;
			await ExecuteLoadItemsCommand();

			//var zebra = Zebra.GetInstance();
			//zebra.Data = "S981482|Q5000";
		}

		async void OnItemSelected(Models.Inventories.Item item)
		{
			if (item == null)
				return;
		}

		public async void LoadItemId(string itemId)
		{
			try
			{
				var parms = itemId.Split('|');
				_inventory = Inventories.GetInventory(int.Parse(parms[0]));
				_items = _inventory.Groups.First(i => i.Medida == parms[1]).Articulos;
				Inventario = $"Inventario {_inventory.InventoryId} - {_inventory.Warehouse} - {parms[1]}";
			}
			catch (Exception)
			{
				Debug.WriteLine("Failed to Load Item");
			}
		}
	}
}
