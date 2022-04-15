using Peninsular.Api.Client.Api;
using Peninsular.Api.Client.Models;
using Peninsular.Api.Client.Models.Zebra;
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
	public partial class SettingsPage : ContentPage
	{
		public SettingsPage()
		{
			InitializeComponent();

			var settings = Settings.GetInstance();
			EtDevice.Text = settings.Device;
			BtSave.IsEnabled = false;
		}

		private void EtDevice_TextChanged(object sender, TextChangedEventArgs e)
		{
			BtSave.IsEnabled = true;
		}

		private void BtSave_Clicked(object sender, EventArgs e)
		{
			var settings = Settings.GetInstance();
			settings.Device = EtDevice.Text;
			Settings.SaveInstance();

			var zebraLoginApi = new ZebraLoginApi();
			var loginRQ = new LoginRQ { Account = "MMM", Password = "genesis" };
			var loginRS = zebraLoginApi.Post(loginRQ);
			if (loginRS.Status == "Ok" && loginRS.Response.Status == "Success")
			{
				var test = loginRS.Response;
			}

		}
	}
}
