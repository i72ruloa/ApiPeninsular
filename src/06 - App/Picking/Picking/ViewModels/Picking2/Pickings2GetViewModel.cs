using Peninsular.Api.Client.Api;
using Peninsular.Api.Client.Models;
using Peninsular.Api.Client.Models.Picking2;
using Picking.Models.Picking2;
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
	public class Pickings2GetViewModel : BaseViewModel
	{
		private Models.Picking2.Picking _selectedItem;

		public ObservableCollection<Models.Picking2.Picking> Items { get; }
		public Command LoadItemsCommand { get; }
		public Command AddItemCommand { get; }
		public Command<Models.Picking2.Picking> ItemTapped { get; }

		public Pickings2GetViewModel()
		{
			Title = "Seleccionar Picking";
			Items = new ObservableCollection<Models.Picking2.Picking>();
			LoadItemsCommand = new Command(async () => await ExecuteLoadItemsCommand());

			ItemTapped = new Command<Models.Picking2.Picking>(OnItemSelected);

			AddItemCommand = new Command(OnAddItem);
		}

		async Task ExecuteLoadItemsCommand()
		{
			IsBusy = true;

			try
			{
				var pickingGetAvailableApi = new Picking2GetAvailableApi();
				var pickingGetAvailableRQ = new PickingGetAvailableRQ();
				var pickingGetAvailableRS = pickingGetAvailableApi.Post(pickingGetAvailableRQ);
				if (pickingGetAvailableRS.Status == "Ok" && pickingGetAvailableRS.Response.Status == ResponseStatus.Success)
				{
					Items.Clear();
					foreach (var picking in pickingGetAvailableRS.Response.Pickings)
					{

						var pk = new Models.Picking2.Picking
						{
							PickingId = picking.PickingId,
							Warehouse = picking.Warehouse,
							Weight = picking.Weight.ToString("###,###,##0"),
							Device = picking.Device,
							Logs = new List<PickingLog>()
						};
						pk.Logs.Add(new PickingLog
						{
							Timestamp = DateTime.Now,
							Category = Peninsular.Api.Client.Models.Picking2.MessageCategory.Information,
							Text = "Picking iniciado."
						});

						Items.Add(pk);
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

		public Models.Picking2.Picking SelectedItem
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

		async void OnItemSelected(Models.Picking2.Picking item)
		{
			if (item == null)
				return;

			var picking2GetByPickingIdApi = new Picking2GetByPickingIdApi();
			var pickingGetByPickingIdRQ = new PickingGetByPickingIdRQ { PickingId = item.PickingId };
			var pickingGetByPickingIdRS = picking2GetByPickingIdApi.Post(pickingGetByPickingIdRQ);
			if (pickingGetByPickingIdRS.Status == "Ok" && pickingGetByPickingIdRS.Response.Status == ResponseStatus.Success)
			{

				item.PickingId = pickingGetByPickingIdRS.Response.Picking.PickingId;
				item.Warehouse = pickingGetByPickingIdRS.Response.Picking.Warehouse;
				item.Weight = pickingGetByPickingIdRS.Response.Picking.Weight.ToString("###,###,##0");
				item.Device = pickingGetByPickingIdRS.Response.Picking.Device;
				item.Customers = new List<Models.Picking2.Customer>();

				foreach (var cliente in pickingGetByPickingIdRS.Response.Picking.Clientes)
				{
					var customer = new Models.Picking2.Customer
					{
						Division = cliente.Division,
						Cliente = cliente.Cliente,
						Nombre = cliente.Nombre,
						Index = cliente.Index,
						Suffix = cliente.Suffix,
						Pedidos = new List<Models.Picking2.Order>()
					};
					item.Customers.Add(customer);

					foreach (var pedido in cliente.Pedidos)
					{
						var order = new Models.Picking2.Order
						{
							Pedido = pedido.Pedido,
							Linea = pedido.Linea,
							Articulo = pedido.Pedido,
							ArticuloDescripcion = pedido.ArticuloDescripcion,
							Medida = pedido.Medida,
							Almacen = pedido.Almacen,
							Ubicacion = pedido.Ubicacion,
							Ticket = pedido.Ticket,
							Colada = pedido.Colada,
							Kilos = pedido.Kilos,
							Requerimientos = new List<Models.Picking2.Requirement>(),
							Scanned = false,
							TicketReported = string.Empty,
							KilosReported = decimal.Zero,
							Timestamp = DateTime.MinValue
						};
						customer.Pedidos.Add(order);

						foreach (var requerimiento in pedido.Requerimientos)
						{
							order.Requerimientos.Add(new Models.Picking2.Requirement
							{
								Name = requerimiento.Name,
								Value = requerimiento.Value
							});
						}
					}
				}
					
				var zebra = Zebra.GetInstance();
				var file = Path.Combine(zebra.ExternalStorageDirectory, $"Pickings{item.PickingId}.bin");


				//if (File.Exists(file))
				Pickings2.GetInstance();
				if (Pickings2.ExistPicking(item.PickingId))
				{
					var response = await Shell.Current.DisplayAlert("Aviso", "El picking ya exite. Se perderán los reportes realizados. ¿Desea sobreescribirlo?", "Si", "No", FlowDirection.LeftToRight);
					if (response)
					{
						File.Delete(file);
						SavePicking(item, file);
					}
				}
				else
					SavePicking(item, file);
			}
			else
			{

			}

			await Shell.Current.Navigation.PopAsync();
		}

		private bool SavePicking(Models.Picking2.Picking picking, string file)
		{
			Pickings2.AddPicking(picking);
			Pickings2.SaveInstance();

			var settings = Settings.GetInstance();
			var picking2UpdDeviceApi = new Picking2UpdDeviceApi();
			var pickingUpdDeviceRQ = new PickingUpdDeviceRQ { PickingId = picking.PickingId, Device = settings.Device };
			var pickingUpdDeviceRS = picking2UpdDeviceApi.Post(pickingUpdDeviceRQ);
			if (pickingUpdDeviceRS.Status == "Ok" && pickingUpdDeviceRS.Response.Status == ResponseStatus.Success)
				return true;
			else
				return false;
		}
	}
}
