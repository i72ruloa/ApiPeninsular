using Peninsular.Api.Client.Api;
using Peninsular.Api.Client.Models;
using Peninsular.Api.Client.Models.Inventories;
using Peninsular.Api.Client.Models.Masters;
using Peninsular.Api.Client.Models.Zebra;
using Picking.Models;
using Picking.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Picking.ViewModels
{
	public class InventoriesWarehouseViewModel : BaseViewModel
	{
		private Models.Masters.Warehouse _selectedItem;

		public ObservableCollection<Models.Masters.Warehouse> Items { get; }
		public Command LoadItemsCommand { get; }
		public Command AddItemCommand { get; }
		public Command<Models.Masters.Warehouse> ItemTapped { get; }

		public InventoriesWarehouseViewModel()
		{
			Title = "Seleccionar almacén";
			Items = new ObservableCollection<Models.Masters.Warehouse>();
			LoadItemsCommand = new Command(async () => await ExecuteLoadItemsCommand());

			ItemTapped = new Command<Models.Masters.Warehouse>(OnItemSelected);

			AddItemCommand = new Command(OnAddItem);
		}

		async Task ExecuteLoadItemsCommand()
		{
			IsBusy = true;

			try
			{
				var warehouseGetAllApi = new WarehouseGetAllApi();
				var warehouseGetAllRQ = new WarehouseGetAllRQ();
				var warehouseGetAllRS = warehouseGetAllApi.Post(warehouseGetAllRQ);
				if (warehouseGetAllRS.Status == "Ok" && warehouseGetAllRS.Response.Status == ResponseStatus.Success)
				{
					Items.Clear();
					foreach (var warehouse in warehouseGetAllRS.Response.Warehouses)
					{
						Items.Add(new Models.Masters.Warehouse
						{
							Reference = warehouse.Reference,
							Name = warehouse.Name
						});
					}
				}
				else
				{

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

		public Models.Masters.Warehouse SelectedItem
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
			await Shell.Current.GoToAsync(nameof(NewItemPage));
		}

		async void OnItemSelected(Models.Masters.Warehouse item)
		{
			if (item == null)
				return;

            var inventoryNewApi = new InventoryNewApi();
            var inventoryNewRQ = new InventoryNewRQ { UserId = new Guid("11111111-1111-1111-1111-111111111111"),  Warehouse  = item.Reference };
            var inventoryNewRS = inventoryNewApi.Post(inventoryNewRQ);
			if (inventoryNewRS.Status == "Ok" && inventoryNewRS.Response.Status == ResponseStatus.Success)
			{

				var inventory = new Models.Inventories.Inventory { InventoryId = inventoryNewRS.Response.InventoryId };

                var inventoryGetByInventoryIdApi = new InventoryGetByInventoryIdApi();
                var inventoryGetByInventoryIdRQ = new InventoryGetByInventoryIdRQ { InventoryId = inventory.InventoryId };
                var inventoryGetByInventoryIdRS = inventoryGetByInventoryIdApi.Post(inventoryGetByInventoryIdRQ);
                if (inventoryGetByInventoryIdRS.Status == "Ok" && inventoryGetByInventoryIdRS.Response.Status == ResponseStatus.Success)
                {
					inventory.Date = inventoryGetByInventoryIdRS.Response.Inventory.CreatedDate.ToString("dd/MM/yyyy HH:mm");
					inventory.Warehouse = inventoryGetByInventoryIdRS.Response.Inventory.Warehouse;
                    inventory.Groups = new List<Models.Inventories.Group>();

                    Models.Inventories.Group group = null;
                    var medida = decimal.Zero;
                    var cantidad = 0;
                    var kilos = decimal.Zero;

                    foreach (var articulo in inventoryGetByInventoryIdRS.Response.Inventory.Items)
                    {
                        if (medida != articulo.Medida)
                        {
                            medida = articulo.Medida;
                            if (group != null)
                            {
                                group.Cantida = cantidad.ToString("###,###,##0");
                                group.Kilos = kilos.ToString("###,###,##0");
								inventory.Groups.Add(group);
                                cantidad = 0;
                                kilos = decimal.Zero;
                            }
                            group = new Models.Inventories.Group { Medida = articulo.Medida.ToString("###,###,##0.00"), Articulos = new List<Models.Inventories.Item>() };
                        }

                        group.Articulos.Add(new Models.Inventories.Item
                        {
                            Ticket = articulo.Ticket,
                            Origin = (Models.Inventories.InventoryOrigin)articulo.Origin,
                            Articulo = articulo.Articulo,
                            ArticuloDescripcion = articulo.ArticuloDescripcion,
                            Medida = articulo.Medida,
                            AleacionI = articulo.AleacionI,
                            AleacionE = articulo.AleacionE,
                            Kilos = articulo.Kilos,
                            Colada = articulo.Colada,
                            Pedido = articulo.Colada,
                            Linea = articulo.Linea,
                            Fecha = articulo.Fecha,
                            Cliente = articulo.Cliente,
                            ClienteNombre = articulo.ClienteNombre,
                            ClienteFinal = articulo.ClienteFinal,
                            ClienteFinalNombre = articulo.ClienteFinalNombre,
                            Read = DateTime.MinValue,
                            Scanned = false
                        });
                        cantidad++;
                        kilos += articulo.Kilos;
                    }

                    if (group != null)
                    {
                        group.Cantida = cantidad.ToString("###,###,##0");
                        group.Kilos = kilos.ToString("###,###,##0");
						inventory.Groups.Add(group);
                    }

                    var zebra = Zebra.GetInstance();
                    var file = Path.Combine(zebra.ExternalStorageDirectory, $"Inventory{inventory.InventoryId}.bin");

                    //if (File.Exists(file))
                    if (Inventories.ExistInventory(inventory.InventoryId))
                    {
                        var response = await Shell.Current.DisplayAlert("Aviso", "El inventario ya exite. Se perderán los reportes realizados. ¿Desea sobreescribirlo?", "Si", "No", FlowDirection.LeftToRight);
                        if (response)
                        {
                            File.Delete(file);
                            SavePicking(inventory, file);
                        }
                    }
                    else
                        SavePicking(inventory, file);
                }
                else
                {

                }
            }
			else
            {
				await Shell.Current.DisplayAlert("Error", "Error al crear el inventario", "Aceptar");
			}

            await Shell.Current.Navigation.PopToRootAsync();
		}

		private bool SavePicking(Models.Inventories.Inventory inventory, string file)
		{
			Inventories.AddInventory(inventory);
			Inventories.SaveInstance();

			var settings = Settings.GetInstance();
			var inventoryUpdDeviceApi = new InventoryUpdDeviceApi();
			var inventoryUpdDeviceRQ = new InventoryUpdDeviceRQ { InventoryId = inventory.InventoryId, Device = settings.Device };
			var inventoryUpdDeviceRS = inventoryUpdDeviceApi.Post(inventoryUpdDeviceRQ);
			if (inventoryUpdDeviceRS.Status == "Ok" && inventoryUpdDeviceRS.Response.Status == ResponseStatus.Success)
				return true;
			else
				return false;
		}
	}
}
