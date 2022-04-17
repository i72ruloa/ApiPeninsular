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
	}
}
