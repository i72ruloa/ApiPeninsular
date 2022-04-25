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
			EtApiKey.Text = settings.ApiKey;
			EtApiSecret.Text = settings.ApiSecret;
			EtAutosave.Text = settings.Autosave.ToString();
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
			settings.ApiKey = EtApiKey.Text;
			settings.ApiSecret = EtApiSecret.Text;
			int.TryParse(EtAutosave.Text, out var autosave);
			settings.Autosave = autosave;
			Settings.SaveInstance();
			BtSave.IsEnabled = false;
		}
	}
}
