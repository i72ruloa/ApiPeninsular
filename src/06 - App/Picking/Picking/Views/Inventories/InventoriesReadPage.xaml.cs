using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Picking.ViewModels;

namespace Picking.Views.Inventories
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class InventoriesReadPage : ContentPage
	{
		InventoriesReadViewModel _viewModel;

		public InventoriesReadPage()
		{
			InitializeComponent();
            BindingContext = _viewModel = new InventoriesReadViewModel();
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

		private void BtnShow_Clicked(object sender, EventArgs e)
		{
			if (BtnShow.Text == "Ver todos")
				BtnShow.Text = "Pendientes";
			else
				BtnShow.Text = "Ver todos";
			_viewModel.OnShow(BtnShow.Text);
		}
	}
}
