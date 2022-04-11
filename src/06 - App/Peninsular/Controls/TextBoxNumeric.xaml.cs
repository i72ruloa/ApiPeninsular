using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Peninsular.Controls
{
	/// <summary>
	/// Lógica de interacción para TextBoxNumeric.xaml
	/// </summary>
	public partial class TextBoxNumeric : UserControl
	{
		private int _textBoxMinimum = 0;
		private int _textBoxMaximum = 999999999;
		private decimal _textBoxValue;
		private int _textBoxDecimalPlace;
		private string _textBoxSymbol;
		private string _textBoxFormat;
		private string _textBoxUnFormat;

		private List<Key> _keyCodes = new List<Key> { Key.D0, Key.D1, Key.D2, Key.D3, Key.D4, Key.D5, Key.D6, Key.D7, Key.D8, Key.D9, Key.OemPeriod, Key.OemComma, Key.OemMinus, Key.LeftAlt, Key.RightAlt, Key.LeftCtrl, Key.RightCtrl, Key.LeftShift, Key.RightShift, Key.Tab, Key.Enter, Key.Escape, Key.Back, Key.Delete, Key.Up, Key.Down, Key.Left, Key.Right, Key.NumPad0, Key.NumPad1, Key.NumPad2, Key.NumPad3, Key.NumPad4, Key.NumPad5, Key.NumPad6, Key.NumPad7, Key.NumPad8, Key.NumPad9, Key.Decimal };

		public int TextBoxMinimum
		{
			get
			{
				return _textBoxMinimum;
			}

			set
			{
				_textBoxMinimum = value;
			}
		}
		public int TextBoxMaximum
		{
			get
			{
				return _textBoxMaximum;
			}

			set
			{
				_textBoxMaximum = value;
			}
		}
		public decimal TextBoxValue
		{
			get
			{
				if (TbCell.IsFocused)
				{
					if (TbCell.Text.Trim() == string.Empty) TbCell.Text = "0";
					UnFormat();
					decimal.TryParse(TbCell.Text, out _textBoxValue);
				}

				return _textBoxValue;
			}
			set
			{
				if (_textBoxMinimum > value)
					value = _textBoxMinimum;
				if (_textBoxMaximum < value)
					value = _textBoxMaximum;
				_textBoxValue = value;
				TbCell.Text = _textBoxValue.ToString(_textBoxUnFormat);
				Format();
			}
		}
		public int TextBoxDecimalPlace
		{
			get
			{
				return _textBoxDecimalPlace;
			}

			set
			{
				_textBoxDecimalPlace = value;
				_textBoxFormat = "#,###,###,###,##0";
				_textBoxUnFormat = "############0";
				if (_textBoxDecimalPlace > 0)
				{
					_textBoxFormat += "." + string.Empty.PadLeft(_textBoxDecimalPlace, '0');
					_textBoxUnFormat += "." + string.Empty.PadLeft(_textBoxDecimalPlace, '0');
				}
				Format();
			}
		}
		public string TextBoxSymbol
		{
			get
			{
				return _textBoxSymbol;
			}

			set
			{
				_textBoxSymbol = value;
				Format();
			}
		}

		public TextBoxNumeric()
		{
			InitializeComponent();

			_textBoxFormat = "#,###,###,###,##0";
			_textBoxUnFormat = "############0";
		}

		private void TbCell_KeyDown(object sender, KeyEventArgs e)
		{
			if (!_keyCodes.Contains(e.Key))
			{
				e.Handled = true;
				return;
			}

			if (e.Key == Key.Decimal || e.Key == Key.OemPeriod)
			{
				e.Handled = true;
				SendKey(Key.OemComma);
			}
		}
		private void TbCell_GotFocus(object sender, RoutedEventArgs e)
		{
			UnFormat();
			TbCell.SelectAll();
		}
		private void TbCell_LostFocus(object sender, RoutedEventArgs e)
		{
			if (TbCell.Text.Trim() == string.Empty) TbCell.Text = "0";
			decimal.TryParse(TbCell.Text, out _textBoxValue);

			if (_textBoxMinimum > _textBoxValue)
				_textBoxValue = _textBoxMinimum;
			if (_textBoxMaximum < _textBoxValue)
				_textBoxValue = _textBoxMaximum;

			Format();
		}

		private void Format()
		{
			TbCell.Text = string.Format("{0} {1}", _textBoxValue.ToString(_textBoxFormat), _textBoxSymbol).Trim();
		}
		private void UnFormat()
		{
			var text = TbCell.Text.Trim();
			if (!string.IsNullOrEmpty(_textBoxSymbol))
				text = TbCell.Text.Replace(_textBoxSymbol, string.Empty).Trim();

			var number = decimal.Zero;
			if (!string.IsNullOrEmpty(text))
				number = decimal.Parse(text);

			if (number != decimal.Zero)
				TbCell.Text = number.ToString(_textBoxUnFormat);
			else
				TbCell.Text = string.Empty;
		}

		private void SendKey(Key key)
		{

			if (Keyboard.PrimaryDevice != null)
			{
				if (Keyboard.PrimaryDevice.ActiveSource != null)
				{
					var e1 = new KeyEventArgs(Keyboard.PrimaryDevice, Keyboard.PrimaryDevice.ActiveSource, 0, key) { RoutedEvent = Keyboard.PreviewKeyDownEvent };
					InputManager.Current.ProcessInput(e1);
				}
			}
		}
	}
}
