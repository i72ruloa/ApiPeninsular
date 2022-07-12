using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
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
		private RequirementGetByCustomerConfigurationIdRS _requirement = null;

		private readonly RoutedEventHandler ehRequirementOk;
		private readonly RoutedEventHandler ehRequirementCancel;
		private readonly RoutedEventHandler ehRequirementApply;

		public Requirements()
		{
			InitializeComponent();

			ehRequirementOk = new RoutedEventHandler(BtRequirementOk_Click);
			ehRequirementCancel = new RoutedEventHandler(BtRequirementCancel_Click);
			ehRequirementApply = new RoutedEventHandler(BtRequirementApply_Click);

			_customer = new Customer { MovexId = 0 };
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
						var values = string.Empty;

						foreach (var val in item.Values)
						{
							string value1;
							string value2;

							if (string.IsNullOrEmpty(values))
							{
								switch (item.Extension.Type)
								{
									case RequirementsExtensionType.List:
										var listValue = item.ListValues.FirstOrDefault(i => i.ValueId == new Guid(val.Value1));
										if (listValue != null)
											values = listValue.Reference;
										break;
									case RequirementsExtensionType.String:
									case RequirementsExtensionType.Integer:
									case RequirementsExtensionType.Decimal:
										values = FormatValue(item.Extension.Type, item.Extension.DecimalPlaces, val.Value1);
										break;
									case RequirementsExtensionType.IntegerRange:
									case RequirementsExtensionType.DecimalRange:
										value1 = FormatValue(item.Extension.Type, item.Extension.DecimalPlaces, val.Value1);
										value2 = FormatValue(item.Extension.Type, item.Extension.DecimalPlaces, val.Value2);
										values = value1 + " - " + value2;
										break;
								}
							}
							else
							{
								switch (item.Extension.Type)
								{
									case RequirementsExtensionType.List:
										var listValue = item.ListValues.FirstOrDefault(i => i.ValueId == new Guid(val.Value1));
										if (listValue != null)
											values += ", " + listValue.Reference;
										break;
									case RequirementsExtensionType.String:
									case RequirementsExtensionType.Integer:
									case RequirementsExtensionType.Decimal:
										values += ", " + FormatValue(item.Extension.Type, item.Extension.DecimalPlaces, val.Value1);
										break;
									case RequirementsExtensionType.IntegerRange:
										value1 = FormatValue(item.Extension.Type, item.Extension.DecimalPlaces, val.Value1);
										value2 = FormatValue(item.Extension.Type, item.Extension.DecimalPlaces, val.Value2);
										values += ", " + value1 + "-" + value2;
										break;
								}

							}
						}


						items.Add(new RequirementItem
						{
							ConfigurationId = item.ConfigurationId,
							Item = !string.IsNullOrEmpty(item.Item.Articulo) ? $"{item.Item.Articulo} - {item.Item.Nombre}" : "Todos los artículos",
							Transport = item.Transport,
							Order = item.Order,
							Extension = item.Extension.Name,
							Values = values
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
			if (LvRequirements.SelectedItems.Count > 0)
			{
				this.Cursor = Cursors.Wait;
				var settings = Settings.GetInstance();
				var requirementGetByCustomerConfigurationIdApi = new RequirementGetByCustomerConfigurationIdApi();
				var requirementGetByCustomerConfigurationIdRQ = new RequirementGetByCustomerConfigurationIdRQ { Customer = _customer.MovexId, ConfigurationId = ((RequirementItem)LvRequirements.SelectedItem).ConfigurationId };
				var requirementGetByCustomerConfigurationIdRS = requirementGetByCustomerConfigurationIdApi.Post(requirementGetByCustomerConfigurationIdRQ);
				if (requirementGetByCustomerConfigurationIdRS.Status == "Ok" && requirementGetByCustomerConfigurationIdRS.Response.Status == ResponseStatus.Success)
				{
					_requirement = requirementGetByCustomerConfigurationIdRS.Response;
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
			MainOpacity(0.5d);
			var customer = Customers.ShowWindow(true);
			MainOpacity(1d);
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
			if (_requirement.Extension.Selection == RequirementsExtensionSelection.Single)
			{
				switch (_requirement.Extension.Type)
				{
					case RequirementsExtensionType.List:
						if (CbConfigurationList.SelectedIndex < 0)
						{
							TbRequirement.IsSelected = true;
							MainOpacity(0.5d);
							Message.ShowWindow("Debe de seleccionar un valor de la lista.", Message.MessageType.Ok);
							MainOpacity(1d);
							CbConfigurationList.Focus();
							return false;
						}
						break;
					case RequirementsExtensionType.String:
						if (string.IsNullOrEmpty(TbConfigurationString.Text))
						{
							TbRequirement.IsSelected = true;
							MainOpacity(0.5d);
							Message.ShowWindow("El campo valor es obligatorio.", Message.MessageType.Ok);
							MainOpacity(1d);
							TbConfigurationString.Focus();
							return false;
						}
						break;
					case RequirementsExtensionType.Integer:
						if (TbConfigurationInteger.TextBoxValue < _requirement.Extension.IntegerFromMin ||
							TbConfigurationInteger.TextBoxValue > _requirement.Extension.IntegerFromMax)
						{
							TbRequirement.IsSelected = true;
							MainOpacity(0.5d);
							Message.ShowWindow($"En valor no está en el rango >= {_requirement.Extension.IntegerFromMin} y <= {_requirement.Extension.IntegerFromMax}.", Message.MessageType.Ok);
							MainOpacity(1d);
							TbConfigurationString.Focus();
							return false;
						}
						break;
					case RequirementsExtensionType.IntegerRange:
						if (TbConfigurationIntegerFrom.TextBoxValue < _requirement.Extension.IntegerFromMin ||
							TbConfigurationIntegerFrom.TextBoxValue > _requirement.Extension.IntegerFromMax)
						{
							TbRequirement.IsSelected = true;
							MainOpacity(0.5d);
							Message.ShowWindow($"En valor desde no está en el rango >= {_requirement.Extension.IntegerFromMin} y <= {_requirement.Extension.IntegerFromMax}.", Message.MessageType.Ok);
							MainOpacity(1d);
							TbConfigurationString.Focus();
							return false;
						}
						if (TbConfigurationIntegerTo.TextBoxValue < _requirement.Extension.IntegerToMin ||
							TbConfigurationIntegerTo.TextBoxValue > _requirement.Extension.IntegerToMax)
						{
							TbRequirement.IsSelected = true;
							MainOpacity(0.5d);
							Message.ShowWindow($"En valor hasta no está en el rango >= {_requirement.Extension.IntegerToMin} y <= {_requirement.Extension.IntegerToMax}.", Message.MessageType.Ok);
							MainOpacity(1d);
							TbConfigurationString.Focus();
							return false;
						}
						if (TbConfigurationIntegerFrom.TextBoxValue > TbConfigurationIntegerTo.TextBoxValue)
						{
							TbRequirement.IsSelected = true;
							MainOpacity(0.5d);
							Message.ShowWindow("En valor desde no puede ser superior al valor hasta.", Message.MessageType.Ok);
							MainOpacity(1d);
							TbConfigurationString.Focus();
							return false;
						}
						break;
					case RequirementsExtensionType.Decimal:
						if (TbConfigurationDecimal.TextBoxValue < _requirement.Extension.DecimalFromMin ||
							TbConfigurationDecimal.TextBoxValue > _requirement.Extension.DecimalFromMax)
						{
							TbRequirement.IsSelected = true;
							MainOpacity(0.5d);
							Message.ShowWindow($"En valor no está en el rango >= {Math.Round(_requirement.Extension.DecimalFromMin, _requirement.Extension.DecimalPlaces)} y <= {Math.Round(_requirement.Extension.DecimalFromMax, _requirement.Extension.DecimalPlaces)}.", Message.MessageType.Ok);
							MainOpacity(1d);
							TbConfigurationString.Focus();
							return false;
						}
						break;
					case RequirementsExtensionType.DecimalRange:
						if (TbConfigurationDecimalFrom.TextBoxValue < _requirement.Extension.DecimalFromMin ||
							TbConfigurationDecimalFrom.TextBoxValue > _requirement.Extension.DecimalFromMax)
						{
							TbRequirement.IsSelected = true;
							MainOpacity(0.5d);
							Message.ShowWindow($"En valor desde no está en el rango >= {_requirement.Extension.DecimalFromMin} y <= {_requirement.Extension.DecimalFromMax}.", Message.MessageType.Ok);
							MainOpacity(1d);
							TbConfigurationString.Focus();
							return false;
						}
						if (TbConfigurationDecimalTo.TextBoxValue < _requirement.Extension.DecimalToMin ||
							TbConfigurationDecimalTo.TextBoxValue > _requirement.Extension.DecimalToMax)
						{
							TbRequirement.IsSelected = true;
							MainOpacity(0.5d);
							Message.ShowWindow($"En valor hasta no está en el rango >= {_requirement.Extension.DecimalToMin} y <= {_requirement.Extension.DecimalToMax}.", Message.MessageType.Ok);
							MainOpacity(1d);
							TbConfigurationString.Focus();
							return false;
						}
						if (TbConfigurationDecimalFrom.TextBoxValue > TbConfigurationDecimalTo.TextBoxValue)
						{
							TbRequirement.IsSelected = true;
							MainOpacity(0.5d);
							Message.ShowWindow("En valor desde no puede ser superior al valor hasta.", Message.MessageType.Ok);
							MainOpacity(1d);
							TbConfigurationString.Focus();
							return false;
						}
						break;
				}
			}
			return true;
		}
		private void RequirementLoad()
		{
			var requirementItem = (RequirementItem)LvRequirements.SelectedItem;
			if (_customer.MovexId != 0)
				LbConfigurationCustomer.Content = $"{_customer.MovexId} - {_customer.Name}";
			else
				LbConfigurationCustomer.Content = "Todos los clientes";
			LbConfigurationItem.Content = requirementItem.Item;
			LbConfigurationTransport.Content = requirementItem.Transport;
			LbConfigurationOrder.Content = requirementItem.Order;
			LbConfigurationExtension.Content = requirementItem.Extension;

			PanelList.Visibility = Visibility.Collapsed;
			PanelString.Visibility = Visibility.Collapsed;
			PanelInteger.Visibility = Visibility.Collapsed;
			PanelIntegerRange.Visibility = Visibility.Collapsed;
			PanelDecimalRange.Visibility = Visibility.Collapsed;
			PanelMultiple.Visibility = Visibility.Collapsed;
			PanelMultiple.Visibility = Visibility.Collapsed;

			switch (_requirement.Extension.Selection)
			{
				case RequirementsExtensionSelection.Single:
					switch (_requirement.Extension.Type)
					{
						case RequirementsExtensionType.List:
							CbConfigurationList.ItemsSource = _requirement.ListValues;
							if (_requirement.Values.Count > 0)
								CbConfigurationList.SelectedValue = new Guid(_requirement.Values[0].Value1);
							PanelList.Visibility = Visibility.Visible;
							break;
						case RequirementsExtensionType.String:
							if (_requirement.Values.Count > 0)
								TbConfigurationString.Text = _requirement.Values[0].Value1;
							else
								TbConfigurationString.Text = _requirement.Extension.DefaultValue1;
							PanelString.Visibility = Visibility.Visible;
							break;
						case RequirementsExtensionType.Integer:
							if (_requirement.Values.Count > 0)
								TbConfigurationInteger.TextBoxValue = Convert.ToInt32(_requirement.Values[0].Value1);
							else
								TbConfigurationInteger.TextBoxValue = Convert.ToInt32(_requirement.Extension.DefaultValue1);
							PanelInteger.Visibility = Visibility.Visible;
							break;
						case RequirementsExtensionType.IntegerRange:
							if (_requirement.Values.Count > 0)
							{
								TbConfigurationIntegerFrom.TextBoxValue = Convert.ToInt32(_requirement.Values[0].Value1);
								TbConfigurationIntegerTo.TextBoxValue = Convert.ToInt32(_requirement.Values[0].Value2);
							}
							else
							{
								TbConfigurationIntegerFrom.TextBoxValue = Convert.ToInt32(_requirement.Extension.DefaultValue1);
								TbConfigurationIntegerTo.TextBoxValue = Convert.ToInt32(_requirement.Extension.DefaultValue2);
							}
							PanelIntegerRange.Visibility = Visibility.Visible;
							break;
						case RequirementsExtensionType.Decimal:
							TbConfigurationDecimal.TextBoxDecimalPlace = _requirement.Extension.DecimalPlaces;
							if (_requirement.Values.Count > 0)
								TbConfigurationDecimal.TextBoxValue = Convert.ToDecimal(_requirement.Values[0].Value1);
							else
								TbConfigurationDecimal.TextBoxValue = Convert.ToDecimal(_requirement.Extension.DefaultValue1);
							PanelDecimal.Visibility = Visibility.Visible;
							break;
						case RequirementsExtensionType.DecimalRange:
							TbConfigurationDecimalFrom.TextBoxDecimalPlace = _requirement.Extension.DecimalPlaces;
							TbConfigurationDecimalTo.TextBoxDecimalPlace = _requirement.Extension.DecimalPlaces;
							if (_requirement.Values.Count > 0)
							{
								TbConfigurationDecimalFrom.TextBoxValue = Convert.ToDecimal(_requirement.Values[0].Value1);
								TbConfigurationDecimalTo.TextBoxValue = Convert.ToDecimal(_requirement.Values[0].Value2);
							}
							else
							{
								TbConfigurationDecimalFrom.TextBoxValue = Convert.ToDecimal(_requirement.Extension.DefaultValue1);
								TbConfigurationDecimalTo.TextBoxValue = Convert.ToDecimal(_requirement.Extension.DefaultValue2);
							}
							PanelDecimalRange.Visibility = Visibility.Visible;
							break;
					}
					break;
				case RequirementsExtensionSelection.Multiple:
					LvConfigurationsRefresh();
					PanelMultiple.Visibility = Visibility.Visible;
					break;
			}
		}
		private void RequirementRestore()
		{
			if (_requirement.Extension.Selection == RequirementsExtensionSelection.Single)
			{
				_requirement.Values.Clear();

				switch (_requirement.Extension.Type)
				{
					case RequirementsExtensionType.List:
						_requirement.Values.Add(new RequirementValue
						{
							Index = 0,
							Value1 = CbConfigurationList.SelectedValue.ToString()
						});
						break;
					case RequirementsExtensionType.String:
						_requirement.Values.Add(new RequirementValue
						{
							Index = 0,
							Value1 = TbConfigurationString.Text
						});
						break;
					case RequirementsExtensionType.Integer:
						_requirement.Values.Add(new RequirementValue
						{
							Index = 0,
							Value1 = TbConfigurationInteger.TextBoxValue.ToString()
						});
						break;
					case RequirementsExtensionType.IntegerRange:
						_requirement.Values.Add(new RequirementValue
						{
							Index = 0,
							Value1 = TbConfigurationIntegerFrom.TextBoxValue.ToString(),
							Value2 = TbConfigurationIntegerTo.TextBoxValue.ToString()
						});
						break;
					case RequirementsExtensionType.Decimal:
						_requirement.Values.Add(new RequirementValue
						{
							Index = 0,
							Value1 = TbConfigurationDecimal.TextBoxValue.ToString()
						});
						break;
					case RequirementsExtensionType.DecimalRange:
						_requirement.Values.Add(new RequirementValue
						{
							Index = 0,
							Value1 = TbConfigurationDecimalFrom.TextBoxValue.ToString(),
							Value2 = TbConfigurationDecimalTo.TextBoxValue.ToString()
						});
						break;
				}
			}
		}
		private void RequirementSave()
		{
			this.Cursor = Cursors.Wait;

			RequirementRestore();

			var settings = Settings.GetInstance();
			var requirementUpdApi = new RequirementUpdApi();
			var requirementUpdRQ = new RequirementUpdRQ
			{
				Customer = _customer.MovexId,
				ConfigurationId = ((RequirementItem)LvRequirements.SelectedItem).ConfigurationId,
				Values = _requirement.Values
			};
			var requirementUpdRS = requirementUpdApi.Post(requirementUpdRQ);
			if (requirementUpdRS.Status != "Ok" || requirementUpdRS.Response.Status != ResponseStatus.Success)
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}
			else
				LvRequirementsRefresh(((RequirementItem)LvRequirements.SelectedItem).ConfigurationId);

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


		private void LvConfigurationsRefresh()
		{
			this.Cursor = Cursors.Wait;

			LvConfigurations.ItemsSource = null;
			if (_requirement.Values != null && _requirement.Values.Count > 0)
			{
				var items = new List<ValueItem>();
				foreach (var item in _requirement.Values)
				{
					var value1 = string.Empty;
					var value2 = string.Empty;

					switch (_requirement.Extension.Type)
					{
						case RequirementsExtensionType.List:
							var listValue = _requirement.ListValues.FirstOrDefault(i => i.ValueId == new Guid(item.Value1));
							if (listValue != null)
								value1 = listValue.Reference;
							break;
						case RequirementsExtensionType.String:
						case RequirementsExtensionType.Integer:
						case RequirementsExtensionType.Decimal:
							value1 = FormatValue(_requirement.Extension.Type, _requirement.Extension.DecimalPlaces, item.Value1);
							break;
						case RequirementsExtensionType.IntegerRange:
							value1 = FormatValue(_requirement.Extension.Type, _requirement.Extension.DecimalPlaces, item.Value1);
							value2 = FormatValue(_requirement.Extension.Type, _requirement.Extension.DecimalPlaces, item.Value2);
							break;
					}

					items.Add(new ValueItem
					{
						Index = item.Index,
						Value1 = value1,
						Value2 = value2
					});
				}
				LvConfigurations.ItemsSource = items;
			}

			LvConfigurations_SelectionChanged(LvConfigurations, null);
			this.Cursor = Cursors.Arrow;
		}
		private void LvConfigurations_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (LvConfigurations.SelectedItems.Count > 0)
				BtConfigurationDelete.IsEnabled = true;
			else
				BtConfigurationDelete.IsEnabled = false;
		}
		private void BtConfigurationAdd_Click(object sender, RoutedEventArgs e)
		{
			MainOpacity(0.5d);
			var result = RequirementExtensions.ShowWindow("Test", _requirement.Extension.Type, _requirement.ListValues);
			MainOpacity(1d);

			if (result != null)
			{
				var index = 0;
				if (_requirement.Values.Count > 0)
				{
					index = _requirement.Values.Max(i => i.Index);
					index++;
				}
				_requirement.Values.Add(new RequirementValue
				{
					Index = index,
					Value1 = result,
				});
				LvConfigurationsRefresh();
			}
			Buttons.ApplyEnabled.SetValue(RequirementPanel1, true);
		}
		private void BtConfigurationDelete_Click(object sender, RoutedEventArgs e)
		{
			var valueItem = (ValueItem)LvConfigurations.SelectedItem;
			var value = _requirement.Values.FirstOrDefault(i => i.Index == valueItem.Index);
			if (value != null)
				_requirement.Values.Remove(value);
			LvConfigurationsRefresh();
			Buttons.ApplyEnabled.SetValue(RequirementPanel1, true);
		}

		private string FormatValue(RequirementsExtensionType type, int decimalPlaces, string value)
		{
			switch (type)
			{
				case RequirementsExtensionType.String:
					return value;
				case RequirementsExtensionType.Integer:
					return Convert.ToInt32(value).ToString("###,###,##0");
				case RequirementsExtensionType.IntegerRange:
					return Convert.ToInt32(value).ToString("###,###,##0");
				case RequirementsExtensionType.Decimal:
				case RequirementsExtensionType.DecimalRange:
					switch (decimalPlaces)
					{
						case 0:
							return Convert.ToDecimal(value).ToString("###,###,##0");
						case 1:
							return Convert.ToDecimal(value).ToString("###,###,##0.0");
						case 2:
							return Convert.ToDecimal(value).ToString("###,###,##0.00");
						case 3:
							return Convert.ToDecimal(value).ToString("###,###,##0.000");
						case 4:
							return Convert.ToDecimal(value).ToString("###,###,##0.0000");
						case 5:
							return Convert.ToDecimal(value).ToString("###,###,##0.00000");
						case 6:
							return Convert.ToDecimal(value).ToString("###,###,##0.000000");
					}
					return value;
			}
			return value;
		}
		protected class RequirementItem
		{
			public Guid ConfigurationId { get; set; }
			public string Item { get; set; }
			public string Transport { get; set; }
			public string Order { get; set; }
			public string Extension { get; set; }
			public string Values { get; set; }
		}
		protected class ValueItem
		{
			public int Index { get; set; }
			public string Value1 { get; set; }
			public string Value2 { get; set; }
		}
		#endregion
	}
}
