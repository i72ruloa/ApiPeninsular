using Peninsular.Api.Client.Api;
using Peninsular.Api.Client.Models;
using Peninsular.Api.Client.Models.Zebra;
using Picking.Models;
using Picking.Views;
using System;
using System.Diagnostics;
using System.Linq;
using Xamarin.Forms;

namespace Picking.ViewModels
{
	[QueryProperty(nameof(ItemId), nameof(ItemId))]
	public class PickingsWorkViewModel : BaseViewModel
	{
		public Command Report { get; }
		public Command Check { get; }
		public Command Pictures { get; }
		public Command Close { get; }
		public Command Delete { get; }

		private string itemId;
		private string transporter;
		private string plate;
		private string nif;
		private string quantity;
		private string reported;

		public string Transporter
		{
			get => transporter;
			set => SetProperty(ref transporter, value);
		}
		public string Plate
		{
			get => plate;
			set => SetProperty(ref plate, value);
		}
		public string Nif
		{
			get => nif;
			set => SetProperty(ref nif, value);
		}
		public string Quantity
		{
			get => quantity;
			set => SetProperty(ref quantity, value);
		}
		public string Reported
		{
			get => reported;
			set => SetProperty(ref reported, value);
		}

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

		public PickingsWorkViewModel()
		{
			Report = new Command(OnReportClicked);
			Check = new Command(OnChecktClicked);
			Pictures = new Command(OnPicturesClicked);
			Close = new Command(OnCloseClicked);
			Delete = new Command(OnDeleteClicked);
		}

		private async void OnReportClicked(object obj)
		{
			await Shell.Current.GoToAsync($"{nameof(PickingsDeliveriesPage)}?{nameof(PickingsDeliveriesViewModel.ItemId)}={ItemId}");
		}
		private async void OnChecktClicked(object obj)
		{
			await Shell.Current.GoToAsync($"{nameof(TicketsPage)}?{nameof(TicketsViewModel.ItemId)}={ItemId}");
		}
		private async void OnPicturesClicked(object obj)
		{
			await Shell.Current.GoToAsync($"{nameof(ItemsPage)}");
		}
		private async void OnCloseClicked(object obj)
		{
			var checkReported = true;
			var checkWeight = true;
			var picking = Pickings.GetPicking(Guid.Parse(itemId));
			var tickets = (from d in picking.Deliveries
						   from l in d.Lines
						   from t in l.Tickets
						   select t).ToList();
			foreach (var ticket in tickets)
			{
				if (!ticket.Scanned)
				{
					checkReported = false;
					break;
				}
				if (ticket.Trqt != ticket.Reported)
				{
					checkWeight = false;
					break;
				}
			}
			if (!checkReported)
			{
				await Shell.Current.DisplayAlert("Aviso", "El picking no puede cerrarse. No están reportados todos los tickets.", "Ok");
				return;
			}
			if (!checkWeight)
			{
				await Shell.Current.DisplayAlert("Aviso", "El picking no puede cerrarse. Los pesos reportados no coinciden con los de los tickets.", "Ok");
				return;
			}

			var response = await Shell.Current.DisplayAlert("Aviso", "¿Desea cerrar el picking?", "Si", "No");
			if (response)
			{
				var pickingUpdStatusApi = new PickingUpdStatusApi();
				var pickingUpdStatusRQ = new PickingUpdStatusRQ { Id_Picking = picking.Id, Status = ZebraPickingStatus.Completed };
				var pickingUpdStatusRS = pickingUpdStatusApi.Post(pickingUpdStatusRQ);
				if (pickingUpdStatusRS.Status == "Ok" && pickingUpdStatusRS.Response.Status == ResponseStatus.Success)
				{
					picking.Status = Status.Delete;
					Pickings.SaveInstance();
					await Shell.Current.Navigation.PopAsync();
				}
			}

		}
		private async void OnDeleteClicked(object obj)
		{
			var response = await Shell.Current.DisplayAlert("Aviso", "¿Desea eliminar el picking?", "Si", "No");
			if (response)
			{
				var picking = Pickings.GetPicking(Guid.Parse(itemId));
				picking.Status = Status.Delete;
				Pickings.SaveInstance();
				await Shell.Current.Navigation.PopAsync();
			}
		}

		public async void LoadItemId(string itemId)
		{
			try
			{
				var picking = Pickings.GetPicking(Guid.Parse(itemId));
				if (picking != null)
				{
					Transporter = picking.Transporter;
					Plate = picking.Plate;
					Nif = picking.Nif;
					var t1ckets = (from d in picking.Deliveries
								   from l in d.Lines
								   from t in l.Tickets
								   select t).ToList();
					Quantity = $"Total: {t1ckets.Sum(i => i.Trqt).ToString("###,###,##0")} Kg";
					Reported = $"Reportado: {t1ckets.Where(i => i.Scanned == true).Sum(i => i.Trqt).ToString("###,###,##0")} Kg";
				}
			}
			catch (Exception)
			{
				Debug.WriteLine("Failed to Load Item");
			}
		}
	}
}
