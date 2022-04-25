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
	public class PickingsDeliveriesViewModel : BaseViewModel
	{
		private string itemId;
		private string divi;
		private Models.Delivery _selectedItem;
		private Models.Picking _picking;

		public ObservableCollection<Models.Delivery> Items { get; }
		public Command LoadItemsCommand { get; }
		public Command<Models.Delivery> ItemTapped { get; }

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

		public PickingsDeliveriesViewModel()
		{
			Title = "Seleccionar entrega";
			Items = new ObservableCollection<Models.Delivery>();
			LoadItemsCommand = new Command(async () => await ExecuteLoadItemsCommand());

			ItemTapped = new Command<Models.Delivery>(OnItemSelected);
		}

		async Task ExecuteLoadItemsCommand()
		{
			IsBusy = true;

			try
			{
				Items.Clear();

				foreach (var delivery in _picking.Deliveries)
				{
					var trqt = (from d in _picking.Deliveries
								from l in d.Lines
								from t in l.Tickets
								where d.Cono == delivery.Cono &&
									  d.Divi == delivery.Divi &&
									  d.Cuno == delivery.Cuno &&
									  d.Orno == delivery.Orno &&
									  d.Dlix == delivery.Dlix
								select t).Sum(i => i.Trqt).ToString("###,###,##0");

					Items.Add(new Models.Delivery
					{
						Cono = delivery.Cono,
						Divi = delivery.Divi,
						Cuno = delivery.Cuno,
						Cunm = delivery.Cunm,
						Orno = delivery.Orno,
						Dlix = delivery.Dlix,
						Trqt = trqt,
						Rprt = "0"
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

		public Models.Delivery SelectedItem
		{
			get => _selectedItem;
			set
			{
				SetProperty(ref _selectedItem, value);
				OnItemSelected(value);
			}
		}

		async void OnItemSelected(Models.Delivery item)
		{
			if (item == null)
				return;

			var itemId = $"{_picking.Id}|{item.Cono}|{item.Divi}|{item.Cuno}|{item.Orno}|{item.Dlix}";
			await Shell.Current.GoToAsync($"{nameof(PickingsDeliveriesLinesPage)}?{nameof(PickingsDeliveriesLinesViewModel.ItemId)}={itemId}");
		}

		public async void LoadItemId(string itemId)
		{
			try
			{
				_picking = Pickings.GetPicking(Guid.Parse(itemId));
			}
			catch (Exception)
			{
				Debug.WriteLine("Failed to Load Item");
			}
		}

	}
}
