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
	public class Pickings2CustomersViewModel : BaseViewModel
	{
		private Models.Picking2.Customer _selectedItem;
		private Models.Picking2.Picking _picking;

		public ObservableCollection<Models.Picking2.Customer> Items { get; }
		public Command LoadItemsCommand { get; }
		public Command<Models.Picking2.Customer> ItemTapped { get; }
		public Command Close { get; }
		public Command Delete { get; }

		private string itemId;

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

		public Pickings2CustomersViewModel()
		{
			Title = "Seleccionar cliente";
			Items = new ObservableCollection<Models.Picking2.Customer>();
			LoadItemsCommand = new Command(async () => await ExecuteLoadItemsCommand());

			ItemTapped = new Command<Models.Picking2.Customer>(OnItemSelected);
			Close = new Command(OnCloseClicked);
			Delete = new Command(OnDeleteClicked);
		}
		private async void OnCloseClicked(object obj)
		{
			//var checkReported = true;
			//var checkWeight = true;
			//var picking = Pickings.GetPicking(Guid.Parse(itemId));
			//var tickets = (from d in picking.Deliveries
			//			   from l in d.Lines
			//			   from t in l.Tickets
			//			   select t).ToList();
			//foreach (var ticket in tickets)
			//{
			//	if (!ticket.Scanned)
			//	{
			//		checkReported = false;
			//		break;
			//	}
			//	if (ticket.Trqt != ticket.Reported)
			//	{
			//		checkWeight = false;
			//		break;
			//	}
			//}
			//if (!checkReported)
			//{
			//	await Shell.Current.DisplayAlert("Aviso", "El picking no puede cerrarse. No están reportados todos los tickets.", "Aceptar");
			//	return;
			//}
			//if (!checkWeight)
			//{
			//	await Shell.Current.DisplayAlert("Aviso", "El picking no puede cerrarse. Los pesos reportados no coinciden con los de los tickets.", "Aceptar");
			//	return;
			//}

			//var response = await Shell.Current.DisplayAlert("Aviso", "¿Desea cerrar el picking?", "Si", "No");
			//if (response)
			//{
			//	_picking.Logs.Add(new PickingLog
			//	{
			//		Timestamp = DateTime.Now,
			//		Category = Peninsular.Api.Client.Models.Zebra.MessageCategory.Information,
			//		Text = "Picking cerrado."
			//	});

			//	var pickingCloseApi = new PickingCloseApi();
			//	var pickingCloseRQ = new PickingCloseRQ
			//	{
			//		Id_Picking = picking.Id,
			//		Reports = new System.Collections.Generic.List<Report>(),
			//		Pictures = new System.Collections.Generic.List<byte[]>(),
			//		Logs = new System.Collections.Generic.List<PickingLog>()
			//	};

			//	foreach (var ticket in tickets)
			//	{
			//		pickingCloseRQ.Reports.Add(new Report
			//		{
			//			Ticket = ticket.Bano,
			//			ReportTimestamp = ticket.Timestamp,
			//			ReportWeight = ticket.Reported
			//		});
			//	}

			//	//if (_picking.Pictures != null)
			//	//{ 
			//	//	foreach (var picture in _picking.Pictures)
			//	//		pickingCloseRQ.Pictures.Add(picture);
			//	//}

			//	if (_picking.Logs != null)
			//	{
			//		foreach (var log in _picking.Logs)
			//			pickingCloseRQ.Logs.Add(log);
			//	}

			//	var pickingCloseRs = pickingCloseApi.Post(pickingCloseRQ);
			//	if (pickingCloseRs.Status == "Ok" && pickingCloseRs.Response.Status == ResponseStatus.Success)
			//	{

			//		if (_picking.Pictures != null)
			//		{
			//			foreach (var picture in _picking.Pictures)
			//			{
			//				var pickingSetPictureApi = new PickingSetPictureApi();
			//				var pickingSetPictureRQ = new PickingSetPictureRQ { Id_Picking = picking.Id, Picture = picture };
			//				var pickingSetPictureRs = pickingSetPictureApi.Post(pickingSetPictureRQ);
			//				if (pickingSetPictureRs.Status != "Ok" || pickingSetPictureRs.Response.Status != ResponseStatus.Success)
			//				{
			//					await Shell.Current.DisplayAlert("Error", "Error en la transacción al subir la foto.", "Aceptar");
			//				}
			//			}
			//		}

			//		picking.Status = Status.Delete;
			//		Pickings.SaveInstance();
			//		await Shell.Current.Navigation.PopAsync();
			//	}
			//	else
			//	{
			//		await Shell.Current.DisplayAlert("Error", "Error en la transacción al cerrar el picking.", "Aceptar");
			//	}
			//}
		}
		private async void OnDeleteClicked(object obj)
		{
			var response = await Shell.Current.DisplayAlert("Aviso", "¿Desea eliminar el picking?", "Si", "No");
			if (response)
			{
				var picking = Pickings2.GetPicking(int.Parse(itemId));
				picking.Status = Models.Picking2.Status.Delete;
				Pickings2.SaveInstance();
				await Shell.Current.Navigation.PopAsync();
			}
		}

		async Task ExecuteLoadItemsCommand()
		{
			IsBusy = true;

			try
			{
				Items.Clear();

				foreach (var customer in _picking.Customers)
				{
					customer.Picking = customer.Index.ToString("###,###,##0");
					customer.Kilos = customer.Pedidos.Sum(i => i.Kilos).ToString("###,###,##0");
					customer.KilosReported = customer.Pedidos.Sum(i => i.KilosReported).ToString("###,###,##0");
					Items.Add(customer);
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

		public Models.Picking2.Customer SelectedItem
		{
			get => _selectedItem;
			set
			{
				SetProperty(ref _selectedItem, value);
				OnItemSelected(value);
			}
		}

		async void OnItemSelected(Models.Picking2.Customer item)
		{
			if (item == null)
				return;

			var itemId = $"{_picking.PickingId}|{item.Division}|{item.Cliente}|{item.Index}|{item.Suffix}";
			await Shell.Current.GoToAsync($"{nameof(Pickings2OrdersPage)}?{nameof(Pickings2OrdersViewModel.ItemId)}={itemId}");
		}

		public async void LoadItemId(string itemId)
		{
			try
			{
				_picking = Pickings2.GetPicking(int.Parse(itemId));
			}
			catch (Exception)
			{
				Debug.WriteLine("Failed to Load Item");
			}
		}
	}
}
