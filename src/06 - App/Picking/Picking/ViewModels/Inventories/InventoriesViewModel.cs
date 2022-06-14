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

namespace Picking.ViewModels
{
	public class InventoriesViewModel : BaseViewModel
	{
		private Models.Inventories.Inventory _selectedItem;

		public ObservableCollection<Models.Inventories.Inventory> Items { get; }
		public Command LoadItemsCommand { get; }
		public Command AddItemCommand { get; }
		public Command<Models.Inventories.Inventory> ItemTapped { get; }

		public InventoriesViewModel()
		{
			Title = "Inventarios";
			Items = new ObservableCollection<Models.Inventories.Inventory>();
			LoadItemsCommand = new Command(async () => await ExecuteLoadItemsCommand());

			ItemTapped = new Command<Models.Inventories.Inventory>(OnItemSelected);

			AddItemCommand = new Command(OnAddItem);
		}

		async Task ExecuteLoadItemsCommand()
		{
			IsBusy = true;

			try
			{
				Items.Clear();
				var inventories = Inventories.GetInstance();
				foreach (var inventory in inventories.Items.OrderBy(i=>i.InventoryId))
					Items.Add(inventory);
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

		public Models.Inventories.Inventory SelectedItem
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

		async void OnItemSelected(Models.Inventories.Inventory item)
		{
			if (item == null)
				return;

			// This will push the InventoriesWorkPage onto the navigation stack
			await Shell.Current.GoToAsync($"{nameof(InventoriesWorkPage)}?{nameof(InventoriesWorkViewModel.ItemId)}={item.InventoryId}");
		}
	}
}
