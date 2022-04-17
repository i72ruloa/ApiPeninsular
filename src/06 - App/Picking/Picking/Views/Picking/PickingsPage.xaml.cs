using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Picking.ViewModels;

namespace Picking.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class PickingsPage : ContentPage
	{
		PickingsViewModel _viewModel;

		public PickingsPage()
		{
			InitializeComponent();
            BindingContext = _viewModel = new PickingsViewModel();
		}

		protected override void OnAppearing()
		{
			base.OnAppearing();
			_viewModel.OnAppearing();
		}

		private void ToolbarItem_Clicked(object sender, EventArgs e)
		{
			Navigation.PushAsync(new PickingsGetPage(), true);
		}
	}
}
