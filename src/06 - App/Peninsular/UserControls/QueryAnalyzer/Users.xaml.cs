/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Peninsular.Api.Client.Api.QueryAnalyzer;
using Agsw.Peninsular.Models.QueryAnalyzer.Users;
//using Agsw.Peninsular.Models.QueryAnalyzer.Groups;
//using Agsw.Peninsular.Models.QueryAnalyzer.Queries;
using Agsw.Peninsular.Models.Enums;
using Peninsular.Windows;

namespace Peninsular.UserControls.QueryAnalyzer
{
	/// <summary>
	/// Lógica de interacción para Users.xaml
	/// </summary>
	public partial class Users : UserControl
	{
		public delegate void EventHandler(Object sender, object e);
		public event EventHandler EhOpacity;

		private User _user = null;
		private bool _isUserNew = false;
		private bool _isUserChanged = false;

		private readonly RoutedEventHandler ehUserOk;
		private readonly RoutedEventHandler ehUserCancel;
		private readonly RoutedEventHandler ehUserApply;

		public Users()
		{
			InitializeComponent();

			ehUserOk = new RoutedEventHandler(BtUserOk_Click);
			ehUserCancel = new RoutedEventHandler(BtUserCancel_Click);
			ehUserApply = new RoutedEventHandler(BtUserApply_Click);

			CbUserStatus.Items.Clear();
			CbUserStatus.Items.Add("Deshabilitado");
			CbUserStatus.Items.Add("Activo");
			CbUserStatus.Items.Add("Bloqueado");

			UserDisplayPanel(1);
		}

		private void UserControl_Loaded(object sender, RoutedEventArgs e)
		{
			LvUsersRefersh();
		}

		protected virtual void MainOpacity(object e)
		{
			if (e != null)
			{
				if (e is double environment)
					EhOpacity(this, e);
			}
		}

		#region Users
		private void LvUsersRefersh()
		{
			LvUsersRefersh(Guid.Empty);
		}
		private void LvUsersRefersh(Guid userId)
		{
			this.Cursor = Cursors.Wait;
			var settings = Settings.GetInstance();
			var userGetAllApi = new UserGetAllApi();
			var userGetAllRQ = new UserGetAllRQ { UserId = settings.UserId };
			var userGetAllRS = userGetAllApi.Post(userGetAllRQ);
			if (userGetAllRS.Status == "Ok" && userGetAllRS.Response.Status == ResponseStatus.Success)
			{
				var items = new List<UserItem>();
				foreach (var item in userGetAllRS.Response.Users)
				{
					var status = string.Empty;
					switch (item.Status)
					{
						case UserStatus.Disabled:
							status = "Deshabilitado";
							break;
						case UserStatus.Enabled:
							status = "Activo";
							break;
						case UserStatus.Locked:
							status = "Bloqueado";
							break;
					}
					items.Add(new UserItem
					{
						UserId = item.UserId,
						Account = item.Account,
						FirstName = item.FirstName,
						LastName = item.LastName,
						Admin = item.Admin ? "Si" : string.Empty,
						Password = !item.Password ? "Sin contraseña" : string.Empty,
						Status = status
					});
				}
				LvUsers.ItemsSource = items;
			}
			else
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}

