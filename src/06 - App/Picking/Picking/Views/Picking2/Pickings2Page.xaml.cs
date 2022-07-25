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
	public partial class Pickings2Page : ContentPage
	{
		Pickings2ViewModel _viewModel;

		public Pickings2Page()
		{
			InitializeComponent();
            BindingContext = _viewModel = new Pickings2ViewModel();
		}

		protected override void OnAppearing()
		{
			base.OnAppearing();
			_viewModel.OnAppearing();
		}

		private void ToolbarItem_Clicked(object sender, EventArgs e)
		{
			Navigation.PushAsync(new Pickings2GetPage(), true);
		}
	}
}
