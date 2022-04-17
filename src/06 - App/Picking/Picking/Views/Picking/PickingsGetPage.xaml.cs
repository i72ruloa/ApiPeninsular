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
	public partial class PickingsGetPage : ContentPage
	{
		PickingsGetViewModel _viewModel;

		public PickingsGetPage ()
		{
			InitializeComponent ();
            BindingContext = _viewModel = new PickingsGetViewModel();
		}

		protected override void OnAppearing()
		{
			base.OnAppearing();
			_viewModel.OnAppearing();
		}
	}
}
