using System;
using System.Collections.Generic;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Picking.ViewModels;

namespace Picking.Views.Inventories
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class InventoriesWarehousePage : ContentPage
	{
		InventoriesWarehouseViewModel _viewModel;

		public InventoriesWarehousePage()
		{
			InitializeComponent();
            BindingContext = _viewModel = new InventoriesWarehouseViewModel();
		}

		protected override void OnAppearing()
		{
			base.OnAppearing();
			_viewModel.OnAppearing();
		}

	}
}
