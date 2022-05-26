using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Agsw.Peninsular.Models.Enums;
using Agsw.Peninsular.Models.Requirements;
using Peninsular.Api.Client.Api.Requirements;
using Peninsular.Windows;

namespace Peninsular.UserControls.Requirements
{
	/// <summary>
	/// Lógica de interacción para Configurations.xaml
	/// </summary>
	public partial class Configurations : UserControl
	{
		public delegate void EventHandler(Object sender, object e);
		public event EventHandler EhOpacity;

		private Configuration _configuration = null;
		private Agsw.Peninsular.Models.Requirements.Customer _customer = null;
		private bool _isConfigurationNew = false;
		private bool _isConfigurationChanged = false;

		private readonly RoutedEventHandler ehConfigurationOk;
		private readonly RoutedEventHandler ehConfigurationCancel;
		private readonly RoutedEventHandler ehConfigurationApply;

		public Configurations()
		{
			InitializeComponent();

			ehConfigurationOk = new RoutedEventHandler(BtConfigurationOk_Click);
			ehConfigurationCancel = new RoutedEventHandler(BtConfigurationCancel_Click);
			ehConfigurationApply = new RoutedEventHandler(BtConfigurationApply_Click);

			ConfigurationDisplayPanel(1);
		}

		private void UserControl_Loaded(object sender, RoutedEventArgs e)
		{
			LvConfigurationsRefresh();
		}

		protected virtual void MainOpacity(object e)
		{
			if (e != null)
			{
				if (e is double environment)
					EhOpacity(this, e);
			}
		}

