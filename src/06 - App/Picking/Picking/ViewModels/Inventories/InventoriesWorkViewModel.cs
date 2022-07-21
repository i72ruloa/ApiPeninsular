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
using System.Collections.Generic;
using System.Threading;

namespace Picking.ViewModels
{
	[QueryProperty(nameof(ItemId), nameof(ItemId))]
	public class InventoriesWorkViewModel : BaseViewModel
	{
		public Command Close { get; }
		public Command Delete { get; }
		private string itemId;
		private string inventario;
		private bool _isLive = false;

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
			//							Warehouse = _inventory.Warehouse,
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

			//								_inventory.Status = Models.Inventories.Status.Changed;
			//								Settings.SaveInstance();

			//								var leidos = int.Parse(!string.IsNullOrWhiteSpace(group.Leidos) ? group.Leidos : "0");
			//								var sinLeer = int.Parse(!string.IsNullOrWhiteSpace(group.SinLeer) ? group.SinLeer : "0");
			//								leidos++;
			//								sinLeer--;
			//								group.Leidos = leidos.ToString("###,###,###");
			//								group.SinLeer = sinLeer.ToString("###,###,###");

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

		private Tuple<string, int, bool> RetrieveScan(List<string> scanTexts)
		{
			var ticket = string.Empty;
			var quantity = 0;
			var reference = string.Empty;	
			var provider = string.Empty;
			var colada	= string.Empty;
			var errorQr = false;


			foreach (var scanText in scanTexts)
			{
				if (!string.IsNullOrEmpty(scanText))
				{
					if (scanText.Substring(0, 1) == "S")
						ticket = scanText.Substring(1);
					if (scanText.Substring(0, 1) == "P")
						reference = scanText.Substring(1);
					if (scanText.Substring(0, 1) == "T")
						colada = scanText.Substring(1);
					if (scanText.Substring(0, 1) == "V")
						provider = scanText.Substring(1);
					if (scanText.Substring(0, 1) == "Q")
						int.TryParse(scanText.Substring(1), out quantity);

					//if (!string.IsNullOrEmpty(ticket) && quantity != 0)
					//	break;
				}
			}
			if (ticket == string.Empty || reference == string.Empty || colada == string.Empty || provider == string.Empty || quantity == 0)
				errorQr = true;
			//return Tuple.Create("981349", 1021);
			return Tuple.Create(ticket, quantity,errorQr);
		}
		private bool CheckTicket(string ticket, int weight)
		{
			var ret = false;

			foreach (var group in _inventory.Groups)
			{
				foreach (var item in group.Articulos)
				{
					if (item.Ticket.Trim() == ticket.Trim())
					{
						if (!item.Scanned)
						{
							var leidos = int.Parse(!string.IsNullOrWhiteSpace(group.Leidos) ? group.Leidos : "0");
							var sinLeer = int.Parse(!string.IsNullOrWhiteSpace(group.SinLeer) ? group.SinLeer : "0");
							leidos++;
							sinLeer--;
							group.Leidos = leidos.ToString("###,###,###");
							group.SinLeer = sinLeer.ToString("###,###,###");

							item.Read = DateTime.Now;
							item.Scanned = true;
							ret = true;
							_inventory.Status = Models.Inventories.Status.Changed;
							break;
						}
						else
						{
							ret = true;
							break;
						}
					}
					if (ret) break;
				}
			}

			var settings = Settings.GetInstance();
			if (settings.Autosave == 0)
				Settings.SaveInstance();

			return ret;
		}

