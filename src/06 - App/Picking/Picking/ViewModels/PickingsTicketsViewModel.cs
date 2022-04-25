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
	public class PickingsTicketsViewModel : BaseViewModel
	{
		private string itemId;
		private string divi;
		private Models.Ticket _selectedItem;
		private Models.Picking _picking;
		private Models.Delivery _delivery;
		private Models.DeliveryLine _deliveryLine;

		public ObservableCollection<Models.Ticket> Items { get; }
		public Command LoadItemsCommand { get; }
		public Command<Models.Ticket> ItemTapped { get; }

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
		public string Divi
		{
			get => divi;
			set => SetProperty(ref divi, value);
		}

		public PickingsTicketsViewModel()
		{
			Title = "Tickets";
			Items = new ObservableCollection<Models.Ticket>();
			LoadItemsCommand = new Command(async () => await ExecuteLoadItemsCommand());

			ItemTapped = new Command<Models.Ticket>(OnItemSelected);
		}

		async Task ExecuteLoadItemsCommand()
		{
			IsBusy = true;

			try
			{
				Items.Clear();

				foreach (var ticket in _deliveryLine.Tickets)
				{
					Items.Add(new Models.Ticket
					{
						Bano = ticket.Bano,
						Bref = ticket.Bref,
						Trqt = ticket.Trqt,
						Rprt = ticket.Trqt.ToString("###,###,##0")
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
		}

		public Models.Ticket SelectedItem
		{
			get => _selectedItem;
			set
			{
				SetProperty(ref _selectedItem, value);
				OnItemSelected(value);
			}
		}


		async void OnItemSelected(Models.Ticket item)
		{
			if (item == null)
				return;

			var itemId = $"{_picking.Id}|{_delivery.Cono}|{_delivery.Divi}|{_delivery.Cuno}|{_delivery.Orno}|{_delivery.Dlix}";
			//await Shell.Current.GoToAsync($"{nameof(PickingsTicketsWorkPage)}?{nameof(PickingsTicketsWorkViewModel.ItemId)}={item.Id}");
		}

		public async void LoadItemId(string itemId)
		{
			try
			{
				var keys = itemId.Split('|');
				_picking = Pickings.GetPicking(Guid.Parse(keys[0]));
				_delivery = _picking.Deliveries.FirstOrDefault(i => i.Cono == Convert.ToInt32(keys[1]) &&
																	i.Divi == keys[2] &&
																	i.Cuno == Convert.ToInt32(keys[3]) &&
																	i.Orno == keys[4] &&
																	i.Dlix == Convert.ToInt32(keys[5]));
				_deliveryLine = _delivery.Lines.FirstOrDefault(i => i.Ponr == Convert.ToInt32(keys[6]) &&
																	i.Itno == keys[7]);
			}
			catch (Exception)
			{
				Debug.WriteLine("Failed to Load Item");
			}
		}

	}
}
