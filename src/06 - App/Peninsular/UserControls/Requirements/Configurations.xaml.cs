using System;
using System.Collections.Generic;
using System.Linq;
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
		private Customer _customer = null;
		private bool _isConfigurationNew = false;
		private bool _isConfigurationChanged = false;
		private List<Item> _items;

		private readonly RoutedEventHandler ehConfigurationOk;
		private readonly RoutedEventHandler ehConfigurationCancel;
		private readonly RoutedEventHandler ehConfigurationApply;

		public Configurations()
		{
			InitializeComponent();

			ehConfigurationOk = new RoutedEventHandler(BtConfigurationOk_Click);
			ehConfigurationCancel = new RoutedEventHandler(BtConfigurationCancel_Click);
			ehConfigurationApply = new RoutedEventHandler(BtConfigurationApply_Click);

			CbConfigurationTransport.Items.Clear();
			CbConfigurationTransport.Items.Add("Todos los transportes");
			CbConfigurationTransport.Items.Add("Transporte normal");
			CbConfigurationTransport.Items.Add("Transporte basculante");
			CbConfigurationTransport.Items.Add("Contenedor 20 piés");
			CbConfigurationTransport.Items.Add("Contenedor open top");

			var itemGetAllApi = new ItemGetAllApi();
			var itemGetAllRQ = new ItemGetAllRQ { };
			var itemGetAllRS = itemGetAllApi.Post(itemGetAllRQ);
			if (itemGetAllRS.Status == "Ok" && itemGetAllRS.Response.Status == ResponseStatus.Success)
				_items = itemGetAllRS.Response.Items;
			else
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);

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
			var settings = Settings.GetInstance();
			var configurationGetByCustomerApi = new ConfigurationGetByCustomerApi();
			var configurationGetByCustomerRQ = new ConfigurationGetByCustomerRQ { Customer = _customer != null ? _customer.MovexId : 0 };
			var configurationGetByCustomerRS = configurationGetByCustomerApi.Post(configurationGetByCustomerRQ);
			if (configurationGetByCustomerRS.Status == "Ok" && configurationGetByCustomerRS.Response.Status == ResponseStatus.Success)
			{
				var items = new List<ConfigurationItem>();
				foreach (var item in configurationGetByCustomerRS.Response.Configurations)
				{
					items.Add(new ConfigurationItem
					{
						ConfigurationId = item.ConfigurationId,
						Item = !string.IsNullOrEmpty(item.Item.Articulo) ? $"{item.Item.Articulo } - {item.Item.Nombre}" : "Todos los artículos",
						Transport = item.Transport,
						Order = item.Order,
						Extension = item.Extension.Name
					});
				}
				LvConfigurations.ItemsSource = items;
			}
			else
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}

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
				Customer = _customer != null ? _customer.MovexId : 0,
				Item = new Item { Articulo = String.Empty },
				Transport = "Todos los transportes",
				Extension = new Extension { ExtensionId = Guid.Empty }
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
				var settings = Settings.GetInstance();
				var configurationGetByIdApi = new ConfigurationGetByIdApi();
				var configurationGetByIdRQ = new ConfigurationGetByIdRQ { ConfigurationId = ((ConfigurationItem)LvConfigurations.SelectedItem).ConfigurationId };
				var configurationGetByIdRS = configurationGetByIdApi.Post(configurationGetByIdRQ);
				if (configurationGetByIdRS.Status == "Ok" && configurationGetByIdRS.Response.Status == ResponseStatus.Success)
				{
					_configuration = configurationGetByIdRS.Response.Configuration;
					ConfigurationLoad();
					ConfigurationDisplayPanel(2);
				}
				else
				{
					MainOpacity(0.5d);
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
					MainOpacity(1d);
				}
				this.Cursor = Cursors.Arrow;
			}
		}
		private void BtConfigurationDelete_Click(object sender, RoutedEventArgs e)
		{
			MainOpacity(0.5d);
			var configuration = (ConfigurationItem)LvConfigurations.SelectedItem;
			if (Message.ShowWindow($"¿Desea eliminar la configuración?", Message.MessageType.YesNo) == Message.MessageReturn.Yes)
			{
				var settings = Settings.GetInstance();
				var configurationDelApi = new ConfigurationDelApi();
				var configurationDelRQ = new ConfigurationDelRQ { ConfigurationId = configuration.ConfigurationId };
				var configurationDelRS = configurationDelApi.Post(configurationDelRQ);
				if (configurationDelRS.Status == "Ok" && configurationDelRS.Response.Status == ResponseStatus.Success)
					LvConfigurationsRefresh();
				else
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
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
			var customer = Customers.ShowWindow(true);
			if (customer != null)
			{
				if (customer.MovexId == 0)
				{
					_customer = null;
					LbConfigurationCustomer.Content = "Todos los clientes";
				}
				else
				{
					_customer = customer;
					LbConfigurationCustomer.Content = $"{_customer.MovexId} - {_customer.Name}";
				}
				LvConfigurationsRefresh();
			}
		}
		private void BtConfigurationItem_Click(object sender, RoutedEventArgs e)
		{
			var item = Windows.Items.ShowWindow();
			if (item != null)
			{
				TbConfigurationItem.Text = item.Articulo;
				LbConfigurationItem.Content = item.Nombre;
			}
		}
		private void TbConfigurationItem_LostFocus(object sender, RoutedEventArgs e)
		{
			if (!string.IsNullOrWhiteSpace(TbConfigurationItem.Text))
			{
				TbConfigurationItem.Text.Trim();
				var item = _items.FirstOrDefault(i => i.Articulo == TbConfigurationItem.Text);
				if (item != null)
					LbConfigurationItem.Content = item.Nombre;
				else
				{
					MainOpacity(0.5d);
					Message.ShowWindow($"El artículo {TbConfigurationItem.Text} no existe.", Message.MessageType.Ok);
					MainOpacity(1d);
					TbConfigurationItem.Text = string.Empty;
					LbConfigurationItem.Content = "Todos los artículos";
				}
			}
			else
				LbConfigurationItem.Content = "Todos los artículos";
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
			if (CbConfigurationExtension.SelectedIndex < 0)
			{
				TbConfiguration.IsSelected = true;
				MainOpacity(0.5d);
				Message.ShowWindow("Debe de seleccionar una extensión.", Message.MessageType.Ok);
				MainOpacity(1d);
				CbConfigurationExtension.Focus();
				return false;
			}

			return true;
		}
		private void ConfigurationLoad()
		{
			var settings = Settings.GetInstance();

			var extensionGetAllApi = new ExtensionGetAllApi();
			var extensionGetAllRQ = new ExtensionGetAllRQ { };
			var extensionGetAllRS = extensionGetAllApi.Post(extensionGetAllRQ);
			if (extensionGetAllRS.Status == "Ok" && extensionGetAllRS.Response.Status == ResponseStatus.Success)
				CbConfigurationExtension.ItemsSource = extensionGetAllRS.Response.Extensions;
			else
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}

			if (_configuration.Item != null && _configuration.Item.Articulo != null)
				TbConfigurationItem.Text = _configuration.Item.Articulo.Trim();
			else
				TbConfigurationItem.Text = String.Empty;
			var item = _items.FirstOrDefault(i => i.Articulo == TbConfigurationItem.Text);
			if (item != null)
				LbConfigurationItem.Content = item.Nombre;
			else
				LbConfigurationItem.Content = "Todos los artículos";

			CbConfigurationTransport.Text = _configuration.Transport;
			TbConfigurationOrder.Text = _configuration.Order;
			CbConfigurationExtension.SelectedValue = _configuration.Extension.ExtensionId;
		}
		private void ConfigurationRestore()
		{
			_configuration.Item = new Item { Articulo = TbConfigurationItem.Text };
			_configuration.Transport = CbConfigurationTransport.Text;
			_configuration.Order = TbConfigurationOrder.Text;
			_configuration.Extension = new Extension { ExtensionId = (Guid)CbConfigurationExtension.SelectedValue };
		}
		private void ConfigurationSave()
		{
			this.Cursor = Cursors.Wait;

			ConfigurationRestore();

			var settings = Settings.GetInstance();
			if (_isConfigurationNew)
			{
				var configurationAddApi = new ConfigurationAddApi();
				var configurationAddRQ = new ConfigurationAddRQ
				{
					Customer = _configuration.Customer,
					Item = !string.IsNullOrEmpty(_configuration.Item.Articulo) ? _configuration.Item.Articulo : null,
					Transport = _configuration.Transport,
					Order = _configuration.Order,
					ExtensionId = _configuration.Extension.ExtensionId
				};
				var configurationAddRS = configurationAddApi.Post(configurationAddRQ);
				if (configurationAddRS.Status == "Ok" && configurationAddRS.Response.Status == ResponseStatus.Success)
					_configuration.ConfigurationId = configurationAddRS.Response.ConfigurationId;
				else
				{
					MainOpacity(0.5d);
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
					MainOpacity(1d);
				}
			}
			else
			{
				var configurationUpdApi = new ConfigurationUpdApi();
				var configurationUpdRQ = new ConfigurationUpdRQ
				{
					ConfigurationId = _configuration.ConfigurationId,
					Customer = _configuration.Customer,
					Item = !string.IsNullOrEmpty(_configuration.Item.Articulo) ? _configuration.Item.Articulo : null,
					Transport = _configuration.Transport,
					ExtensionId = _configuration.Extension.ExtensionId
				};
				var configurationUpdRS = configurationUpdApi.Post(configurationUpdRQ);
				if (configurationUpdRS.Status != "Ok" || configurationUpdRS.Response.Status != ResponseStatus.Success)
				{
					MainOpacity(0.5d);
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
					MainOpacity(1d);
				}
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
			public string Item { get; set; }
			public string Transport { get; set; }
			public string Order { get; set; }
			public string Extension { get; set; }
		}
		#endregion
	}
}
