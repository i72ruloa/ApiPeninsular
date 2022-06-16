using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Picking.ViewModels;
using Picking.Views.Inventories;

namespace Picking.Views.Inventories
{
	public partial class InventoriesWorkPage : ContentPage
	{
		InventoriesWorkViewModel _viewModel;

		public InventoriesWorkPage()
		{
			InitializeComponent();
            BindingContext = _viewModel = new InventoriesWorkViewModel();
		}

		protected override void OnAppearing()
		{
			base.OnAppearing();
			_viewModel.OnAppearing();
		}
		protected override void OnDisappearing()
		{
			base.OnDisappearing();
			_viewModel.OnDisappearing();
		}
	}
}
