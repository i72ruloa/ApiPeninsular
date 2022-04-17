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
	public class PickingsDeliveriesLinesViewModel : BaseViewModel
	{
		private string itemId;
		private string divi;
		private Models.DeliveryLine _selectedItem;
		private Models.Picking _picking;
		private Models.Delivery _delivery;

		public ObservableCollection<Models.DeliveryLine> Items { get; }
		public Command LoadItemsCommand { get; }
		public Command<Models.DeliveryLine> ItemTapped { get; }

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

		public PickingsDeliveriesLinesViewModel()
		{
			Title = "Seleccionar línea";
			Items = new ObservableCollection<Models.DeliveryLine>();
			LoadItemsCommand = new Command(async () => await ExecuteLoadItemsCommand());

			ItemTapped = new Command<Models.DeliveryLine>(OnItemSelected);
		}

		async Task ExecuteLoadItemsCommand()
		{
			IsBusy = true;

			try
			{
				Items.Clear();

				foreach (var line in _delivery.Lines)
				{
					var trqt = (from l in _delivery.Lines
								from t in l.Tickets
								where l.Ponr == line.Ponr &&
									  l.Itno == line.Itno
								select t).Sum(i => i.Trqt).ToString("###,###,##0");

					Items.Add(new Models.DeliveryLine
					{
						Ponr = line.Ponr,
						Itno = line.Itno,
						Fuds = line.Fuds,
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

		public Models.DeliveryLine SelectedItem
		{
			get => _selectedItem;
			set
			{
				SetProperty(ref _selectedItem, value);
				OnItemSelected(value);
			}
		}


		async void OnItemSelected(Models.DeliveryLine item)
		{
			if (item == null)
				return;

			var itemId = $"{_picking.Id}|{_delivery.Cono}|{_delivery.Divi}|{_delivery.Cuno}|{_delivery.Orno}|{_delivery.Dlix}";
			//await Shell.Current.GoToAsync($"{nameof(PickingsDeliveriesLinesWorkPage)}?{nameof(PickingsDeliveriesLinesWorkViewModel.ItemId)}={item.Id}");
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
			}
			catch (Exception)
			{
				Debug.WriteLine("Failed to Load Item");
			}
		}

	}
}
