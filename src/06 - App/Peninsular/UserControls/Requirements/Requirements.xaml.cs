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
	/// Lógica de interacción para Requirements.xaml
	/// </summary>
	public partial class Requirements : UserControl
	{
		public delegate void EventHandler(Object sender, object e);
		public event EventHandler EhOpacity;

		private Customer _customer = null;
		private bool _isRequirementChanged = false;

		private readonly RoutedEventHandler ehRequirementOk;
		private readonly RoutedEventHandler ehRequirementCancel;
		private readonly RoutedEventHandler ehRequirementApply;

		public Requirements()
		{
			InitializeComponent();

			ehRequirementOk = new RoutedEventHandler(BtRequirementOk_Click);
			ehRequirementCancel = new RoutedEventHandler(BtRequirementCancel_Click);
			ehRequirementApply = new RoutedEventHandler(BtRequirementApply_Click);

			RequirementDisplayPanel(1);
		}

		private void UserControl_Loaded(object sender, RoutedEventArgs e)
		{
			LvRequirementsRefresh();
		}
		protected virtual void MainOpacity(object e)
		{
			if (e != null)
			{
				if (e is double environment)
					EhOpacity(this, e);
			}
		}

		#region Requirements
		private void LvRequirementsRefresh()
		{
			LvRequirementsRefresh(Guid.Empty);
		}
		private void LvRequirementsRefresh(Guid configurationId)
		{
			this.Cursor = Cursors.Wait;
			var settings = Settings.GetInstance();

			if (_customer != null)
			{

				var requirementGetByCustomerApi = new RequirementGetByCustomerApi();
				var requirementGetByCustomerRQ = new RequirementGetByCustomerRQ { Customer = _customer != null ? _customer.MovexId : 0 };
				var requirementGetByCustomerRS = requirementGetByCustomerApi.Post(requirementGetByCustomerRQ);
				if (requirementGetByCustomerRS.Status == "Ok" && requirementGetByCustomerRS.Response.Status == ResponseStatus.Success)
				{
					var items = new List<RequirementItem>();
					foreach (var item in requirementGetByCustomerRS.Response.Requirements)
					{
						items.Add(new RequirementItem
						{
							ConfigurationId = item.ConfigurationId,
							Item = !string.IsNullOrEmpty(item.Item.Articulo) ? $"{item.Item.Articulo } - {item.Item.Nombre}" : "Todos los artículos",
							Transport = item.Transport,
							Order = item.Order,
							Extension = item.Extension.Name
						});
					}
					LvRequirements.ItemsSource = items;
				}
				else
				{
					MainOpacity(0.5d);
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
					MainOpacity(1d);
				}

				if (configurationId != Guid.Empty)
				{
					foreach (var item in LvRequirements.Items)
					{
						if (((RequirementItem)item).ConfigurationId == configurationId)
						{
							LvRequirements.SelectedItem = item;
							break;
						}
					}
				}
			}
			else
				LvRequirements.ItemsSource = null;
			LvRequirements_SelectionChanged(LvRequirements, null);

			this.Cursor = Cursors.Arrow;
		}
		private void LvRequirements_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (LvRequirements.SelectedItems.Count > 0)
				BtRequirementEdit.IsEnabled = true;
			else
				BtRequirementEdit.IsEnabled = false;
		}
		private void LvRequirements_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			BtRequirementEdit_Click(BtRequirementEdit, new RoutedEventArgs());
		}

		private void BtRequirementEdit_Click(object sender, RoutedEventArgs e)
		{
			_isRequirementChanged = false;
			if (LvRequirements.SelectedItems.Count > 0)
			{
				this.Cursor = Cursors.Wait;
				var settings = Settings.GetInstance();
				var requirementGetByCustomerConfigurationIdApi = new RequirementGetByCustomerConfigurationIdApi();
				var requirementGetByCustomerConfigurationIdRQ = new RequirementGetByCustomerConfigurationIdRQ { Customer = _customer.MovexId, ConfigurationId = ((RequirementItem)LvRequirements.SelectedItem).ConfigurationId };
				var requirementGetByCustomerConfigurationIdRS = requirementGetByCustomerConfigurationIdApi.Post(requirementGetByCustomerConfigurationIdRQ);
				if (requirementGetByCustomerConfigurationIdRS.Status == "Ok" && requirementGetByCustomerConfigurationIdRS.Response.Status == ResponseStatus.Success)
				{
					//_requirement = requirementGetByCustomerConfigurationIdRS.Response.Requirement;
					RequirementLoad();
					RequirementDisplayPanel(2);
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
		private void BtRequirementRefresh_Click(object sender, RoutedEventArgs e)
		{
			if (LvRequirements.SelectedItems.Count > 0)
				LvRequirementsRefresh(((RequirementItem)LvRequirements.SelectedItem).ConfigurationId);
			else
				LvRequirementsRefresh();
		}
		private void BtRequirementCustomer_Click(object sender, RoutedEventArgs e)
		{
			var customer = Customers.ShowWindow();
			if (customer != null)
			{
				if (customer.MovexId == 0)
				{
					_customer = null;
					LbRequirementCustomer.Content = "Todos los clientes";
				}
				else
				{
					_customer = customer;
					LbRequirementCustomer.Content = $"{_customer.MovexId} - {_customer.Name}";
				}
				LvRequirementsRefresh();
			}
		}

		private void BtRequirementOk_Click(object sender, RoutedEventArgs e)
		{
			if (RequirementCheck())
			{
				RequirementSave();
				RequirementDisplayPanel(1);
			}
		}
		private void BtRequirementCancel_Click(object sender, RoutedEventArgs e)
		{
			RequirementDisplayPanel(1);
		}
		private void BtRequirementApply_Click(object sender, RoutedEventArgs e)
		{
			if (RequirementCheck())
			{
				RequirementSave();
				Buttons.ApplyEnabled.SetValue(RequirementPanel1, false);
			}
		}

		private bool RequirementCheck()
		{
			//if (CbRequirementExtension.SelectedIndex < 0)
			//{
			//	TbRequirement.IsSelected = true;
			//	MainOpacity(0.5d);
			//	Message.ShowWindow("Debe de seleccionar una extensión.", Message.MessageType.Ok);
			//	MainOpacity(1d);
			//	CbRequirementExtension.Focus();
			//	return false;
			//}

			return true;
		}
		private void RequirementLoad()
		{
			var settings = Settings.GetInstance();
			//CbRequirementTransport.Text = _requirement.Transport;
			//TbRequirementOrder.Text = _requirement.Order;
			//CbRequirementExtension.SelectedValue = _requirement.Extension.ExtensionId;
		}
		private void RequirementRestore()
		{
			//_requirement.Item = new Item { Articulo = TbRequirementItem.Text };
			//_requirement.Transport = CbRequirementTransport.Text;
			//_requirement.Order = TbRequirementOrder.Text;
			//_requirement.Extension = new Extension { ExtensionId = (Guid)CbRequirementExtension.SelectedValue };
		}
		private void RequirementSave()
		{
			this.Cursor = Cursors.Wait;

			RequirementRestore();

			var settings = Settings.GetInstance();
			//var requirementUpdApi = new RequirementUpdApi();
			//var requirementUpdRQ = new RequirementUpdRQ
			//{
			//	RequirementId = _requirement.RequirementId,
			//	Customer = _requirement.Customer,
			//	Item = !string.IsNullOrEmpty(_requirement.Item.Articulo) ? _requirement.Item.Articulo : null,
			//	Transport = _requirement.Transport,
			//	ExtensionId = _requirement.Extension.ExtensionId
			//};
			//var requirementUpdRS = requirementUpdApi.Post(requirementUpdRQ);
			//if (requirementUpdRS.Status != "Ok" || requirementUpdRS.Response.Status != ResponseStatus.Success)
			//{
			//	MainOpacity(0.5d);
			//	Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
			//	MainOpacity(1d);
			//}

			//_isRequirementNew = false;
			//_isRequirementChanged = true;
			this.Cursor = Cursors.Arrow;
		}

		private void RequirementDisplayPanel(int panel)
		{
			switch (panel)
			{
				case 1:
					Buttons.OkClick.DeRegisterHandler(ehRequirementOk);
					Buttons.CancelClick.DeRegisterHandler(ehRequirementCancel);
					Buttons.ApplyClick.DeRegisterHandler(ehRequirementApply);
					Buttons.ApplyEnabled.DeRegisterObject(RequirementPanel1);
					//if (_isRequirementChanged)
					//	LvRequirementsRefresh(_requirement.RequirementId);
					RequirementPanel1.Visibility = Visibility.Visible;
					RequirementPanel2.Visibility = Visibility.Collapsed;
					TbRequirement.IsSelected = true;
					break;
				case 2:
					Buttons.OkClick.RegisterHandler(ehRequirementOk);
					Buttons.CancelClick.RegisterHandler(ehRequirementCancel);
					Buttons.ApplyClick.RegisterHandler(ehRequirementApply);
					Buttons.ApplyEnabled.RegisterObject(RequirementPanel1);
					Buttons.ApplyEnabled.SetValue(RequirementPanel1, false);
					RequirementPanel1.Visibility = Visibility.Collapsed;
					RequirementPanel2.Visibility = Visibility.Visible;
					break;
			}
		}

		private void RequirementPanel2_KeyDown(object sender, KeyEventArgs e)
		{
			switch (e.Key)
			{
				case Key.Enter:
					BtRequirementOk_Click(Buttons, null);
					break;
				case Key.Escape:
					BtRequirementCancel_Click(Buttons, null);
					break;
			}
		}
		private void RequirementPanel2_TextChanged(object sender, TextChangedEventArgs e)
		{
			Buttons.ApplyEnabled.SetValue(RequirementPanel1, true);
		}
		private void RequirementPanel2_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			Buttons.ApplyEnabled.SetValue(RequirementPanel1, true);
		}

		protected class RequirementItem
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
