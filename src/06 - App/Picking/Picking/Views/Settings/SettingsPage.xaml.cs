using Peninsular.Api.Client.Api;
using Peninsular.Api.Client.Models;
using Peninsular.Api.Client.Models.Zebra;
using Picking.Models;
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
			EtApiEndPoint.Text = settings.ApiEndPoint;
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
			settings.ApiEndPoint = EtApiEndPoint.Text;
			Settings.SaveInstance();

			//var pickingGetAvailableApi = new PickingGetAvailableApi();
			//var pickingGetAvailableRQ = new PickingGetAvailableRQ();
			//var pickingGetAvailableRS = pickingGetAvailableApi.Post(pickingGetAvailableRQ);
			//if (pickingGetAvailableRS.Status == "Ok" && pickingGetAvailableRS.Response.Status == ResponseStatus.Success)
			//{
			//	var test = pickingGetAvailableRS.Response;
			//}


			//var zebraLoginApi = new ZebraLoginApi();
			//var loginRQ = new LoginRQ { Account = "MMM", Password = "genesis" };
			//var loginRS = zebraLoginApi.Post(loginRQ);
			//if (loginRS.Status == "Ok" && loginRS.Response.Status == "Success")
			//{
			//	var test = loginRS.Response;
			//}

		}
	}
}
