/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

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
	/// Lógica de interacción para Message.xaml
	/// </summary>
	public partial class Message : Window
	{

		public enum MessageType
		{
			Ok,
			OkCancel,
			YesNo
		}
		public enum MessageReturn
		{
			Ok,
			Cancel,
			Yes,
			No
		}

		private MessageType _type;
		private string _message;
		private MessageReturn _ret;

		public Message()
		{
			InitializeComponent();
			this.Owner = App.Current.MainWindow;
		}

		private void Window_Loaded(object sender, RoutedEventArgs e)
		{
			switch (_type)
			{
				case MessageType.Ok:
					BtOk.Visibility = Visibility.Visible;
					BtCancel.Visibility = Visibility.Collapsed;
					BtYes.Visibility = Visibility.Collapsed;
					BtNo.Visibility = Visibility.Collapsed;
					break;
				case MessageType.OkCancel:
					BtOk.Visibility = Visibility.Visible;
					BtCancel.Visibility = Visibility.Visible;
					BtYes.Visibility = Visibility.Collapsed;
					BtNo.Visibility = Visibility.Collapsed;
					break;
				case MessageType.YesNo:
					BtOk.Visibility = Visibility.Collapsed;
					BtCancel.Visibility = Visibility.Collapsed;
					BtYes.Visibility = Visibility.Visible;
					BtNo.Visibility = Visibility.Visible;
					break;
			}
			TbMessage.Text = _message;
		}

		private void BtOk_Click(object sender, RoutedEventArgs e)
		{
			_ret = MessageReturn.Ok;
			this.Close();

		}
		private void BtCancel_Click(object sender, RoutedEventArgs e)
		{
			_ret = MessageReturn.Cancel;
			this.Close();
		}
		private void BtYes_Click(object sender, RoutedEventArgs e)
		{
			_ret = MessageReturn.Yes;
			this.Close();
		}
		private void BtNo_Click(object sender, RoutedEventArgs e)
		{
			_ret = MessageReturn.No;
			this.Close();
		}

		public static MessageReturn ShowWindow(string message, MessageType type)
		{
			var window = new Message();
			window._message = message;
			window._type = type;
			window.ShowDialog();
			return window._ret;
		}

		private void BtOk_KeyDown(object sender, KeyEventArgs e)
		{

		}
	}
}
