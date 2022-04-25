using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Picking.ViewModels;

namespace Picking.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class PickingsDeliveriesLinesPage : ContentPage
	{
		PickingsDeliveriesLinesViewModel _viewModel;

		public PickingsDeliveriesLinesPage()
		{
			InitializeComponent();
            BindingContext = _viewModel = new PickingsDeliveriesLinesViewModel();
		}

		protected override void OnAppearing()
		{
			base.OnAppearing();
			_viewModel.OnAppearing();
		}
	}
}
