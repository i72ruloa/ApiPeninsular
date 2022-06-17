/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Agsw.Peninsular.Models.QueryAnalyzer.Security;
using Peninsular.Api.Client.Api.QueryAnalyzer;

namespace Peninsular.Windows
{
    /// <summary>
    /// Lógica de interacción para Login.xaml
    /// </summary>
    public partial class Login : Window
    {
		private User _user;

		public Login()
        {
            InitializeComponent();
			this.Owner = App.Current.MainWindow;

			var settings = Settings.GetInstance();
			TbAccount.Text = settings.User;
			TbPassword.Password = settings.Password;
			CbRemember.IsChecked = settings.RememberPwd;

			if (string.IsNullOrEmpty(TbAccount.Text))
				TbAccount.Focus();
			else if (string.IsNullOrEmpty(TbPassword.Password))
				TbPassword.Focus();
			else
				CbRemember.Focus();
		}

		private void BtLogin_Click(object sender, RoutedEventArgs e)
		{
			this.Cursor = Cursors.Wait;
			BtLogin.Cursor = Cursors.Wait;
			var settings = Settings.GetInstance();
			var loginApi = new LoginApi();
			var loginRQ = new LoginRQ { Account = TbAccount.Text, Password = TbPassword.Password, DeviceId = settings.DeviceId, Description = "" };
			var loginRS = loginApi.Post(loginRQ);
			if (loginRS.Status == "Ok" && loginRS.Response.Status == Agsw.Peninsular.Models.Enums.ResponseStatus.Success)
			{
				_user = loginRS.Response.User;
				settings.UserId = loginRS.Response.User.UserId;
				settings.User = TbAccount.Text;
				if (CbRemember.IsChecked.Value)
					settings.Password = TbPassword.Password;
				else
					settings.Password = string.Empty;
				settings.RememberPwd = CbRemember.IsChecked.Value;

				this.Close();
			}
			else
			{
				TbAccount.Foreground = new SolidColorBrush(Colors.Red);
				TbPassword.Foreground = new SolidColorBrush(Colors.Red);
			}
			BtLogin.Cursor = Cursors.Hand;
			this.Cursor = Cursors.Arrow;
		}
		private void BtClose_Click(object sender, RoutedEventArgs e)
		{
			_user = null;
			this.Close();
		}

		private void Fields_KeyDown(object sender, KeyEventArgs e)
		{
			switch (e.Key)
			{
				case Key.Enter:
					BtLogin_Click(BtLogin, null);
					break;
				case Key.Escape:
					BtClose_Click(BtClose, null);
					break;
			}
		}

		public static User ShowWindow()
		{
			var window = new Login();
			window.ShowDialog();
			return window._user;
		}
	}
}
