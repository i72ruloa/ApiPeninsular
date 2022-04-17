using Picking.ViewModels;
using System.ComponentModel;
using Xamarin.Forms;

namespace Picking.Views
{
    public partial class ItemDetailPage : ContentPage
    {
        public ItemDetailPage()
        {
            InitializeComponent();
            BindingContext = new ItemDetailViewModel();
        }
    }
}