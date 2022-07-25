using Peninsular.Api.Client.Api;
using Peninsular.Api.Client.Models;
using Peninsular.Api.Client.Models.Zebra;
using Picking.Models;
using Picking.Views;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Picking.ViewModels
{
	public class Pickings2ViewModel : BaseViewModel
	{
		private Models.Picking2.Picking _selectedItem;

		public ObservableCollection<Models.Picking2.Picking> Items { get; }
		public Command LoadItemsCommand { get; }
		public Command AddItemCommand { get; }
		public Command<Models.Picking2.Picking> ItemTapped { get; }

		public Pickings2ViewModel()
		{
			Title = "Pickings Preparación";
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
				Items.Clear();
				var pickings = Pickings2.GetInstance();
				foreach (var picking in pickings.Items)
					Items.Add(picking);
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
			await Shell.Current.GoToAsync(nameof(Pickings2GetPage));
		}

		async void OnItemSelected(Models.Picking2.Picking item)
		{
			if (item == null)
				return;

			// This will push the PickingsWorkPage onto the navigation stack
			await Shell.Current.GoToAsync($"{nameof(Pickings2CustomersPage)}?{nameof(Pickings2CustomersViewModel.ItemId)}={item.PickingId}");
		}
	}
}
