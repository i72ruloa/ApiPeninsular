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
    public partial class ScannerTestPage : ContentPage
    {
        private bool _isLive = false;

        public ScannerTestPage()
        {
            InitializeComponent();

            _isLive = true;
            var zebra = Zebra.GetInstance();
            zebra.Data = string.Empty;

            Device.StartTimer(new TimeSpan(0, 0, 0, 0, 100), () =>
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    zebra = Zebra.GetInstance();
                    if (zebra.Enabled)
                    {
                        if (!string.IsNullOrEmpty(zebra.Data))
                        {
                            LbText.Text = zebra.Data;
                            zebra.Data = string.Empty;
                        }
                    }
                });
                return _isLive;
            });
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            var zebra = Zebra.GetInstance();
            zebra.Enabled = true;
        }
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            var zebra = Zebra.GetInstance();
            zebra.Enabled = false;
        }

        private void BtClose_Clicked(object sender, EventArgs e)
        {
            _isLive = false;
            Navigation.PopModalAsync();
        }
    }
}