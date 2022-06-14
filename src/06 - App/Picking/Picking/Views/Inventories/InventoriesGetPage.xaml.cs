using System;
using System.Collections.Generic;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Picking.ViewModels;

namespace Picking.Views.Inventories
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class InventoriesGetPage : ContentPage
	{
		InventoriesGetViewModel _viewModel;

		public InventoriesGetPage()
		{
			InitializeComponent();
            BindingContext = _viewModel = new InventoriesGetViewModel();
		}

		protected override void OnAppearing()
		{
			base.OnAppearing();
			_viewModel.OnAppearing();
		}
	}
}
