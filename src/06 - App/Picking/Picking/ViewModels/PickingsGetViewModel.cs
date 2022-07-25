using Peninsular.Api.Client.Api;
using Peninsular.Api.Client.Models;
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
	public class PickingsGetViewModel : BaseViewModel
	{
		private Models.Picking _selectedItem;

		public ObservableCollection<Models.Picking> Items { get; }
		public Command LoadItemsCommand { get; }
		public Command AddItemCommand { get; }
		public Command<Models.Picking> ItemTapped { get; }

		public PickingsGetViewModel()
		{
			Title = "Seleccionar Picking";
			Items = new ObservableCollection<Models.Picking>();
			LoadItemsCommand = new Command(async () => await ExecuteLoadItemsCommand());

			ItemTapped = new Command<Models.Picking>(OnItemSelected);

			AddItemCommand = new Command(OnAddItem);
		}

		async Task ExecuteLoadItemsCommand()
		{
			IsBusy = true;

			try
			{
				var pickingGetAvailableApi = new PickingGetAvailableApi();
				var pickingGetAvailableRQ = new PickingGetAvailableRQ();
				var pickingGetAvailableRS = pickingGetAvailableApi.Post(pickingGetAvailableRQ);
				if (pickingGetAvailableRS.Status == "Ok" && pickingGetAvailableRS.Response.Status == ResponseStatus.Success)
				{
					Items.Clear();
					foreach (var picking in pickingGetAvailableRS.Response.Pickings)
					{
						var plate = picking.Plate_1;
						if (!string.IsNullOrWhiteSpace(picking.Plate_2))
							plate += $" - {picking.Plate_2}";

						var pk = new Models.Picking
						{
							Id = picking.Id,
							Transporter = $"{picking.Id_Transporter} - {picking.Name_Transporter}",
							Plate = plate,
							Nif = picking.Nif,
							Device = picking.Device,
							Pictures = new List<byte[]>(),
							Logs = new List<PickingLog>()
						};
						pk.Logs.Add(new PickingLog
						{
							Timestamp = DateTime.Now,
							Category = Peninsular.Api.Client.Models.Zebra.MessageCategory.Information,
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

		public Models.Picking SelectedItem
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

		async void OnItemSelected(Models.Picking item)
		{
			if (item == null)
				return;

			var deliveryGetByPickingApi = new DeliveryGetByPickingApi();
			var deliveryGetByPickingRQ = new DeliveryGetByPickingRQ { Id_Picking = item.Id };
			var deliveryGetByPickingRS = deliveryGetByPickingApi.Post(deliveryGetByPickingRQ);
			if (deliveryGetByPickingRS.Status == "Ok" && deliveryGetByPickingRS.Response.Status == ResponseStatus.Success)
			{
				item.Deliveries = new List<Models.Delivery>();

				Models.Delivery delivery = null;
				DeliveryLine deliveryLine = null;
				var keyDelivery = string.Empty;
				var keyDeliveryLine = string.Empty;

				foreach (var dl in deliveryGetByPickingRS.Response.Deliveries)
				{
					if (keyDelivery != $"{dl.Cono}|{dl.Divi}|{dl.Cuno}|{dl.Orno}|{dl.Dlix}")
					{
						delivery = new Models.Delivery
						{
							Cono = dl.Cono,
							Divi = dl.Divi,
							Cuno = dl.Cuno,
							Cunm = dl.Cunm,
							Orno = dl.Orno,
							Dlix = dl.Dlix,
							Lines = new List<DeliveryLine>()
						};
						item.Deliveries.Add(delivery);
						keyDelivery = $"{dl.Cono}|{dl.Divi}|{dl.Cuno}|{dl.Orno}|{dl.Dlix}";
					}

					if (keyDeliveryLine != $"{dl.Cono}|{dl.Divi}|{dl.Cuno}|{dl.Orno}|{dl.Dlix}|{dl.Ponr}|{dl.Itno}")
					{
						deliveryLine = new DeliveryLine
						{
							Ponr = dl.Ponr,
							Itno = dl.Itno,
							Fuds = dl.Fuds,
							Tickets = new List<Ticket>()
						};
						delivery.Lines.Add(deliveryLine);
						keyDeliveryLine = $"{dl.Cono}|{dl.Divi}|{dl.Cuno}|{dl.Orno}|{dl.Dlix}|{dl.Ponr}|{dl.Itno}";
					}

					deliveryLine.Tickets.Add(new Ticket
					{
						Whlo = dl.Whlo,
						Whsl = dl.Whsl,
						Bano = dl.Bano,
						Bref = dl.Bref,
						Trqt = dl.Trqt,
						Cuno = dl.Cuno
					});
				}

				var zebra = Zebra.GetInstance();
				var file = Path.Combine(zebra.ExternalStorageDirectory, $"Picking{item.Id}.bin");

				
				//if (File.Exists(file))
				if (Pickings.ExistPicking(item.Id))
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

		private bool SavePicking(Models.Picking picking, string file)
		{
			Pickings.AddPicking(picking);
			Pickings.SaveInstance();

			var settings = Settings.GetInstance();
			var pickingUpdDeviceApi = new PickingUpdDeviceApi();
			var pickingUpdDeviceRQ = new PickingUpdDeviceRQ { Id_Picking = picking.Id, Device = settings.Device };
			var pickingUpdDeviceRS = pickingUpdDeviceApi.Post(pickingUpdDeviceRQ);
			if (pickingUpdDeviceRS.Status == "Ok" && pickingUpdDeviceRS.Response.Status == ResponseStatus.Success)
				return true;
			else
				return false;
		}
	}
}
