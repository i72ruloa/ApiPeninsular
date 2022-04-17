using Picking.ViewModels;
using System.ComponentModel;
using Xamarin.Forms;

namespace Picking.Views
{
    public partial class PickingsWorkPage : ContentPage
    {
        public PickingsWorkPage()
        {
            InitializeComponent();
            BindingContext = new PickingsWorkViewModel();
        }

		private void BtReport_Clicked(object sender, System.EventArgs e)
		{

		}

		private void BtPictures_Clicked(object sender, System.EventArgs e)
		{

		}

		private void BtClose_Clicked(object sender, System.EventArgs e)
		{

		}

		private void BtDelete_Clicked(object sender, System.EventArgs e)
		{

		}
	}
}
