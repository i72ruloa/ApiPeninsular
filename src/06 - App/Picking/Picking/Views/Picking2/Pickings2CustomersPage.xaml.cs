using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Picking.ViewModels;

namespace Picking.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class Pickings2CustomersPage : ContentPage
	{
		Pickings2CustomersViewModel _viewModel;

		public Pickings2CustomersPage()
		{
			InitializeComponent();
            BindingContext = _viewModel = new Pickings2CustomersViewModel();
		}

		protected override void OnAppearing()
		{
			base.OnAppearing();
			_viewModel.OnAppearing();
		}
	}
}
