using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Picking.ViewModels;

namespace Picking.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class PickingsDeliveriesPage : ContentPage
	{
		PickingsDeliveriesViewModel _viewModel;

		public PickingsDeliveriesPage()
		{
			InitializeComponent();
            BindingContext = _viewModel = new PickingsDeliveriesViewModel();
		}

		protected override void OnAppearing()
		{
			base.OnAppearing();
			_viewModel.OnAppearing();
		}
	}
}
