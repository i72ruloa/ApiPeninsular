using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Picking.ViewModels;
using Picking.Views.Inventories;

namespace Picking.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class InventoriesPage : ContentPage
	{
		InventoriesViewModel _viewModel;

		public InventoriesPage()
		{
			InitializeComponent();
            BindingContext = _viewModel = new InventoriesViewModel();
		}

		protected override void OnAppearing()
		{
			base.OnAppearing();
			_viewModel.OnAppearing();
		}

		private void ToolbarItem_Clicked(object sender, EventArgs e)
		{
			Navigation.PushAsync(new InventoriesGetPage(), true);
		}
	}
}