		#region Configurations
		private void LvConfigurationsRefresh()
		{
			LvConfigurationsRefresh(Guid.Empty);
		}
		private void LvConfigurationsRefresh(Guid configurationId)
		{
			this.Cursor = Cursors.Wait;
			//var settings = Settings.GetInstance();
			//var configurationGetAllApi = new ConfigurationGetAllApi();
			//var configurationGetAllRQ = new ConfigurationGetAllRQ { };
			//var configurationGetAllRS = configurationGetAllApi.Post(configurationGetAllRQ);
			//if (configurationGetAllRS.Status == "Ok" && configurationGetAllRS.Response.Status == ResponseStatus.Success)
			//{
			//	var items = new List<ConfigurationItem>();
			//	foreach (var item in configurationGetAllRS.Response.Configurations)
			//	{
			//		items.Add(new ConfigurationItem
			//		{
			//			ConfigurationId = item.ConfigurationId,
			//			Name = item.Name
			//		});
			//	}
			//	LvConfigurations.ItemsSource = items;
			//}
			//else
			//{
			//	MainOpacity(0.5d);
			//	Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
			//	MainOpacity(1d);
			//}

			if (configurationId != Guid.Empty)
			{
				foreach (var item in LvConfigurations.Items)
				{
					if (((ConfigurationItem)item).ConfigurationId == configurationId)
					{
						LvConfigurations.SelectedItem = item;
						break;
					}
				}
			}
			LvConfigurations_SelectionChanged(LvConfigurations, null);
			this.Cursor = Cursors.Arrow;
		}
		private void LvConfigurations_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (LvConfigurations.SelectedItems.Count > 0)
			{
				BtConfigurationEdit.IsEnabled = true;
				BtConfigurationDelete.IsEnabled = true;
			}
			else
			{
				BtConfigurationEdit.IsEnabled = false;
				BtConfigurationDelete.IsEnabled = false;
			}
		}
		private void LvConfigurations_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			BtConfigurationEdit_Click(BtConfigurationEdit, new RoutedEventArgs());
		}

		private void BtConfigurationAdd_Click(object sender, RoutedEventArgs e)
		{
			_isConfigurationNew = true;
			_isConfigurationChanged = false;
			_configuration = new Configuration
			{
				ConfigurationId = Guid.NewGuid(),
				Customer = 0,
			};
			ConfigurationLoad();
			ConfigurationDisplayPanel(2);
		}
		private void BtConfigurationEdit_Click(object sender, RoutedEventArgs e)
		{
			_isConfigurationNew = false;
			_isConfigurationChanged = false;
			if (LvConfigurations.SelectedItems.Count > 0)
			{
				this.Cursor = Cursors.Wait;
				//var settings = Settings.GetInstance();
				//var configurationGetByIdApi = new ConfigurationGetByIdApi();
				//var configurationGetByIdRQ = new ConfigurationGetByIdRQ { ConfigurationId = ((ConfigurationItem)LvConfigurations.SelectedItem).ConfigurationId };
				//var configurationGetByIdRS = configurationGetByIdApi.Post(configurationGetByIdRQ);
				//if (configurationGetByIdRS.Status == "Ok" && configurationGetByIdRS.Response.Status == ResponseStatus.Success)
				//{
				//	_configuration = configurationGetByIdRS.Response.Configuration;
				//	ConfigurationLoad();
				//	ConfigurationDisplayPanel(2);
				//}
				//else
				//{
				//	MainOpacity(0.5d);
				//	Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				//	MainOpacity(1d);
				//}
				this.Cursor = Cursors.Arrow;
			}
		}
		private void BtConfigurationDelete_Click(object sender, RoutedEventArgs e)
		{
			MainOpacity(0.5d);
			var configuration = (ConfigurationItem)LvConfigurations.SelectedItem;
			if (Message.ShowWindow($"¿Desea eliminar la extensión {configuration.Name}?", Message.MessageType.YesNo) == Message.MessageReturn.Yes)
			{
				//var settings = Settings.GetInstance();
				//var configurationDelApi = new ConfigurationDelApi();
				//var configurationDelRQ = new ConfigurationDelRQ { ConfigurationId = configuration.ConfigurationId };
				//var configurationDelRS = configurationDelApi.Post(configurationDelRQ);
				//if (configurationDelRS.Status == "Ok" && configurationDelRS.Response.Status == ResponseStatus.Success)
				//	LvConfigurationsRefresh();
				//else
				//	Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
			}
			MainOpacity(1d);
		}
		private void BtConfigurationRefresh_Click(object sender, RoutedEventArgs e)
		{
			if (LvConfigurations.SelectedItems.Count > 0)
				LvConfigurationsRefresh(((ConfigurationItem)LvConfigurations.SelectedItem).ConfigurationId);
			else
				LvConfigurationsRefresh();
		}
		private void BtConfigurationCustomer_Click(object sender, RoutedEventArgs e)
		{
			var customer = Windows.Customer.ShowWindow();
			if (customer != null)
			{
				_customer = customer;
				LbConfigurationCustomer.Content = $"{_customer.MovexId} - {_customer.Name}";
				LvConfigurations_SelectionChanged(LvConfigurations, null);
			}
		}

		private void BtConfigurationOk_Click(object sender, RoutedEventArgs e)
		{
			if (ConfigurationCheck())
			{
				ConfigurationSave();
				ConfigurationDisplayPanel(1);
			}
		}
		private void BtConfigurationCancel_Click(object sender, RoutedEventArgs e)
		{
			ConfigurationDisplayPanel(1);
		}
		private void BtConfigurationApply_Click(object sender, RoutedEventArgs e)
		{
			if (ConfigurationCheck())
			{
				ConfigurationSave();
				Buttons.ApplyEnabled.SetValue(ConfigurationPanel1, false);
			}
		}

		private bool ConfigurationCheck()
		{
			if (string.IsNullOrEmpty(TbConfigurationItem.Text))
			{
				TbConfiguration.IsSelected = true;
				MainOpacity(0.5d);
				Message.ShowWindow("El campo descripción es obligatorio.", Message.MessageType.Ok);
				MainOpacity(1d);
				TbConfigurationItem.Focus();
				return false;
			}

			return true;
		}
		private void ConfigurationLoad()
		{
			var settings = Settings.GetInstance();

			//var listGetAllApi = new ListGetAllApi();
			//var listGetAllRQ = new ListGetAllRQ { };
			//var listGetAllRS = listGetAllApi.Post(listGetAllRQ);
			//if (listGetAllRS.Status == "Ok" && listGetAllRS.Response.Status == ResponseStatus.Success)
			//	CbConfigurationLists.ItemsSource = listGetAllRS.Response.Lists;
			//else
			//{
			//	MainOpacity(0.5d);
			//	Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
			//	MainOpacity(1d);
			//}

			TbConfigurationItem.Text = _configuration.Customer.ToString();
		}
		private void ConfigurationRestore()
		{
			//_configuration.Customer = TbConfigurationName.Text;
		}
		private void ConfigurationSave()
		{
			this.Cursor = Cursors.Wait;

			ConfigurationRestore();

			var settings = Settings.GetInstance();
			if (_isConfigurationNew)
			{
				//var configurationAddApi = new ConfigurationAddApi();
				//var configurationAddRQ = new ConfigurationAddRQ
				//{
				//	Customer = _configuration.Customer,
				//};
				//var configurationAddRS = configurationAddApi.Post(configurationAddRQ);
				//if (configurationAddRS.Status == "Ok" || configurationAddRS.Response.Status == ResponseStatus.Success)
				//	_configuration.ConfigurationId = configurationAddRS.Response.ConfigurationId;
				//else
				//{
				//	MainOpacity(0.5d);
				//	Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				//	MainOpacity(1d);
				//}
			}
			else
			{
				//var configurationUpdApi = new ConfigurationUpdApi();
				//var configurationUpdRQ = new ConfigurationUpdRQ
				//{
				//	ConfigurationId = _configuration.ConfigurationId,
				//	Customer = _configuration.Customer,
				//	Item = _configuration.Item,
				//	Transport = _configuration.Transport,
				//};
				//var configurationUpdRS = configurationUpdApi.Post(configurationUpdRQ);
				//if (configurationUpdRS.Status != "Ok" || configurationUpdRS.Response.Status != ResponseStatus.Success)
				//{
				//	MainOpacity(0.5d);
				//	Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				//	MainOpacity(1d);
				//}
			}

			_isConfigurationNew = false;
			_isConfigurationChanged = true;
			this.Cursor = Cursors.Arrow;
		}

		private void ConfigurationDisplayPanel(int panel)
		{
			switch (panel)
			{
				case 1:
					Buttons.OkClick.DeRegisterHandler(ehConfigurationOk);
					Buttons.CancelClick.DeRegisterHandler(ehConfigurationCancel);
					Buttons.ApplyClick.DeRegisterHandler(ehConfigurationApply);
					Buttons.ApplyEnabled.DeRegisterObject(ConfigurationPanel1);
					if (_isConfigurationChanged)
						LvConfigurationsRefresh(_configuration.ConfigurationId);
					ConfigurationPanel1.Visibility = Visibility.Visible;
					ConfigurationPanel2.Visibility = Visibility.Collapsed;
					TbConfiguration.IsSelected = true;
					break;
				case 2:
					Buttons.OkClick.RegisterHandler(ehConfigurationOk);
					Buttons.CancelClick.RegisterHandler(ehConfigurationCancel);
					Buttons.ApplyClick.RegisterHandler(ehConfigurationApply);
					Buttons.ApplyEnabled.RegisterObject(ConfigurationPanel1);
					Buttons.ApplyEnabled.SetValue(ConfigurationPanel1, false);
					ConfigurationPanel1.Visibility = Visibility.Collapsed;
					ConfigurationPanel2.Visibility = Visibility.Visible;
					break;
			}
		}

		private void ConfigurationPanel2_KeyDown(object sender, KeyEventArgs e)
		{
			switch (e.Key)
			{
				case Key.Enter:
					BtConfigurationOk_Click(Buttons, null);
					break;
				case Key.Escape:
					BtConfigurationCancel_Click(Buttons, null);
					break;
			}
		}
		private void ConfigurationPanel2_TextChanged(object sender, TextChangedEventArgs e)
		{
			Buttons.ApplyEnabled.SetValue(ConfigurationPanel1, true);
		}
		private void ConfigurationPanel2_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			Buttons.ApplyEnabled.SetValue(ConfigurationPanel1, true);
		}

		protected class ConfigurationItem
		{
			public Guid ConfigurationId { get; set; }
			public string Name { get; set; }
			public string Selection { get; set; }
			public string Type { get; set; }
		}
		#endregion
	}
}
