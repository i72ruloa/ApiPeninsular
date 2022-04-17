using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Picking.ViewModels;

namespace Picking.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class PickingsTicketsPage : ContentPage
	{
		PickingsTicketsViewModel _viewModel;

		public PickingsTicketsPage()
		{
			InitializeComponent();
            BindingContext = _viewModel = new PickingsTicketsViewModel();
		}

		protected override void OnAppearing()
		{
			base.OnAppearing();
			_viewModel.OnAppearing();
		}
	}
}
