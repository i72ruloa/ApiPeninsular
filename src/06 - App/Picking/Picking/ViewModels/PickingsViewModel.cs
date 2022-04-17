using Peninsular.Api.Client.Api;
using Peninsular.Api.Client.Models;
using Peninsular.Api.Client.Models.Zebra;
using Picking.Models;
using Picking.Views;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Picking.ViewModels
{
    public class PickingsViewModel : BaseViewModel
    {
        private Models.Picking _selectedItem;

        public ObservableCollection<Models.Picking> Items { get; }
        public Command LoadItemsCommand { get; }
        public Command AddItemCommand { get; }
        public Command<Models.Picking> ItemTapped { get; }

        public PickingsViewModel()
        {
            Title = "Pickings";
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
					var test = pickingGetAvailableRS.Response;
					Items.Clear();
					foreach (var picking in pickingGetAvailableRS.Response.Pickings)
					{
						Items.Add(new Models.Picking
						{
							Id = picking.Id,
							Transporter = $"{picking.Id_Transporter} - {picking.Name_Transporter}",
							Plate = picking.Plate_1,
							Nif = picking.Nif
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

            // This will push the ItemDetailPage onto the navigation stack
            await Shell.Current.GoToAsync($"{nameof(ItemDetailPage)}?{nameof(ItemDetailViewModel.ItemId)}={item.Id}");
        }
    }
}