			if (userId != Guid.Empty)
			{
				foreach (var item in LvUsers.Items)
				{
					if (((UserItem)item).UserId == userId)
					{
						LvUsers.SelectedItem = item;
						break;
					}
				}
			}
			LvUsers_SelectionChanged(LvUsers, null);
			this.Cursor = Cursors.Arrow;
		}
		private void LvUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (LvUsers.SelectedItems.Count > 0)
			{
				BtUserEdit.IsEnabled = true;
				BtUserDelete.IsEnabled = true;
				BtUserPassword.IsEnabled = true;
			}
			else
			{
				BtUserEdit.IsEnabled = false;
				BtUserDelete.IsEnabled = false;
				BtUserPassword.IsEnabled = false;
			}
		}
		private void LvUsers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			BtUserEdit_Click(BtUserEdit, new RoutedEventArgs());
		}

		private void BtUserAdd_Click(object sender, RoutedEventArgs e)
		{
			_isUserNew = true;
			_isUserChanged = false;
			_user = new User
			{
				Account = string.Empty,
				FirstName = string.Empty,
				LastName = string.Empty,
				Admin = false,
				Status = UserStatus.Enabled
			};
			TbAuthorization.Visibility = Visibility.Collapsed;
			UserLoad();
			UserDisplayPanel(2);
		}
		private void BtUserEdit_Click(object sender, RoutedEventArgs e)
		{
			_isUserNew = false;
			_isUserChanged = false;
			if (LvUsers.SelectedItems.Count > 0)
			{
				this.Cursor = Cursors.Wait;
				var settings = Settings.GetInstance();
				var userGetByIdApi = new UserGetByIdApi();
				var userGetByIdRQ = new UserGetByIdRQ { UserId = settings.UserId, Id = ((UserItem)LvUsers.SelectedItem).UserId };
				var userGetByIdRS = userGetByIdApi.Post(userGetByIdRQ);
				if (userGetByIdRS.Status == "Ok" && userGetByIdRS.Response.Status == ResponseStatus.Success)
				{
					_user = userGetByIdRS.Response.User;
					UserLoad();
					UserDisplayPanel(2);
				}
				else
				{
					var message = string.Empty;
					foreach (var item in userGetByIdRS.Response.Messages)
					{
						if (message != string.Empty) message += "\r\n";
						message += item;
					}
					Message.ShowWindow(message, Message.MessageType.Ok);
				}
				this.Cursor = Cursors.Arrow;
			}
		}
		private void BtUserDelete_Click(object sender, RoutedEventArgs e)
		{
			MainOpacity(0.5d);
			var user = (UserItem)LvUsers.SelectedItem;
			if (Message.ShowWindow($"¿Desea eliminar el usuario {user.FirstName} {user.LastName}".Trim() + "?", Message.MessageType.YesNo) == Message.MessageReturn.Yes)
			{
				var settings = Settings.GetInstance();
				var userDelApi = new UserDelApi();
				var userDelRQ = new UserDelRQ { UserId = settings.UserId, Id = user.UserId };
				var userDelRS = userDelApi.Post(userDelRQ);
				if (userDelRS.Status == "Ok" && userDelRS.Response.Status == ResponseStatus.Success)
					LvUsersRefersh();
				else
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
			}
			MainOpacity(1d);
		}
		private void BtUserPassword_Click(object sender, RoutedEventArgs e)
		{
			MainOpacity(0.5d);
			if (SetPassword.ShowWindow(((UserItem)LvUsers.SelectedItem).UserId))
				LvUsersRefersh(((UserItem)LvUsers.SelectedItem).UserId);
			MainOpacity(1d);
		}
		private void BtUserRefresh_Click(object sender, RoutedEventArgs e)
		{
			if (LvUsers.SelectedItems.Count > 0)
				LvUsersRefersh(((UserItem)LvUsers.SelectedItem).UserId);
			else
				LvUsersRefersh();
		}

		private void BtUserOk_Click(object sender, RoutedEventArgs e)
		{
			if (UserCheck())
			{
				UserSave();
				UserDisplayPanel(1);
			}
		}
		private void BtUserCancel_Click(object sender, RoutedEventArgs e)
		{
			UserDisplayPanel(1);
		}
		private void BtUserApply_Click(object sender, RoutedEventArgs e)
		{
			if (UserCheck())
			{
				UserSave();
				Buttons.ApplyEnabled.SetValue(UserPanel1, false);
			}
		}

		private bool UserCheck()
		{
			if (string.IsNullOrEmpty(TbUserAccount.Text))
			{
				TbUser.IsSelected = true;
				MainOpacity(0.5d);
				Message.ShowWindow("El campo cuenta es obligatorio.", Message.MessageType.Ok);
				MainOpacity(1d);
				TbUserAccount.Focus();
				return false;
			}

			if (string.IsNullOrEmpty(TbUserFirstName.Text))
			{
				TbUser.IsSelected = true;
				MainOpacity(0.5d);
				Message.ShowWindow("El campo nombre es obligatorio.", Message.MessageType.Ok);
				MainOpacity(1d);
				TbUserFirstName.Focus();
				return false;
			}

			if (CbUserStatus.SelectedIndex < 0)
			{
				TbUser.IsSelected = true;
				MainOpacity(0.5d);
				Message.ShowWindow("Hay que seleccionar un estado.", Message.MessageType.Ok);
				MainOpacity(1d);
				CbUserStatus.Focus();
				return false;
			}

			return true;
		}
		private void UserLoad()
		{
			TbUserAccount.Text = _user.Account;
			TbUserFirstName.Text = _user.FirstName;
			TbUserLastName.Text = _user.LastName;
			TbUserAdmin.IsChecked = _user.Admin;
			CbUserStatus.SelectedIndex = (int)_user.Status;

			if (_user.CreatedDate != DateTime.MinValue)
				TbUserCreated.Content = $"{_user.CreatedUser} - {_user.CreatedDate.ToString("dd/MM/yyyy HH:mm:ss")}";
			else
				TbUserCreated.Content = string.Empty;

			if (_user.UpdatedDate.HasValue)
				TbUserUpdated.Content = $"{_user.UpdatedUser} - {_user.UpdatedDate.Value.ToString("dd/MM/yyyy HH:mm:ss")}";
			else
				TbUserUpdated.Content = string.Empty;

			//GroupLoad(_user.UserId);
			//QueryLoad(_user.UserId);
			AuthorizationLoad(_user.UserId);
		}
		private void Restore()
		{
			_user.Account = TbUserAccount.Text;
			_user.FirstName = TbUserFirstName.Text;
			_user.LastName = TbUserLastName.Text;
			_user.Admin = TbUserAdmin.IsChecked.Value;
			_user.Status = (UserStatus)CbUserStatus.SelectedIndex;
		}
		private void UserSave()
		{
			this.Cursor = Cursors.Wait;

			Restore();

			var settings = Settings.GetInstance();
			if (_isUserNew)
			{
				var userAddApi = new UserAddApi();
				var userAddRQ = new UserAddRQ
				{
					UserId = settings.UserId,
					Account = _user.Account,
					FirstName = _user.FirstName,
					LastName = _user.LastName,
					Admin = _user.Admin,
					Status = _user.Status
				};
				var userAddRS = userAddApi.Post(userAddRQ);
				if (userAddRS.Status == "Ok" || userAddRS.Response.Status == ResponseStatus.Success)
					_user.UserId = userAddRS.Response.UserId;
				else
				{
					MainOpacity(0.5d);
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
					MainOpacity(1d);
				}
			}
			else
			{
				var userUpdApi = new UserUpdApi();
				var userUpdRQ = new UserUpdRQ
				{
					UserId = settings.UserId,
					Id = _user.UserId,
					Account = _user.Account,
					FirstName = _user.FirstName,
					LastName = _user.LastName,
					Admin = _user.Admin,
					Status = _user.Status
				};
				var userUpdRS = userUpdApi.Post(userUpdRQ);
				if (userUpdRS.Status != "Ok" || userUpdRS.Response.Status != ResponseStatus.Success)
				{
					MainOpacity(0.5d);
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
					MainOpacity(1d);
				}
			}

			//GroupSave(_user.UserId);
			//QuerySave(_user.UserId);
			AuthorizationSave(_user.UserId);
			_isUserNew = false;
			_isUserChanged = true;
			TbAuthorization.Visibility = Visibility.Visible;
			this.Cursor = Cursors.Arrow;
		}

		private void UserDisplayPanel(int panel)
		{
			switch (panel)
			{
				case 1:
					Buttons.OkClick.DeRegisterHandler(ehUserOk);
					Buttons.CancelClick.DeRegisterHandler(ehUserCancel);
					Buttons.ApplyClick.DeRegisterHandler(ehUserApply);
					Buttons.ApplyEnabled.DeRegisterObject(UserPanel1);
					if (_isUserChanged)
						LvUsersRefersh(_user.UserId);
					UserPanel1.Visibility = Visibility.Visible;
					UserPanel2.Visibility = Visibility.Collapsed;
					TbUser.IsSelected = true;
					break;
				case 2:
					Buttons.OkClick.RegisterHandler(ehUserOk);
					Buttons.CancelClick.RegisterHandler(ehUserCancel);
					Buttons.ApplyClick.RegisterHandler(ehUserApply);
					Buttons.ApplyEnabled.RegisterObject(UserPanel1);
					Buttons.ApplyEnabled.SetValue(UserPanel1, false);
					UserPanel1.Visibility = Visibility.Collapsed;
					UserPanel2.Visibility = Visibility.Visible;
					break;
			}
		}

		private void UserPanel2_KeyDown(object sender, KeyEventArgs e)
		{
			switch (e.Key)
			{
				case Key.Enter:
					BtUserOk_Click(Buttons, null);
					break;
				case Key.Escape:
					BtUserCancel_Click(Buttons, null);
					break;
			}
		}
		private void UserPanel2_TextChanged(object sender, TextChangedEventArgs e)
		{
			Buttons.ApplyEnabled.SetValue(UserPanel1, true);
		}
		private void UserPanel2_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			Buttons.ApplyEnabled.SetValue(UserPanel1, true);
		}

		private void TbAdmin_Checked(object sender, RoutedEventArgs e)
		{

		}

		protected class UserItem
		{
			public Guid UserId { get; set; }
			public string Account { get; set; }
			public string FirstName { get; set; }
			public string LastName { get; set; }
			public string Admin { get; set; }
			public string Password { get; set; }
			public string Status { get; set; }
		}
		#endregion

		#region Groups
		//private void GroupLoad(Guid userId)
		//{
		//	this.Cursor = Cursors.Wait;
		//	var settings = Settings.GetInstance();
		//	var groupGetAllApi = new GroupGetAllApi();
		//	var groupGetAllRQ = new GroupGetAllRQ { UserId = settings.UserId };
		//	var groupGetAllRS = groupGetAllApi.Post(groupGetAllRQ);
		//	if (groupGetAllRS.Status == "Ok" && groupGetAllRS.Response.Status == ResponseStatus.Success)
		//	{
		//		var itemsSource = new List<UserGroupItem>();
		//		foreach (var item in groupGetAllRS.Response.Groups)
		//		{
		//			if (_user.Groups == null || _user.Groups.FirstOrDefault(i => i.GroupId == item.GroupId) == null)
		//			{
		//				itemsSource.Add(new UserGroupItem
		//				{
		//					GroupId = item.GroupId,
		//					Name = item.Name
		//				});
		//			}
		//		}
		//		LvGroupsSource.ItemsSource = itemsSource;

		//		var itemsTarget = new List<UserGroupItem>();
		//		if (_user.Groups != null)
		//		{
		//			foreach (var item in _user.Groups)
		//			{
		//				itemsTarget.Add(new UserGroupItem
		//				{
		//					GroupId = item.GroupId,
		//					Name = item.Name
		//				});
		//			}
		//		}
		//		LvGroupsTarget.ItemsSource = itemsTarget;
		//	}
		//	else
		//	{
		//		MainOpacity(0.5d);
		//		Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
		//		MainOpacity(1d);
		//	}

		//	GroupButtonsCheck();
		//	this.Cursor = Cursors.Arrow;
		//}
		//private void GroupSave(Guid userId)
		//{
		//	this.Cursor = Cursors.Wait;
		//	var settings = Settings.GetInstance();
		//	var userGroupUpdApi = new UserGroupUpdApi();
		//	var userGroupUpdRQ = new UserGroupUpdRQ
		//	{
		//		UserId = settings.UserId,
		//		Id = userId,
		//		Groups = new List<Agsw.QueryAnalyzer.Models.Users.Group>()
		//	};
		//	foreach (var item in LvGroupsTarget.Items)
		//		userGroupUpdRQ.Groups.Add(new Agsw.QueryAnalyzer.Models.Users.Group { GroupId = ((UserGroupItem)item).GroupId });

		//	var userGroupUpdRS = userGroupUpdApi.Post(userGroupUpdRQ);
		//	if (userGroupUpdRS.Status != "Ok" || userGroupUpdRS.Response.Status != ResponseStatus.Success)
		//	{
		//		MainOpacity(0.5d);
		//		Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
		//		MainOpacity(1d);
		//	}
		//	this.Cursor = Cursors.Arrow;
		//}

		//private void LvGroups_SelectionChanged(object sender, SelectionChangedEventArgs e)
		//{
		//	GroupButtonsCheck();
		//}
		//private void LvGroupsSource_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		//{
		//	BtGroupAdd_Click(BtGroupAdd, new RoutedEventArgs());
		//}
		//private void LvGroupsTarget_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		//{
		//	BtGroupRemove_Click(BtGroupRemove, new RoutedEventArgs());
		//}

		//private void BtGroupAddAll_Click(object sender, RoutedEventArgs e)
		//{
		//	var itemsTarget = new List<UserGroupItem>();
		//	foreach (var item in LvGroupsSource.Items)
		//		itemsTarget.Add((UserGroupItem)item);
		//	foreach (var item in LvGroupsTarget.Items)
		//		itemsTarget.Add((UserGroupItem)item);

		//	itemsTarget = itemsTarget.OrderBy(i => i.Name).ToList();
		//	LvGroupsSource.ItemsSource = null;
		//	LvGroupsTarget.ItemsSource = itemsTarget;
		//	GroupButtonsCheck();
		//}
		//private void BtGroupAdd_Click(object sender, RoutedEventArgs e)
		//{
		//	var itemsSource = new List<UserGroupItem>();
		//	var itemsTarget = new List<UserGroupItem>();

		//	foreach (var item in LvGroupsTarget.Items)
		//		itemsTarget.Add((UserGroupItem)item);

		//	foreach (var item in LvGroupsSource.SelectedItems)
		//		itemsTarget.Add((UserGroupItem)item);

		//	foreach (var item in LvGroupsSource.Items)
		//	{
		//		var group = (UserGroupItem)item;
		//		if (itemsTarget.FirstOrDefault(i => i.GroupId == group.GroupId) == null)
		//			itemsSource.Add(group);
		//	}

		//	itemsTarget = itemsTarget.OrderBy(i => i.Name).ToList();
		//	LvGroupsSource.ItemsSource = itemsSource;
		//	LvGroupsTarget.ItemsSource = itemsTarget;
		//	GroupButtonsCheck();
		//}
		//private void BtGroupRemove_Click(object sender, RoutedEventArgs e)
		//{
		//	var itemsSource = new List<UserGroupItem>();
		//	var itemsTarget = new List<UserGroupItem>();

		//	foreach (var item in LvGroupsSource.Items)
		//		itemsSource.Add((UserGroupItem)item);

		//	foreach (var item in LvGroupsTarget.SelectedItems)
		//		itemsSource.Add((UserGroupItem)item);

		//	foreach (var item in LvGroupsTarget.Items)
		//	{
		//		var group = (UserGroupItem)item;
		//		if (itemsSource.FirstOrDefault(i => i.GroupId == group.GroupId) == null)
		//			itemsTarget.Add(group);
		//	}

		//	itemsSource = itemsSource.OrderBy(i => i.Name).ToList();
		//	LvGroupsSource.ItemsSource = itemsSource;
		//	LvGroupsTarget.ItemsSource = itemsTarget;
		//	GroupButtonsCheck();
		//}
		//private void BtGroupRemoveAll_Click(object sender, RoutedEventArgs e)
		//{
		//	var itemsSource = new List<UserGroupItem>();
		//	foreach (var item in LvGroupsSource.Items)
		//		itemsSource.Add((UserGroupItem)item);
		//	foreach (var item in LvGroupsTarget.Items)
		//		itemsSource.Add((UserGroupItem)item);

		//	itemsSource = itemsSource.OrderBy(i => i.Name).ToList();
		//	LvGroupsSource.ItemsSource = itemsSource;
		//	LvGroupsTarget.ItemsSource = null;
		//	GroupButtonsCheck();
		//}

		//private void GroupButtonsCheck()
		//{
		//	if (LvGroupsSource.Items.Count > 0)
		//		BtGroupAddAll.IsEnabled = true;
		//	else
		//		BtGroupAddAll.IsEnabled = false;

		//	if (LvGroupsSource.SelectedItems.Count > 0)
		//		BtGroupAdd.IsEnabled = true;
		//	else
		//		BtGroupAdd.IsEnabled = false;

		//	if (LvGroupsTarget.SelectedItems.Count > 0)
		//		BtGroupRemove.IsEnabled = true;
		//	else
		//		BtGroupRemove.IsEnabled = false;

		//	if (LvGroupsTarget.Items.Count > 0)
		//		BtGroupRemoveAll.IsEnabled = true;
		//	else
		//		BtGroupRemoveAll.IsEnabled = false;
		//}

		//protected class UserGroupItem
		//{
		//	public Guid GroupId { get; set; }
		//	public string Name { get; set; }
		//}
		#endregion

		#region Queries
		//private void QueryLoad(Guid userId)
		//{
		//	this.Cursor = Cursors.Wait;
		//	var settings = Settings.GetInstance();
		//	var queryGetAllApi = new QueryGetAllApi();
		//	var queryGetAllRQ = new QueryGetAllRQ { UserId = settings.UserId };
		//	var queryGetAllRS = queryGetAllApi.Post(queryGetAllRQ);
		//	if (queryGetAllRS.Status == "Ok" && queryGetAllRS.Response.Status == ResponseStatus.Success)
		//	{
		//		var itemsSource = new List<UserQueryItem>();
		//		foreach (var item in queryGetAllRS.Response.Queries)
		//		{
		//			if (_user.Queries == null || _user.Queries.FirstOrDefault(i => i.QueryId == item.QueryId) == null)
		//			{
		//				itemsSource.Add(new UserQueryItem
		//				{
		//					QueryId = item.QueryId,
		//					Description = item.Description,
		//					AllowDownload = false
		//				});
		//			}
		//		}
		//		LvQueriesSource.ItemsSource = itemsSource;

		//		var itemsTarget = new List<UserQueryItem>();
		//		if (_user.Queries != null)
		//		{
		//			foreach (var item in _user.Queries)
		//			{
		//				itemsTarget.Add(new UserQueryItem
		//				{
		//					QueryId = item.QueryId,
		//					Description = item.Description,
		//					AllowDownload = item.AllowDownload
		//				});
		//			}
		//		}
		//		LvQueriesTarget.ItemsSource = itemsTarget;
		//	}
		//	else
		//	{
		//		MainOpacity(0.5d);
		//		Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
		//		MainOpacity(1d);
		//	}

		//	QueryButtonsCheck();
		//	this.Cursor = Cursors.Arrow;
		//}
		//private void QuerySave(Guid userId)
		//{
		//	this.Cursor = Cursors.Wait;
		//	var settings = Settings.GetInstance();
		//	var userQueryUpdApi = new UserQueryUpdApi();
		//	var userQueryUpdRQ = new UserQueryUpdRQ
		//	{
		//		UserId = settings.UserId,
		//		Id = userId,
		//		Queries = new List<Agsw.QueryAnalyzer.Models.Users.Query>()
		//	};
		//	foreach (var item in LvQueriesTarget.Items)
		//		userQueryUpdRQ.Queries.Add(new Agsw.QueryAnalyzer.Models.Users.Query { QueryId = ((UserQueryItem)item).QueryId, AllowDownload = ((UserQueryItem)item).AllowDownload });

		//	var userQueryUpdRS = userQueryUpdApi.Post(userQueryUpdRQ);
		//	if (userQueryUpdRS.Status != "Ok" || userQueryUpdRS.Response.Status != ResponseStatus.Success)
		//	{
		//		MainOpacity(0.5d);
		//		Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
		//		MainOpacity(1d);
		//	}
		//	this.Cursor = Cursors.Arrow;
		//}

		//private void LvQueries_SelectionChanged(object sender, SelectionChangedEventArgs e)
		//{
		//	QueryButtonsCheck();
		//}
		//private void LvQueriesSource_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		//{
		//	BtQueryAdd_Click(BtQueryAdd, new RoutedEventArgs());
		//}
		//private void LvQueriesTarget_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		//{
		//	BtQueryRemove_Click(BtQueryRemove, new RoutedEventArgs());
		//}

		//private void BtQueryAddAll_Click(object sender, RoutedEventArgs e)
		//{
		//	var itemsTarget = new List<UserQueryItem>();
		//	foreach (var item in LvQueriesSource.Items)
		//		itemsTarget.Add((UserQueryItem)item);
		//	foreach (var item in LvQueriesTarget.Items)
		//		itemsTarget.Add((UserQueryItem)item);

		//	itemsTarget = itemsTarget.OrderBy(i => i.Description).ToList();
		//	LvQueriesSource.ItemsSource = null;
		//	LvQueriesTarget.ItemsSource = itemsTarget;
		//	QueryButtonsCheck();
		//}
		//private void BtQueryAdd_Click(object sender, RoutedEventArgs e)
		//{
		//	var itemsSource = new List<UserQueryItem>();
		//	var itemsTarget = new List<UserQueryItem>();

		//	foreach (var item in LvQueriesTarget.Items)
		//		itemsTarget.Add((UserQueryItem)item);

		//	foreach (var item in LvQueriesSource.SelectedItems)
		//		itemsTarget.Add((UserQueryItem)item);

		//	foreach (var item in LvQueriesSource.Items)
		//	{
		//		var query = (UserQueryItem)item;
		//		if (itemsTarget.FirstOrDefault(i => i.QueryId == query.QueryId) == null)
		//			itemsSource.Add(query);
		//	}

		//	itemsTarget = itemsTarget.OrderBy(i => i.Description).ToList();
		//	LvQueriesSource.ItemsSource = itemsSource;
		//	LvQueriesTarget.ItemsSource = itemsTarget;
		//	QueryButtonsCheck();
		//}
		//private void BtQueryRemove_Click(object sender, RoutedEventArgs e)
		//{
		//	var itemsSource = new List<UserQueryItem>();
		//	var itemsTarget = new List<UserQueryItem>();

		//	foreach (var item in LvQueriesSource.Items)
		//		itemsSource.Add((UserQueryItem)item);

		//	foreach (var item in LvQueriesTarget.SelectedItems)
		//		itemsSource.Add((UserQueryItem)item);

		//	foreach (var item in LvQueriesTarget.Items)
		//	{
		//		var query = (UserQueryItem)item;
		//		if (itemsSource.FirstOrDefault(i => i.QueryId == query.QueryId) == null)
		//			itemsTarget.Add(query);
		//	}

		//	itemsSource = itemsSource.OrderBy(i => i.Description).ToList();
		//	LvQueriesSource.ItemsSource = itemsSource;
		//	LvQueriesTarget.ItemsSource = itemsTarget;
		//	QueryButtonsCheck();
		//}
		//private void BtQueryRemoveAll_Click(object sender, RoutedEventArgs e)
		//{
		//	var itemsSource = new List<UserQueryItem>();
		//	foreach (var item in LvQueriesSource.Items)
		//		itemsSource.Add((UserQueryItem)item);
		//	foreach (var item in LvQueriesTarget.Items)
		//		itemsSource.Add((UserQueryItem)item);

		//	itemsSource = itemsSource.OrderBy(i => i.Description).ToList();
		//	LvQueriesSource.ItemsSource = itemsSource;
		//	LvQueriesTarget.ItemsSource = null;
		//	QueryButtonsCheck();
		//}

		//private void QueryButtonsCheck()
		//{
		//	if (LvQueriesSource.Items.Count > 0)
		//		BtQueryAddAll.IsEnabled = true;
		//	else
		//		BtQueryAddAll.IsEnabled = false;

		//	if (LvQueriesSource.SelectedItems.Count > 0)
		//		BtQueryAdd.IsEnabled = true;
		//	else
		//		BtQueryAdd.IsEnabled = false;

		//	if (LvQueriesTarget.SelectedItems.Count > 0)
		//		BtQueryRemove.IsEnabled = true;
		//	else
		//		BtQueryRemove.IsEnabled = false;

		//	if (LvQueriesTarget.Items.Count > 0)
		//		BtQueryRemoveAll.IsEnabled = true;
		//	else
		//		BtQueryRemoveAll.IsEnabled = false;
		//}

		//protected class UserQueryItem
		//{
		//	public Guid QueryId { get; set; }
		//	public string Description { get; set; }
		//	public bool AllowDownload { get; set; }
		//}
		#endregion

		#region Authorizations
		private void AuthorizationLoad(Guid userId)
		{
			this.Cursor = Cursors.Wait;
			var settings = Settings.GetInstance();
			var userAuthorizationGetByIdApi = new UserAuthorizationGetByIdApi();
			var userAuthorizationGetByIdRQ = new UserAuthorizationGetByIdRQ { UserId = settings.UserId, Id = userId };
			var userAuthorizationGetByIdRS = userAuthorizationGetByIdApi.Post(userAuthorizationGetByIdRQ);
			if (userAuthorizationGetByIdRS.Status == "Ok" && userAuthorizationGetByIdRS.Response.Status == ResponseStatus.Success)
			{
				var itemsSource = new List<UserAuthorizationItem>();

				if (userAuthorizationGetByIdRS.Response.Authorizations.FirstOrDefault(i => i.Function == "INVENTORIES") == null)
					itemsSource.Add(new UserAuthorizationItem { Function = "INVENTORIES" });

				if (userAuthorizationGetByIdRS.Response.Authorizations.FirstOrDefault(i => i.Function == "PICKINGS_CHECK") == null)
					itemsSource.Add(new UserAuthorizationItem { Function = "PICKINGS_CHECK" });

				if (userAuthorizationGetByIdRS.Response.Authorizations.FirstOrDefault(i => i.Function == "PICKINGS_PREPARE") == null)
					itemsSource.Add(new UserAuthorizationItem { Function = "PICKINGS_PREPARE" });

				if (userAuthorizationGetByIdRS.Response.Authorizations.FirstOrDefault(i => i.Function == "QUERY_ANALYZER_CONNECTIONS") == null)
					itemsSource.Add(new UserAuthorizationItem { Function = "QUERY_ANALYZER_CONNECTIONS" });

				if (userAuthorizationGetByIdRS.Response.Authorizations.FirstOrDefault(i => i.Function == "QUERY_ANALYZER_GROUPS") == null)
					itemsSource.Add(new UserAuthorizationItem { Function = "QUERY_ANALYZER_GROUPS" });

				if (userAuthorizationGetByIdRS.Response.Authorizations.FirstOrDefault(i => i.Function == "QUERY_ANALYZER_LISTS") == null)
					itemsSource.Add(new UserAuthorizationItem { Function = "QUERY_ANALYZER_LISTS" });

				if (userAuthorizationGetByIdRS.Response.Authorizations.FirstOrDefault(i => i.Function == "QUERY_ANALYZER_QUERIES") == null)
					itemsSource.Add(new UserAuthorizationItem { Function = "QUERY_ANALYZER_QUERIES" });

				if (userAuthorizationGetByIdRS.Response.Authorizations.FirstOrDefault(i => i.Function == "QUERY_ANALYZER_SCHEDULER") == null)
					itemsSource.Add(new UserAuthorizationItem { Function = "QUERY_ANALYZER_SCHEDULER" });

				if (userAuthorizationGetByIdRS.Response.Authorizations.FirstOrDefault(i => i.Function == "QUERY_ANALYZER_STATISTICS") == null)
					itemsSource.Add(new UserAuthorizationItem { Function = "QUERY_ANALYZER_STATISTICS" });

				if (userAuthorizationGetByIdRS.Response.Authorizations.FirstOrDefault(i => i.Function == "QUERY_ANALYZER_USERS") == null)
					itemsSource.Add(new UserAuthorizationItem { Function = "QUERY_ANALYZER_USERS" });

				if (userAuthorizationGetByIdRS.Response.Authorizations.FirstOrDefault(i => i.Function == "REQUIREMENTS_CLIENTS") == null)
					itemsSource.Add(new UserAuthorizationItem { Function = "REQUIREMENTS_CLIENTS" });

				if (userAuthorizationGetByIdRS.Response.Authorizations.FirstOrDefault(i => i.Function == "REQUIREMENTS_CONFIGURATION") == null)
					itemsSource.Add(new UserAuthorizationItem { Function = "REQUIREMENTS_CONFIGURATION" });

				if (userAuthorizationGetByIdRS.Response.Authorizations.FirstOrDefault(i => i.Function == "REQUIREMENTS_EXTENSIONS") == null)
					itemsSource.Add(new UserAuthorizationItem { Function = "REQUIREMENTS_EXTENSIONS" });

				if (userAuthorizationGetByIdRS.Response.Authorizations.FirstOrDefault(i => i.Function == "REQUIREMENTS_LISTS") == null)
					itemsSource.Add(new UserAuthorizationItem { Function = "REQUIREMENTS_LISTS" });

				if (userAuthorizationGetByIdRS.Response.Authorizations.FirstOrDefault(i => i.Function == "REQUIREMENTS_SIMULATOR") == null)
					itemsSource.Add(new UserAuthorizationItem { Function = "REQUIREMENTS_SIMULATOR" });

				LvAuthorizationsSource.ItemsSource = itemsSource;

				var itemsTarget = new List<UserAuthorizationItem>();
				foreach (var item in userAuthorizationGetByIdRS.Response.Authorizations)
					itemsTarget.Add(new UserAuthorizationItem { Function = item.Function });
				LvAuthorizationsTarget.ItemsSource = itemsTarget;
			}
			else
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}

			AuthorizationButtonsCheck();
			this.Cursor = Cursors.Arrow;
		}
		private void AuthorizationSave(Guid userId)
		{
			this.Cursor = Cursors.Wait;
			var settings = Settings.GetInstance();
			var userAuthorizationUpdApi = new UserAuthorizationUpdApi();
			var userAuthorizationUpdRQ = new UserAuthorizationUpdRQ
			{
				UserId = settings.UserId,
				Id = userId,
				Authorizations = new List<Authorization>()
			};
			foreach (var item in LvAuthorizationsTarget.Items)
				userAuthorizationUpdRQ.Authorizations.Add(new Authorization { Function = ((UserAuthorizationItem)item).Function });

			var userAuthorizationUpdRS = userAuthorizationUpdApi.Post(userAuthorizationUpdRQ);
			if (userAuthorizationUpdRS.Status != "Ok" || userAuthorizationUpdRS.Response.Status != ResponseStatus.Success)
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}
			this.Cursor = Cursors.Arrow;
		}

		private void LvAuthorizations_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			AuthorizationButtonsCheck();
		}
		private void LvAuthorizationsSource_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			BtAuthorizationAdd_Click(BtAuthorizationAdd, new RoutedEventArgs());
		}
		private void LvAuthorizationsTarget_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			BtAuthorizationRemove_Click(BtAuthorizationRemove, new RoutedEventArgs());
		}

		private void BtAuthorizationAddAll_Click(object sender, RoutedEventArgs e)
		{
			var itemsTarget = new List<UserAuthorizationItem>();
			foreach (var item in LvAuthorizationsSource.Items)
				itemsTarget.Add((UserAuthorizationItem)item);
			foreach (var item in LvAuthorizationsTarget.Items)
				itemsTarget.Add((UserAuthorizationItem)item);

			itemsTarget = itemsTarget.OrderBy(i => i.Function).ToList();
			LvAuthorizationsSource.ItemsSource = null;
			LvAuthorizationsTarget.ItemsSource = itemsTarget;
			AuthorizationButtonsCheck();
		}
		private void BtAuthorizationAdd_Click(object sender, RoutedEventArgs e)
		{
			var itemsSource = new List<UserAuthorizationItem>();
			var itemsTarget = new List<UserAuthorizationItem>();

			foreach (var item in LvAuthorizationsTarget.Items)
				itemsTarget.Add((UserAuthorizationItem)item);

			foreach (var item in LvAuthorizationsSource.SelectedItems)
				itemsTarget.Add((UserAuthorizationItem)item);

			foreach (var item in LvAuthorizationsSource.Items)
			{
				var authorization = (UserAuthorizationItem)item;
				if (itemsTarget.FirstOrDefault(i => i.Function == authorization.Function) == null)
					itemsSource.Add(authorization);
			}

			itemsTarget = itemsTarget.OrderBy(i => i.Function).ToList();
			LvAuthorizationsSource.ItemsSource = itemsSource;
			LvAuthorizationsTarget.ItemsSource = itemsTarget;
			AuthorizationButtonsCheck();
		}
		private void BtAuthorizationRemove_Click(object sender, RoutedEventArgs e)
		{
			var itemsSource = new List<UserAuthorizationItem>();
			var itemsTarget = new List<UserAuthorizationItem>();

			foreach (var item in LvAuthorizationsSource.Items)
				itemsSource.Add((UserAuthorizationItem)item);

			foreach (var item in LvAuthorizationsTarget.SelectedItems)
				itemsSource.Add((UserAuthorizationItem)item);

			foreach (var item in LvAuthorizationsTarget.Items)
			{
				var authorization = (UserAuthorizationItem)item;
				if (itemsSource.FirstOrDefault(i => i.Function == authorization.Function) == null)
					itemsTarget.Add(authorization);
			}

			itemsSource = itemsSource.OrderBy(i => i.Function).ToList();
			LvAuthorizationsSource.ItemsSource = itemsSource;
			LvAuthorizationsTarget.ItemsSource = itemsTarget;
			AuthorizationButtonsCheck();
		}
		private void BtAuthorizationRemoveAll_Click(object sender, RoutedEventArgs e)
		{
			var itemsSource = new List<UserAuthorizationItem>();
			foreach (var item in LvAuthorizationsSource.Items)
				itemsSource.Add((UserAuthorizationItem)item);
			foreach (var item in LvAuthorizationsTarget.Items)
				itemsSource.Add((UserAuthorizationItem)item);

			itemsSource = itemsSource.OrderBy(i => i.Function).ToList();
			LvAuthorizationsSource.ItemsSource = itemsSource;
			LvAuthorizationsTarget.ItemsSource = null;
			AuthorizationButtonsCheck();
		}

		private void AuthorizationButtonsCheck()
		{
			if (LvAuthorizationsSource.Items.Count > 0)
				BtAuthorizationAddAll.IsEnabled = true;
			else
				BtAuthorizationAddAll.IsEnabled = false;

			if (LvAuthorizationsSource.SelectedItems.Count > 0)
				BtAuthorizationAdd.IsEnabled = true;
			else
				BtAuthorizationAdd.IsEnabled = false;

			if (LvAuthorizationsTarget.SelectedItems.Count > 0)
				BtAuthorizationRemove.IsEnabled = true;
			else
				BtAuthorizationRemove.IsEnabled = false;

			if (LvAuthorizationsTarget.Items.Count > 0)
				BtAuthorizationRemoveAll.IsEnabled = true;
			else
				BtAuthorizationRemoveAll.IsEnabled = false;
		}

		protected class UserAuthorizationItem
		{
			public string Function { get; set; }
		}
		#endregion
	}
}
