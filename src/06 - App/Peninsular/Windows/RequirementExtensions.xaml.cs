using Agsw.Peninsular.Models.Enums;
using Agsw.Peninsular.Models.Requirements;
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
using System.Windows.Shapes;

namespace Peninsular.Windows
{
	/// <summary>
	/// Lógica de interacción para RequirementExtensions.xaml
	/// </summary>
	public partial class RequirementExtensions : Window
	{
		private RequirementsExtensionType _type;
		private string _result;

		public RequirementExtensions(string extension, RequirementsExtensionType type, List<ListValue> values)
		{
			InitializeComponent();
			this.Owner = App.Current.MainWindow;
			_type = type;

			PanelList.Visibility = Visibility.Collapsed;
			PanelString.Visibility = Visibility.Collapsed;
			PanelInteger.Visibility = Visibility.Collapsed;
			PanelIntegerRange.Visibility = Visibility.Collapsed;
			PanelDecimal.Visibility = Visibility.Collapsed;

			switch (type)
			{
				case RequirementsExtensionType.List:
					CbConfigurationList.ItemsSource = values;
					PanelList.Visibility = Visibility.Visible;
					break;
				case RequirementsExtensionType.String:
					PanelString.Visibility = Visibility.Visible;
					break;
				case RequirementsExtensionType.Integer:
					PanelInteger.Visibility = Visibility.Visible;
					break;
				case RequirementsExtensionType.IntegerRange:
					PanelIntegerRange.Visibility = Visibility.Visible;
					break;
				case RequirementsExtensionType.Decimal:
					PanelDecimal.Visibility = Visibility.Visible;
					break;
			}
		}

		private void BtOk_Click(object sender, RoutedEventArgs e)
		{
			switch (_type)
			{
				case RequirementsExtensionType.List:
					if (CbConfigurationList.SelectedIndex < 0)
					{
						Message.ShowWindow("Debe de seleccionar un valor de la lista.", Message.MessageType.Ok);
						CbConfigurationList.Focus();
						return;
					}
					_result = CbConfigurationList.SelectedValue.ToString();
					break;
				case RequirementsExtensionType.String:
					if (string.IsNullOrEmpty(TbConfigurationString.Text))
					{
						Message.ShowWindow("El campo valor es obligatorio.", Message.MessageType.Ok);
						TbConfigurationString.Focus();
						return;
					}
					_result = TbConfigurationString.Text;
					break;
				case RequirementsExtensionType.Integer:
					_result = TbConfigurationInteger.TextBoxValue.ToString();
					break;
				case RequirementsExtensionType.IntegerRange:
					_result = TbConfigurationMin.TextBoxValue.ToString();
					_result += "|" + TbConfigurationMax.TextBoxValue.ToString();
					break;
				case RequirementsExtensionType.Decimal:
					_result = TbConfigurationDecimal.TextBoxValue.ToString();
					break;
			}
			this.Close();
		}
		private void BtCancel_Click(object sender, RoutedEventArgs e)
		{
			_result = null;
			this.Close();
		}

		private void Configuration_KeyDown(object sender, KeyEventArgs e)
		{
			switch (e.Key)
			{
				case Key.Enter:
					BtOk_Click(BtOk, new RoutedEventArgs());
					break;
				case Key.Escape:
					BtCancel_Click(BtCancel, new RoutedEventArgs());
					break;
			}
		}

		public static string ShowWindow(string extension, RequirementsExtensionType type, List<ListValue> values)
		{
			var window = new RequirementExtensions(extension, type, values);
			window.ShowDialog();
			return window._result;
		}
	}
}
