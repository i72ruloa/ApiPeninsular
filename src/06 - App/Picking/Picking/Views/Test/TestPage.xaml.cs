using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Picking.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class TestPage : ContentPage
    {
        public TestPage()
        {
            InitializeComponent();
        }

        private void BtCamera_Clicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new CaneraTestPage(), true);
        }

        private void BtSignature_Clicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new SignatureTestPage(), true);
        }

        private void BtScanner_Clicked(object sender, EventArgs e)
        {
            Navigation.PushModalAsync(new ScannerTestPage(), true);
        }
    }
}