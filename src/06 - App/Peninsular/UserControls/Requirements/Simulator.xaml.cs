using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Agsw.Peninsular.Models.Enums;
using Agsw.Peninsular.Models.Requirements;
using Peninsular.Api.Client.Api.Requirements;
using Peninsular.Windows;

namespace Peninsular.UserControls.Requirements
{
	/// <summary>
	/// Lógica de interacción para Simulator.xaml
	/// </summary>
	public partial class Simulator : UserControl
	{
		public delegate void EventHandler(Object sender, object e);
		public event EventHandler EhOpacity;

		private List<Customer> _customers;
		private List<Item> _items;

		public Simulator()
		{
			InitializeComponent();

			CbSimulatorTransport.Items.Clear();
			CbSimulatorTransport.Items.Add("Transporte normal");
			CbSimulatorTransport.Items.Add("Transporte basculante");
			CbSimulatorTransport.Items.Add("Contenedor 20 piés");
			CbSimulatorTransport.Items.Add("Contenedor open top");

			LbSimulatorCustomer.Content = "Seleccionar cliente";
			LbSimulatorItem.Content = "Seleccionar artículo";
			CbSimulatorTransport.SelectedIndex = 0;

			var customerGetAllApi = new CustomerGetAllApi();
			var customerGetAllRQ = new CustomerGetAllRQ { };
			var customerGetAllRS = customerGetAllApi.Post(customerGetAllRQ);
			if (customerGetAllRS.Status == "Ok" && customerGetAllRS.Response.Status == ResponseStatus.Success)
				_customers = customerGetAllRS.Response.Customers;
			else
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);

			var itemGetAllApi = new ItemGetAllApi();
			var itemGetAllRQ = new ItemGetAllRQ { };
			var itemGetAllRS = itemGetAllApi.Post(itemGetAllRQ);
			if (itemGetAllRS.Status == "Ok" && itemGetAllRS.Response.Status == ResponseStatus.Success)
				_items = itemGetAllRS.Response.Items;
			else
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
		}

		protected virtual void MainOpacity(object e)
		{
			if (e != null)
			{
				if (e is double environment)
					EhOpacity(this, e);
			}
		}

		private void BtSimulatorCustomer_Click(object sender, RoutedEventArgs e)
		{
			var customer = Customers.ShowWindow(false);
			if (customer != null)
			{
				TbSimulatorCustomer.Text = customer.MovexId.ToString();
				LbSimulatorCustomer.Content = customer.Name;
			}
		}
		private void BtSimulatorItem_Click(object sender, RoutedEventArgs e)
		{
			var item = Windows.Items.ShowWindow();
			if (item != null)
			{
				TbSimulatorItem.Text = item.Articulo;
				LbSimulatorItem.Content = item.Nombre;
			}
		}

		private void TbSimulatorCustomer_LostFocus(object sender, RoutedEventArgs e)
		{

			if (!string.IsNullOrEmpty(TbSimulatorCustomer.Text))
			{
				TbSimulatorCustomer.Text = TbSimulatorCustomer.Text.Trim().ToUpper();

				var item = _customers.FirstOrDefault(i => i.MovexId.ToString() == TbSimulatorCustomer.Text);
				if (item != null)
					LbSimulatorCustomer.Content = item.Name;
				else
				{
					MainOpacity(0.5d);
					Message.ShowWindow($"El cliente {TbSimulatorCustomer.Text} no existe.", Message.MessageType.Ok);
					MainOpacity(1d);
					TbSimulatorCustomer.Text = string.Empty;
					LbSimulatorCustomer.Content = "Seleccionar cliente";
					TbSimulatorCustomer.Focus();
				}
			}
			else
				LbSimulatorCustomer.Content = "Seleccionar cliente";

		}
		private void TbSimulatorItem_LostFocus(object sender, RoutedEventArgs e)
		{
			if (!string.IsNullOrWhiteSpace(TbSimulatorItem.Text))
			{
				TbSimulatorItem.Text = TbSimulatorItem.Text.Trim().ToUpper();
				var item = _items.FirstOrDefault(i => i.Articulo == TbSimulatorItem.Text);
				if (item != null)
					LbSimulatorItem.Content = item.Nombre;
				else
				{
					MainOpacity(0.5d);
					Message.ShowWindow($"El artículo {TbSimulatorItem.Text} no existe.", Message.MessageType.Ok);
					MainOpacity(1d);
					TbSimulatorItem.Text = string.Empty;
					LbSimulatorItem.Content = "Seleccionar artículo";
					TbSimulatorItem.Focus();
				}
			}
			else
				LbSimulatorItem.Content = "Seleccionar artículo";
		}

		private void BtSimulator_Click(object sender, RoutedEventArgs e)
		{
				TbSimulatorCustomer.Text = TbSimulatorCustomer.Text.Trim().ToUpper();
			if (string.IsNullOrEmpty(TbSimulatorCustomer.Text))
			{
				MainOpacity(0.5d);
				Message.ShowWindow($"Debe de seleccionar un cliente.", Message.MessageType.Ok);
				MainOpacity(1d);
				return;
			}

				TbSimulatorItem.Text = TbSimulatorItem.Text.Trim().ToUpper();
			if (string.IsNullOrWhiteSpace(TbSimulatorItem.Text))
			{
				MainOpacity(0.5d);
				Message.ShowWindow($"Debe de seleccionar un artículo.", Message.MessageType.Ok);
				MainOpacity(1d);
				return;
			}

			LvSimulators.ItemsSource = null;

			var requirementRetrieveApi = new RequirementRetrieveApi();
			var requirementRetrieveRQ = new RequirementRetrieveRQ
			{
				Customer = int.Parse(TbSimulatorCustomer.Text),
				Item = TbSimulatorItem.Text,
				Transport = CbSimulatorTransport.Text,
				Order = TbSimulatorOrder.Text
			};
			var requirementRetrieveRS = requirementRetrieveApi.Post(requirementRetrieveRQ);
			if (requirementRetrieveRS.Status == "Ok" && requirementRetrieveRS.Response.Status == ResponseStatus.Success)
			{
				var items = new List<SimulatorItem>();
				foreach (var item in requirementRetrieveRS.Response.Requirements)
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


					items.Add(new SimulatorItem
					{
						Extension = item.Extension.Name,
						Values = values
					});
				}
				LvSimulators.ItemsSource = items;
			}
			else
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}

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

		protected class SimulatorItem
		{
			public string Extension { get; set; }
			public string Values { get; set; }
		}
	}
}
