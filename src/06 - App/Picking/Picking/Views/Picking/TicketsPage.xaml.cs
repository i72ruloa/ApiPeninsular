using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Picking.ViewModels;

namespace Picking.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class TicketsPage : ContentPage
	{
		TicketsViewModel _viewModel;

		public TicketsPage()
		{
			InitializeComponent();
            BindingContext = _viewModel = new TicketsViewModel();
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
