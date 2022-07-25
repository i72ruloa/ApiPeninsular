using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Picking.ViewModels;

namespace Picking.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class Pickings2RequirementsPage : ContentPage
	{
		Pickings2RequirementsViewModel _viewModel;

		public Pickings2RequirementsPage()
		{
			InitializeComponent();
            BindingContext = _viewModel = new Pickings2RequirementsViewModel();
		}

		protected override void OnAppearing()
		{
			base.OnAppearing();
			_viewModel.OnAppearing();
		}
	}
}
