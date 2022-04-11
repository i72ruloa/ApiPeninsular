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
//using Agsw.Peninsular.Models.Enums;
//using Agsw.Peninsular.Models.Users;
//using Peninsular.Api.Client.Api;

namespace Peninsular.Windows
{
    /// <summary>
    /// Lógica de interacción para SetPassword.xaml
    /// </summary>
    public partial class SetPassword : Window
    {
		private Guid _userId;
		private bool _ret;

		public SetPassword()
        {
            InitializeComponent();
			this.Owner = App.Current.MainWindow;
			TbPassword.Focus();
		}

		private void BtOk_Click(object sender, RoutedEventArgs e)
		{
			//var settings = Settings.GetInstance();
			//var userSetPasswordApi = new UserSetPasswordApi();
			//var userSetPasswordRQ = new UserSetPasswordRQ
			//{
			//	UserId = settings.UserId,
			//	Id = _userId,
			//	Password = TbPassword.Password
			//};
			//var userSetPasswordRS = userSetPasswordApi.Post(userSetPasswordRQ);
			//if (userSetPasswordRS.Status == "Ok" && userSetPasswordRS.Response.Status == ResponseStatus.Success)
			//{
			//	_ret = true;
			//	this.Close();
			//}
			//else
			//	MessageBox.Show("Error");
		}

		private void BtCancel_Click(object sender, RoutedEventArgs e)
		{
			_ret = false;
			this.Close();
		}

		private void Fields_KeyDown(object sender, KeyEventArgs e)
		{
			switch (e.Key)
			{
				case Key.Enter:
					BtOk_Click(BtOk, null);
					break;
				case Key.Escape:
					BtCancel_Click(BtCancel, null);
					break;
			}
		}

		public static bool ShowWindow(Guid userId)
		{
			var window = new SetPassword();
			window._userId = userId;
			window.ShowDialog();
			return window._ret;
		}

	}
}
