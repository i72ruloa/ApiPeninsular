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
	/// Lógica de interacción para Extensions.xaml
	/// </summary>
	public partial class Extensions : UserControl
	{
		public delegate void EventHandler(Object sender, object e);
		public event EventHandler EhOpacity;

		private Extension _extension = null;
		private bool _isExtensionNew = false;
		private bool _isExtensionChanged = false;

		private readonly RoutedEventHandler ehExtensionOk;
		private readonly RoutedEventHandler ehExtensionCancel;
		private readonly RoutedEventHandler ehExtensionApply;

		public Extensions()
		{
			InitializeComponent();

			ehExtensionOk = new RoutedEventHandler(BtExtensionOk_Click);
			ehExtensionCancel = new RoutedEventHandler(BtExtensionCancel_Click);
			ehExtensionApply = new RoutedEventHandler(BtExtensionApply_Click);

			CbExtensionSelection.Items.Clear();
			CbExtensionSelection.Items.Add("Unitaria");
			CbExtensionSelection.Items.Add("Múltiple");

			CbExtensionType.Items.Clear();
			CbExtensionType.Items.Add("Lista");
			CbExtensionType.Items.Add("Cadena de caracteres");
			CbExtensionType.Items.Add("Entero");
			CbExtensionType.Items.Add("Rango de enteros");
			CbExtensionType.Items.Add("Número decimal");
			CbExtensionType.Items.Add("Rango de números decimales");

			ExtensionDisplayPanel(1);
		}

		private void UserControl_Loaded(object sender, RoutedEventArgs e)
		{
			LvExtensionsRefresh();
		}

		protected virtual void MainOpacity(object e)
		{
			if (e != null)
			{
				if (e is double environment)
					EhOpacity(this, e);
			}
		}

		#region Extensions
		private void LvExtensionsRefresh()
		{
			LvExtensionsRefresh(Guid.Empty);
		}
		private void LvExtensionsRefresh(Guid extensionId)
		{
			this.Cursor = Cursors.Wait;
			var settings = Settings.GetInstance();
			var extensionGetAllApi = new ExtensionGetAllApi();
			var extensionGetAllRQ = new ExtensionGetAllRQ { };
			var extensionGetAllRS = extensionGetAllApi.Post(extensionGetAllRQ);
			if (extensionGetAllRS.Status == "Ok" && extensionGetAllRS.Response.Status == ResponseStatus.Success)
			{
				var items = new List<ExtensionItem>();
				foreach (var item in extensionGetAllRS.Response.Extensions)
				{
					var selection = string.Empty;
					switch (item.Selection)
					{
						case RequirementsExtensionSelection.Single:
							selection = "Unitaria";
							break;
						case RequirementsExtensionSelection.Multiple:
							selection = "Multiple";
							break;
					}
					var type = string.Empty;
					switch (item.Type)
					{
						case RequirementsExtensionType.List:
							type = "Lista";
							break;
						case RequirementsExtensionType.String:
							type = "Cadena de caracteres";
							break;
						case RequirementsExtensionType.Integer:
							type = "Entero";
							break;
						case RequirementsExtensionType.IntegerRange:
							type = "Rango de enteros";
							break;
						case RequirementsExtensionType.Decimal:
							type = "Número decimal";
							break;
						case RequirementsExtensionType.DecimalRange:
							type = "Rango de números decimales";
							break;
					}
					items.Add(new ExtensionItem
					{
						ExtensionId = item.ExtensionId,
						Name = item.Name,
						Selection = selection,
						Type = type
					});
				}
				LvExtensions.ItemsSource = items;
			}
			else
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}

			if (extensionId != Guid.Empty)
			{
				foreach (var item in LvExtensions.Items)
				{
					if (((ExtensionItem)item).ExtensionId == extensionId)
					{
						LvExtensions.SelectedItem = item;
						break;
					}
				}
			}
			LvExtensions_SelectionChanged(LvExtensions, null);
			this.Cursor = Cursors.Arrow;
		}
		private void LvExtensions_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (LvExtensions.SelectedItems.Count > 0)
			{
				BtExtensionEdit.IsEnabled = true;
				BtExtensionDelete.IsEnabled = true;
			}
			else
			{
				BtExtensionEdit.IsEnabled = false;
				BtExtensionDelete.IsEnabled = false;
			}
		}
		private void LvExtensions_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			BtExtensionEdit_Click(BtExtensionEdit, new RoutedEventArgs());
		}

		private void BtExtensionAdd_Click(object sender, RoutedEventArgs e)
		{
			_isExtensionNew = true;
			_isExtensionChanged = false;
			_extension = new Extension
			{
				ExtensionId = Guid.NewGuid(),
				Name = string.Empty,
				Selection = RequirementsExtensionSelection.Single,
				Type = RequirementsExtensionType.List,
				ListId = Guid.Empty,
				StringLenght = 10,
				IntegerFromMin = 0,
				IntegerFromMax = 0,
				IntegerToMin = 0,
				IntegerToMax = 0,
				DecimalFromMin = decimal.Zero,
				DecimalFromMax = decimal.Zero,
				DecimalToMin = decimal.Zero,
				DecimalToMax = decimal.Zero,
				DecimalPlaces = 2,
				DefaultValue1 = string.Empty,
				DefaultValue2 = string.Empty
			};
			ExtensionLoad();
			ExtensionDisplayPanel(2);
		}
		private void BtExtensionEdit_Click(object sender, RoutedEventArgs e)
		{
			_isExtensionNew = false;
			_isExtensionChanged = false;
			if (LvExtensions.SelectedItems.Count > 0)
			{
				this.Cursor = Cursors.Wait;
				var settings = Settings.GetInstance();
				var extensionGetByIdApi = new ExtensionGetByIdApi();
				var extensionGetByIdRQ = new ExtensionGetByIdRQ { ExtensionId = ((ExtensionItem)LvExtensions.SelectedItem).ExtensionId };
				var extensionGetByIdRS = extensionGetByIdApi.Post(extensionGetByIdRQ);
				if (extensionGetByIdRS.Status == "Ok" && extensionGetByIdRS.Response.Status == ResponseStatus.Success)
				{
					_extension = extensionGetByIdRS.Response.Extension;
					ExtensionLoad();
					ExtensionDisplayPanel(2);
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
		private void BtExtensionDelete_Click(object sender, RoutedEventArgs e)
		{
			MainOpacity(0.5d);
			var extension = (ExtensionItem)LvExtensions.SelectedItem;
			if (Message.ShowWindow($"¿Desea eliminar la extensión {extension.Name}?", Message.MessageType.YesNo) == Message.MessageReturn.Yes)
			{
				var settings = Settings.GetInstance();
				var extensionDelApi = new ExtensionDelApi();
				var extensionDelRQ = new ExtensionDelRQ { ExtensionId = extension.ExtensionId };
				var extensionDelRS = extensionDelApi.Post(extensionDelRQ);
				if (extensionDelRS.Status == "Ok" && extensionDelRS.Response.Status == ResponseStatus.Success)
					LvExtensionsRefresh();
				else
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
			}
			MainOpacity(1d);
		}
		private void BtExtensionRefresh_Click(object sender, RoutedEventArgs e)
		{
			if (LvExtensions.SelectedItems.Count > 0)
				LvExtensionsRefresh(((ExtensionItem)LvExtensions.SelectedItem).ExtensionId);
			else
				LvExtensionsRefresh();
		}

		private void BtExtensionOk_Click(object sender, RoutedEventArgs e)
		{
			if (ExtensionCheck())
			{
				ExtensionSave();
				ExtensionDisplayPanel(1);
			}
		}
		private void BtExtensionCancel_Click(object sender, RoutedEventArgs e)
		{
			ExtensionDisplayPanel(1);
		}
		private void BtExtensionApply_Click(object sender, RoutedEventArgs e)
		{
			if (ExtensionCheck())
			{
				ExtensionSave();
				Buttons.ApplyEnabled.SetValue(ExtensionPanel1, false);
			}
		}

		private bool ExtensionCheck()
		{
			if (string.IsNullOrEmpty(TbExtensionName.Text))
			{
				TbExtension.IsSelected = true;
				MainOpacity(0.5d);
				Message.ShowWindow("El campo descripción es obligatorio.", Message.MessageType.Ok);
				MainOpacity(1d);
				TbExtensionName.Focus();
				return false;
			}

			return true;
		}
		private void ExtensionLoad()
		{
			var settings = Settings.GetInstance();

			var listGetAllApi = new ListGetAllApi();
			var listGetAllRQ = new ListGetAllRQ { };
			var listGetAllRS = listGetAllApi.Post(listGetAllRQ);
			if (listGetAllRS.Status == "Ok" && listGetAllRS.Response.Status == ResponseStatus.Success)
				CbExtensionLists.ItemsSource = listGetAllRS.Response.Lists;
			else
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}

			TbExtensionName.Text = _extension.Name;
			CbExtensionSelection.SelectedIndex = (int)_extension.Selection;
			CbExtensionType.SelectedIndex = (int)_extension.Type;

			// List
			CbExtensionLists.SelectedValue = _extension.ListId;

			// String
			TbExtensionStringLenght.TextBoxValue = _extension.StringLenght;
			TbExtensionStringDefaultValue.Text = _extension.DefaultValue1;

			// Integer
			TbExtensionIntegerMin.TextBoxValue = _extension.IntegerFromMin;
			TbExtensionIntegerMax.TextBoxValue = _extension.IntegerFromMax;
			if (IsInteger(_extension.DefaultValue1))
				TbExtensionIntegerDefaultValue.TextBoxValue = int.Parse(_extension.DefaultValue1);
			else
				TbExtensionIntegerDefaultValue.TextBoxValue = 0;

			// Integer Range
			TbExtensionIntegerFromMin.TextBoxValue = _extension.IntegerFromMin;
			TbExtensionIntegerFromMax.TextBoxValue = _extension.IntegerFromMax;
			TbExtensionIntegerToMin.TextBoxValue = _extension.IntegerToMin;
			TbExtensionIntegerToMax.TextBoxValue = _extension.IntegerToMax;
			if (IsInteger(_extension.DefaultValue1))
				TbExtensionIntegerFromDefaultValue.TextBoxValue = int.Parse(_extension.DefaultValue1);
			else
				TbExtensionIntegerFromDefaultValue.TextBoxValue = 0;
			if (IsInteger(_extension.DefaultValue2))
				TbExtensionIntegerToDefaultValue.TextBoxValue = int.Parse(_extension.DefaultValue2);
			else
				TbExtensionIntegerToDefaultValue.TextBoxValue = 0;

			// Decimal
			TbExtensionDecimalMin.TextBoxValue = _extension.DecimalFromMin;
			TbExtensionDecimalMax.TextBoxValue = _extension.DecimalFromMax;
			TbExtensionDecimalPlaces.TextBoxValue = _extension.DecimalPlaces;
			if (IsDecimal(_extension.DefaultValue1))
				TbExtensionDecimalDefaultValue.TextBoxValue = decimal.Parse(_extension.DefaultValue1);
			else
				TbExtensionDecimalDefaultValue.TextBoxValue = 0;
			TbExtensionDecimalPlaces_LostFocus(TbExtensionDecimalPlaces, new RoutedEventArgs());


			// Decimal Range
			TbExtensionDecimalFromMin.TextBoxValue = _extension.DecimalFromMin;
			TbExtensionDecimalFromMax.TextBoxValue = _extension.DecimalFromMax;
			TbExtensionDecimalToMin.TextBoxValue = _extension.DecimalToMin;
			TbExtensionDecimalToMax.TextBoxValue = _extension.DecimalToMax;
			TbExtensionDecimalRangePlaces.TextBoxValue = _extension.DecimalPlaces;
			if (IsDecimal(_extension.DefaultValue1))
				TbExtensionDecimalFromDefaultValue.TextBoxValue = decimal.Parse(_extension.DefaultValue1);
			else
				TbExtensionDecimalFromDefaultValue.TextBoxValue = 0;
			if (IsDecimal(_extension.DefaultValue2))
				TbExtensionDecimalToDefaultValue.TextBoxValue = decimal.Parse(_extension.DefaultValue2);
			else
				TbExtensionDecimalToDefaultValue.TextBoxValue = 0;
			TbExtensionDecimalRangePlaces_LostFocus(TbExtensionDecimalPlaces, new RoutedEventArgs());

		}
		private void ExtensionRestore()
		{
			_extension.Name = TbExtensionName.Text;
			_extension.Selection = (RequirementsExtensionSelection)CbExtensionSelection.SelectedIndex;
			_extension.Type = (RequirementsExtensionType)CbExtensionType.SelectedIndex;

			_extension.ListId = Guid.Empty;
			_extension.StringLenght = 0;
			_extension.IntegerFromMin = 0;
			_extension.IntegerFromMax = 0;
			_extension.IntegerToMin = 0;
			_extension.IntegerToMax = 0;
			_extension.DecimalFromMin = 0;
			_extension.DecimalFromMax = 0;
			_extension.DecimalToMin = 0;
			_extension.DecimalToMax = 0;
			_extension.DefaultValue1 = String.Empty;
			_extension.DefaultValue2 = String.Empty;

			switch (_extension.Type)
			{
				case RequirementsExtensionType.List:
					_extension.ListId = (Guid)CbExtensionLists.SelectedValue; 
					break;
				case RequirementsExtensionType.String:
					_extension.StringLenght = decimal.ToInt32(TbExtensionStringLenght.TextBoxValue);
					_extension.DefaultValue1 = TbExtensionStringDefaultValue.Text;
					break;
				case RequirementsExtensionType.Integer:
					_extension.IntegerFromMin = decimal.ToInt32(TbExtensionIntegerMin.TextBoxValue);
					_extension.IntegerFromMax = decimal.ToInt32(TbExtensionIntegerMax.TextBoxValue);
					_extension.DefaultValue1 = TbExtensionIntegerDefaultValue.TextBoxValue.ToString(); ;
					break;
				case RequirementsExtensionType.IntegerRange:
					_extension.IntegerFromMin = decimal.ToInt32(TbExtensionIntegerFromMin.TextBoxValue);
					_extension.IntegerFromMax = decimal.ToInt32(TbExtensionIntegerFromMax.TextBoxValue);
					_extension.IntegerToMin = decimal.ToInt32(TbExtensionIntegerToMin.TextBoxValue);
					_extension.IntegerToMax = decimal.ToInt32(TbExtensionIntegerToMax.TextBoxValue);
					_extension.DefaultValue1 = TbExtensionIntegerFromDefaultValue.TextBoxValue.ToString();
					_extension.DefaultValue2 = TbExtensionIntegerToDefaultValue.TextBoxValue.ToString();
					break;
				case RequirementsExtensionType.Decimal:
					_extension.DecimalPlaces = decimal.ToInt32(TbExtensionDecimalPlaces.TextBoxValue);
					_extension.DecimalFromMin = TbExtensionDecimalMin.TextBoxValue;
					_extension.DecimalFromMax = TbExtensionDecimalMax.TextBoxValue;
					_extension.DefaultValue1 = TbExtensionDecimalDefaultValue.TextBoxValue.ToString();
					break;
				case RequirementsExtensionType.DecimalRange:
					_extension.DecimalPlaces = decimal.ToInt32(TbExtensionDecimalRangePlaces.TextBoxValue);
					_extension.DecimalFromMin = TbExtensionDecimalFromMin.TextBoxValue;
					_extension.DecimalFromMax = TbExtensionDecimalFromMax.TextBoxValue;
					_extension.DecimalToMin = TbExtensionDecimalToMin.TextBoxValue;
					_extension.DecimalToMax = TbExtensionDecimalToMax.TextBoxValue;
					_extension.DefaultValue1 = TbExtensionDecimalFromDefaultValue.TextBoxValue.ToString();
					_extension.DefaultValue2 = TbExtensionDecimalToDefaultValue.TextBoxValue.ToString();
					break;
			}
		}
		private void ExtensionSave()
		{
			this.Cursor = Cursors.Wait;

			ExtensionRestore();

			var settings = Settings.GetInstance();
			if (_isExtensionNew)
			{
				var extensionAddApi = new ExtensionAddApi();
				var extensionAddRQ = new ExtensionAddRQ
				{
					Name = _extension.Name,
					Selection = _extension.Selection,
					Type = _extension.Type,
					ListId = _extension.ListId,
					StringLenght = _extension.StringLenght,
					IntegerFromMin = _extension.IntegerFromMin,
					IntegerFromMax = _extension.IntegerFromMax,
					IntegerToMin = _extension.IntegerToMin,
					IntegerToMax = _extension.IntegerToMax,
					DecimalFromMin = _extension.DecimalFromMin,
					DecimalFromMax = _extension.DecimalFromMax,
					DecimalToMin = _extension.DecimalToMin,
					DecimalToMax = _extension.DecimalToMax,
					DecimalPlaces = _extension.DecimalPlaces,
					DefaultValue1 = _extension.DefaultValue1,
					DefaultValue2 = _extension.DefaultValue2
				};
				var extensionAddRS = extensionAddApi.Post(extensionAddRQ);
				if (extensionAddRS.Status == "Ok" || extensionAddRS.Response.Status == ResponseStatus.Success)
					_extension.ExtensionId = extensionAddRS.Response.ExtensionId;
				else
				{
					MainOpacity(0.5d);
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
					MainOpacity(1d);
				}
			}
			else
			{
				var extensionUpdApi = new ExtensionUpdApi();
				var extensionUpdRQ = new ExtensionUpdRQ
				{
					ExtensionId = _extension.ExtensionId,
					Name = _extension.Name,
					Selection = _extension.Selection,
					Type = _extension.Type,
					ListId = _extension.ListId,
					StringLenght = _extension.StringLenght,
					IntegerFromMin = _extension.IntegerFromMin,
					IntegerFromMax = _extension.IntegerFromMax,
					IntegerToMin = _extension.IntegerToMin,
					IntegerToMax = _extension.IntegerToMax,
					DecimalFromMin = _extension.DecimalFromMin,
					DecimalFromMax = _extension.DecimalFromMax,
					DecimalToMin = _extension.DecimalToMin,
					DecimalToMax = _extension.DecimalToMax,
					DecimalPlaces = _extension.DecimalPlaces,
					DefaultValue1 = _extension.DefaultValue1,
					DefaultValue2 = _extension.DefaultValue2
				};
				var extensionUpdRS = extensionUpdApi.Post(extensionUpdRQ);
				if (extensionUpdRS.Status != "Ok" || extensionUpdRS.Response.Status != ResponseStatus.Success)
				{
					MainOpacity(0.5d);
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
					MainOpacity(1d);
				}
			}

			_isExtensionNew = false;
			_isExtensionChanged = true;
			this.Cursor = Cursors.Arrow;
		}

		private void ExtensionDisplayPanel(int panel)
		{
			switch (panel)
			{
				case 1:
					Buttons.OkClick.DeRegisterHandler(ehExtensionOk);
					Buttons.CancelClick.DeRegisterHandler(ehExtensionCancel);
					Buttons.ApplyClick.DeRegisterHandler(ehExtensionApply);
					Buttons.ApplyEnabled.DeRegisterObject(ExtensionPanel1);
					if (_isExtensionChanged)
						LvExtensionsRefresh(_extension.ExtensionId);
					ExtensionPanel1.Visibility = Visibility.Visible;
					ExtensionPanel2.Visibility = Visibility.Collapsed;
					TbExtension.IsSelected = true;
					break;
				case 2:
					Buttons.OkClick.RegisterHandler(ehExtensionOk);
					Buttons.CancelClick.RegisterHandler(ehExtensionCancel);
					Buttons.ApplyClick.RegisterHandler(ehExtensionApply);
					Buttons.ApplyEnabled.RegisterObject(ExtensionPanel1);
					Buttons.ApplyEnabled.SetValue(ExtensionPanel1, false);
					ExtensionPanel1.Visibility = Visibility.Collapsed;
					ExtensionPanel2.Visibility = Visibility.Visible;
					break;
			}
		}

		private void ExtensionPanel2_KeyDown(object sender, KeyEventArgs e)
		{
			switch (e.Key)
			{
				case Key.Enter:
					BtExtensionOk_Click(Buttons, null);
					break;
				case Key.Escape:
					BtExtensionCancel_Click(Buttons, null);
					break;
			}
		}
		private void ExtensionPanel2_TextChanged(object sender, TextChangedEventArgs e)
		{
			Buttons.ApplyEnabled.SetValue(ExtensionPanel1, true);
		}
		private void ExtensionPanel2_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			Buttons.ApplyEnabled.SetValue(ExtensionPanel1, true);
		}

		private void CbExtensionType_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			PanelList.Visibility = Visibility.Collapsed;
			PanelString.Visibility = Visibility.Collapsed;
			PanelInteger.Visibility = Visibility.Collapsed;
			PanelIntegerRange.Visibility = Visibility.Collapsed;
			PanelDecimal.Visibility = Visibility.Collapsed;
			PanelDecimalRange.Visibility = Visibility.Collapsed;

			switch (CbExtensionType.SelectedIndex)
			{
				case 0:
					PanelList.Visibility = Visibility.Visible;
					break;
				case 1:
					PanelString.Visibility = Visibility.Visible;
					break;
				case 2:
					PanelInteger.Visibility = Visibility.Visible;
					break;
				case 3:
					PanelIntegerRange.Visibility = Visibility.Visible;
					break;
				case 4:
					PanelDecimal.Visibility = Visibility.Visible;
					break;
				case 5:
					PanelDecimalRange.Visibility = Visibility.Visible;
					break;
			}
			Buttons.ApplyEnabled.SetValue(ExtensionPanel1, true);
		}
		private void TbExtensionDecimalPlaces_LostFocus(object sender, RoutedEventArgs e)
		{
			TbExtensionDecimalMin.TextBoxDecimalPlace = Convert.ToInt32(TbExtensionDecimalPlaces.TextBoxValue);
			TbExtensionDecimalMax.TextBoxDecimalPlace = Convert.ToInt32(TbExtensionDecimalPlaces.TextBoxValue);
			TbExtensionDecimalDefaultValue.TextBoxDecimalPlace = Convert.ToInt32(TbExtensionDecimalPlaces.TextBoxValue);
		}
		private void TbExtensionDecimalRangePlaces_LostFocus(object sender, RoutedEventArgs e)
		{
			TbExtensionDecimalFromMin.TextBoxDecimalPlace = Convert.ToInt32(TbExtensionDecimalRangePlaces.TextBoxValue);
			TbExtensionDecimalFromMax.TextBoxDecimalPlace = Convert.ToInt32(TbExtensionDecimalRangePlaces.TextBoxValue);
			TbExtensionDecimalToMin.TextBoxDecimalPlace = Convert.ToInt32(TbExtensionDecimalRangePlaces.TextBoxValue);
			TbExtensionDecimalToMax.TextBoxDecimalPlace = Convert.ToInt32(TbExtensionDecimalRangePlaces.TextBoxValue);
			TbExtensionDecimalFromDefaultValue.TextBoxDecimalPlace = Convert.ToInt32(TbExtensionDecimalRangePlaces.TextBoxValue);
			TbExtensionDecimalToDefaultValue.TextBoxDecimalPlace = Convert.ToInt32(TbExtensionDecimalRangePlaces.TextBoxValue);
		}

		private bool IsInteger(string text)
		{
			return int.TryParse(text, out var test);
		}
		private bool IsDecimal(string text)
		{
			return decimal.TryParse(text, out var test);
		}

		protected class ExtensionItem
		{
			public Guid ExtensionId { get; set; }
			public string Name { get; set; }
			public string Selection { get; set; }
			public string Type { get; set; }
		}
		#endregion
	}
}
