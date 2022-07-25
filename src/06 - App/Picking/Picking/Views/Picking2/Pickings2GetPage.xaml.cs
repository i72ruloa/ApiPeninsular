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
	public partial class Pickings2GetPage : ContentPage
	{
		Pickings2GetViewModel _viewModel;

		public Pickings2GetPage ()
		{
			InitializeComponent ();
            BindingContext = _viewModel = new Pickings2GetViewModel();
		}

		protected override void OnAppearing()
		{
			base.OnAppearing();
			_viewModel.OnAppearing();
		}
	}
}