		private async void OnCloseClicked(object obj)
		{
			var response = await Shell.Current.DisplayAlert("Aviso", "¿Desea cerrar el inventario?", "Si", "No");
			if (response)
			{
				_isLive = false;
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

				Thread.Sleep(500);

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
			//var response = await Shell.Current.DisplayAlert("Aviso", "¿Desea eliminar el inventario?", "Si", "No");
			//if (response)
			//{
			//	var inventory = Inventories.GetInventory(int.Parse(itemId));
			//	inventory.Status = Models.Inventories.Status.Delete;
			//	Inventories.SaveInstance();
			//	await Shell.Current.Navigation.PopAsync();
			//}

			var zebra = Zebra.GetInstance();
			zebra.Data = "S981482|Q5000";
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

			var zebra = Zebra.GetInstance();
			zebra.Enabled = true;
			zebra.Data = string.Empty;

			_isLive = true;

			Device.StartTimer(new TimeSpan(0, 0, 0, 0, 100), () =>
			{
				Device.BeginInvokeOnMainThread(async () =>
				{
					zebra = Zebra.GetInstance();
					if (zebra.Enabled)
					{
						if (!string.IsNullOrEmpty(zebra.Data))
						{

							var result = RetrieveScan(zebra.Data.Split((char)0x1d).ToList());
							if (result.Item3 == false)
							{
								if (string.IsNullOrEmpty(result.Item1))
									result = RetrieveScan(zebra.Data.Split('|').ToList());

								if (CheckTicket(result.Item1, result.Item2))
									await ExecuteLoadItemsCommand();
								else
								{
									zebra.Enabled = false;
									var response = await Shell.Current.DisplayAlert("Aviso", $"El ticket {result.Item1} no pertenece a este inventario. ¿Desea agregarlo?", "Si", "No");
									if (response)
									{
										var inventoryGetTicketApi = new InventoryGetTicketApi();
										var inventoryGetTicketRQ = new InventoryGetTicketRQ
										{
											Warehouse = _inventory.Warehouse,
											Ticket = result.Item1
										};
										var inventoryGetTicketRS = inventoryGetTicketApi.Post(inventoryGetTicketRQ);
										if (inventoryGetTicketRS.Status == "Ok" && inventoryGetTicketRS.Response.Status == ResponseStatus.Success)
										{
											var group = _inventory.Groups.FirstOrDefault(i => i.Medida == inventoryGetTicketRS.Response.Medida.ToString("###,###,##0.00"));
											if (group != null)
											{
												group.Articulos.Add(new Models.Inventories.Item
												{
													Ori = "D",
													Ticket = inventoryGetTicketRS.Response.Ticket,
													Origin = Models.Inventories.InventoryOrigin.Device,
													Articulo = inventoryGetTicketRS.Response.Articulo,
													ArticuloDescripcion = inventoryGetTicketRS.Response.ArticuloDescripcion,
													Medida = inventoryGetTicketRS.Response.Medida,
													AleacionI = inventoryGetTicketRS.Response.AleacionI,
													AleacionE = inventoryGetTicketRS.Response.AleacionE,
													Kilos = inventoryGetTicketRS.Response.Kilos,
													Colada = inventoryGetTicketRS.Response.Colada,
													Pedido = inventoryGetTicketRS.Response.Colada,
													Linea = inventoryGetTicketRS.Response.Linea,
													Fecha = inventoryGetTicketRS.Response.Fecha,
													Cliente = inventoryGetTicketRS.Response.Cliente,
													ClienteNombre = inventoryGetTicketRS.Response.ClienteNombre,
													ClienteFinal = inventoryGetTicketRS.Response.ClienteFinal,
													ClienteFinalNombre = inventoryGetTicketRS.Response.ClienteFinalNombre,
													Read = DateTime.Now,
													Scanned = true
												});

												_inventory.Status = Models.Inventories.Status.Changed;
												Settings.SaveInstance();

												var leidos = int.Parse(!string.IsNullOrWhiteSpace(group.Leidos) ? group.Leidos : "0");
												var sinLeer = int.Parse(!string.IsNullOrWhiteSpace(group.SinLeer) ? group.SinLeer : "0");
												leidos++;
												sinLeer--;
												group.Leidos = leidos.ToString("###,###,###");
												group.SinLeer = sinLeer.ToString("###,###,###");

												await ExecuteLoadItemsCommand();
											}
											else
												await Shell.Current.DisplayAlert("Error", $"El ticket {result.Item1} no tiene la medida {inventoryGetTicketRS.Response.Medida.ToString("###,###,##0.00")}.", "Ok");
										}
										else
										{
											await Shell.Current.DisplayAlert("Error", $"El ticket {result.Item1} no existe en este almacén.", "Ok");
										}
									}
									zebra.Enabled = true;
								}

								zebra.Data = string.Empty;
							}
							else
							{
								zebra.Enabled = false;
								var response = await Shell.Current.DisplayAlert("Aviso", $"El ticket {result.Item1} no cumple el formato del QR. ¡CONTACTE CON CALIDAD!", "Entendido", "No entendido");
								zebra.Enabled = true;
							}
							zebra.Data = string.Empty;
						}
					}
				});
				return _isLive;
			});


		}
		public void OnDisappearing()
		{
			var zebra = Zebra.GetInstance();
			zebra.Enabled = false;
			_isLive = false;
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
