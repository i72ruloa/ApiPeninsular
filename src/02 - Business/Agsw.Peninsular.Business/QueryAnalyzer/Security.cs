/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Linq;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TWCore;
using TWCore.Diagnostics.Log;
using Agsw.Peninsular.Data.Interfaces.QRY;
using Agsw.Peninsular.Models.Enums;
using Agsw.Peninsular.Models.QueryAnalyzer.Security;
using Agsw.Peninsular.Models;
// ReSharper disable UnusedMember.Global

namespace Agsw.Peninsular.Business.QueryAnalyzer
{
	/// <inheritdoc />
	/// <summary>
	/// Business Security
	/// </summary>
	public class Security
	{
		#region Field
		/// <summary>
		/// Sufix
		/// </summary>
		public const string Sufix = "{4EED4757-E434-4670-B487-295878638311}";
		private readonly IDalUser _dalUser = Core.Injector.New<IDalUser>();
		//private readonly IDalUserGroup _dalUserGroup = Core.Injector.New<IDalUserGroup>();
		//private readonly IDalUserQuery _dalUserQuery = Core.Injector.New<IDalUserQuery>();
		private readonly IDalUserSession _dalUserSession = Core.Injector.New<IDalUserSession>();
		private readonly IDalUserAuthorization _dalUserAuthorization = Core.Injector.New<IDalUserAuthorization>();
		//private readonly IDalGroup _dalGroup = Core.Injector.New<IDalGroup>();
		//private readonly IDalGroupQuery _dalGroupQuery = Core.Injector.New<IDalGroupQuery>();
		#endregion

		#region Security

		/// <inheritdoc />
		/// <summary>
		/// Login
		/// </summary>
		public async Task<LoginRS> LoginAsync(LoginRQ loginRQ)
		{
			var loginRS = new LoginRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				User = null
			};

			using (var watch = Watch.Create("Security Login request process", LogLevel.Stats))
			{
				try
				{
					#region Retrieve the user
					var user = await _dalUser.GetByAccountAsync(loginRQ.Account.Trim()).ConfigureAwait(false);
					if (user == null)
					{
						Core.Log.Verbose($"User account [{loginRQ.Account}] does not exist.");
						loginRS.Status = ResponseStatus.Warning;
						loginRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "Wrong credentials" });
						loginRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return loginRS;
					}
					//else if (!user.Admin)
					//{
					//	Core.Log.Verbose($"the user account [{user.Account}] is not an administrator.");
					//	loginRS.Status = ResponseStatus.Warning;
					//	loginRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "Wrong credentials" });
					//	loginRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					//	return loginRS;
					//}
					else if (user.Status != UserStatus.Enabled)
					{
						loginRS.Status = ResponseStatus.Warning;
						switch (user.Status)
						{
							case UserStatus.Disabled:
								Core.Log.Verbose($"User account [{loginRQ.Account}] deactivated state.");
								loginRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "The user is in a deactivated state." });
								break;
							case UserStatus.Locked:
								Core.Log.Verbose($"User account [{loginRQ.Account}] locked status.");
								loginRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "The user is in locked status." });
								break;
						}
						loginRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return loginRS;
					}
					#endregion

					#region Encrypt password
					var password = EncryptPassword(user.UserId, loginRQ.Password);
					#endregion

					#region Password check
					if (user.Password != password)
					{
						Core.Log.Verbose($"Incorrect [{loginRQ.Account}] user account password. UserId: {user.UserId}");
						loginRS.Status = ResponseStatus.Warning;
						loginRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "Wrong credentials" });
						loginRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return loginRS;
					}
					else
						Core.Log.Verbose($"Successful login for the user account [{loginRQ.Account}]. UserId: {user.UserId}");
					#endregion

					#region Security
					var securityId = Guid.NewGuid();
					var userSession = await _dalUserSession.GetByUserIdDeviceIdAsync(user.UserId, loginRQ.DeviceId).ConfigureAwait(false);
					if (userSession != null)
					{
						userSession.SecurityId = securityId;
						userSession.Description = loginRQ.Description;
						userSession.LastLogin = DateTime.Now;
						userSession.LastTransaction = "Login";
						userSession.LastTransactionTime = DateTime.Now;
						await _dalUserSession.UpdateAsync(userSession).ConfigureAwait(false);
					}
					else
					{
						userSession = new Data.Entities.QRY.UserSession
						{
							User = user,
							DeviceId = loginRQ.DeviceId,
							SecurityId = securityId,
							Description = loginRQ.Description,
							LastLogin = DateTime.Now,
							LastTransaction = "Login",
							LastTransactionTime = DateTime.Now
						};
						await _dalUserSession.InsertAsync(userSession).ConfigureAwait(false);
					}
					Token.Add(securityId, user.UserId);
					#endregion

					#region Mapping fields
					loginRS.User = new User
					{
						UserId = userSession.SecurityId,
						Account = user.Account,
						Name = $"{user.FirstName} {user.LastName}",
						Authorizations = new List<Authorization>()
					};

					foreach (var authorization in await _dalUserAuthorization.GetByUserIdAsync(user.UserId).ConfigureAwait(false))
						loginRS.User.Authorizations.Add(new Authorization { Function = authorization.Function });
					#endregion

					loginRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					loginRS.Status = ResponseStatus.Error;
					loginRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					loginRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return loginRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Login Spa
		/// </summary>
		public async Task<LoginSpaRS> LoginSpaAsync(LoginSpaRQ loginSpaRQ)
		{
			var loginSpaRS = new LoginSpaRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				User = null
			};

			using (var watch = Watch.Create("Security Login Spa request process", LogLevel.Stats))
			{
				try
				{
					#region Retrieve the user
					var user = await _dalUser.GetByAccountAsync(loginSpaRQ.Account.Trim()).ConfigureAwait(false);
					if (user == null)
					{
						Core.Log.Verbose($"User account [{loginSpaRQ.Account}] does not exist.");
						loginSpaRS.Status = ResponseStatus.Warning;
						loginSpaRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "Wrong credentials" });
						loginSpaRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return loginSpaRS;
					}
					else if (user.Status != UserStatus.Enabled)
					{
						loginSpaRS.Status = ResponseStatus.Warning;
						switch (user.Status)
						{
							case UserStatus.Disabled:
								Core.Log.Verbose($"User account [{loginSpaRQ.Account}] deactivated state.");
								loginSpaRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "The user is in a deactivated state." });
								break;
							case UserStatus.Locked:
								Core.Log.Verbose($"User account [{loginSpaRQ.Account}] locked status.");
								loginSpaRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "The user is in locked status." });
								break;
						}
						loginSpaRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return loginSpaRS;
					}
					#endregion

					#region Encrypt password
					var password = EncryptPassword(user.UserId, loginSpaRQ.Password);
					#endregion

					#region Password check
					if (user.Password != password)
					{
						Core.Log.Verbose($"Incorrect [{loginSpaRQ.Account}] user account password. UserId: {user.UserId}");
						loginSpaRS.Status = ResponseStatus.Warning;
						loginSpaRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "Wrong credentials" });
						loginSpaRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return loginSpaRS;
					}
					else
						Core.Log.Verbose($"Successful login for the user account [{loginSpaRQ.Account}]. UserId: {user.UserId}");
					#endregion

					#region Security
					var securityId = Guid.NewGuid();
					var userSession = await _dalUserSession.GetByUserIdDeviceIdAsync(user.UserId, Guid.Empty).ConfigureAwait(false);
					if (userSession != null)
					{
						userSession.SecurityId = securityId;
						userSession.Description = "Spa";
						userSession.LastLogin = DateTime.Now;
						userSession.LastTransaction = "Login";
						userSession.LastTransactionTime = DateTime.Now;
						await _dalUserSession.UpdateAsync(userSession).ConfigureAwait(false);
					}
					else
					{
						userSession = new Data.Entities.QRY.UserSession
						{
							User = user,
							DeviceId = Guid.Empty,
							SecurityId = securityId,
							Description = "Spa",
							LastLogin = DateTime.Now,
							LastTransaction = "Login",
							LastTransactionTime = DateTime.Now
						};
						await _dalUserSession.InsertAsync(userSession).ConfigureAwait(false);
					}
					Token.Add(securityId, user.UserId);
					#endregion

					#region Mapping fields User
					loginSpaRS.User = new User
					{
						UserId = userSession.SecurityId,
						Account = user.Account,
						Name = $"{user.FirstName} {user.LastName}",
					};
					#endregion

					#region Mapping fields Menu
					loginSpaRS.Groups = new List<Group>();

					//var userGroups = (await _dalUserGroup.GetByUserIdAsync(user.UserId).ConfigureAwait(false)).ToList();
					//foreach (var group in await _dalGroup.GetAllAsync().ConfigureAwait(false))
					//{
					//	if (userGroups.FirstOrDefault(i => i.Group.GroupId == group.GroupId) != null)
					//	{
					//		var gp = new Group
					//		{
					//			GroupId = group.GroupId,
					//			Name = group.Name,
					//			Queries = new List<Query>()
					//		};
					//		loginSpaRS.Groups.Add(gp);

					//		foreach (var query in await _dalGroupQuery.GetByGroupIdAsync(group.GroupId).ConfigureAwait(false))
					//		{
					//			var userQuery = await _dalUserQuery.GetByUserIdQueryIdAsync(user.UserId, query.Query.QueryId).ConfigureAwait(false);
					//			if (userQuery != null)
					//			{
					//				gp.Queries.Add(new Query
					//				{
					//					QueryId = query.Query.QueryId,
					//					Description = query.Query.Description,
					//					AllowDownload = userQuery.AllowDownload
					//				});
					//			}
					//		}
					//	}
					//}

					#endregion

					loginSpaRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					loginSpaRS.Status = ResponseStatus.Error;
					loginSpaRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					loginSpaRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return loginSpaRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// Change Password
		/// </summary>
		public async Task<ChangePasswordRS> ChangePasswordAsync(ChangePasswordRQ changePasswordRQ)
		{
			var changePasswordRS = new ChangePasswordRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
			};

			using (var watch = Watch.Create("Security Change Password request process", LogLevel.Stats))
			{
				try
				{
					#region Retrieve the user
					var userId = Token.Retrieve(changePasswordRQ.UserId);
					var user = await _dalUser.GetByUserIdAsync(userId).ConfigureAwait(false);
					if (user == null)
					{
						Core.Log.Verbose($"UserId  [{changePasswordRQ.UserId}] does not exist.");
						changePasswordRS.Status = ResponseStatus.Warning;
						changePasswordRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"UserId  [{changePasswordRQ.UserId}] does not exist." });
						changePasswordRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return changePasswordRS;
					}
					//else if (!user.Admin)
					//{
					//	Core.Log.Verbose($"the user account [{user.Account}] is not an administrator.");
					//	changePasswordRS.Status = ResponseStatus.Warning;
					//	changePasswordRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "Wrong credentials" });
					//	changePasswordRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					//	return changePasswordRS;
					//}
					#endregion

					#region Encrypt password
					var password = EncryptPassword(user.UserId, changePasswordRQ.Password);
					#endregion

					#region Password check
					if (user.Password != password)
					{
						Core.Log.Verbose($"Incorrect [{user.Account}] user account password. UserId: {user.UserId}");
						changePasswordRS.Status = ResponseStatus.Warning;
						changePasswordRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "Wrong credentials" });
						changePasswordRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return changePasswordRS;
					}
					#endregion

					#region Encrypt new password
					password = EncryptPassword(user.UserId, changePasswordRQ.NewPassword);
					#endregion

					#region Update data
					user.Password = password;
					if (await _dalUser.UpdateAsync(user, user.Account).ConfigureAwait(false) != 1)
					{
						Core.Log.Verbose($"Error updating the USERS table.");
						changePasswordRS.Status = ResponseStatus.Error;
						changePasswordRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = "Internal error" });
						changePasswordRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return changePasswordRS;
					}

					#endregion

					changePasswordRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					changePasswordRS.Status = ResponseStatus.Error;
					changePasswordRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					changePasswordRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return changePasswordRS;
		}

		/// <summary>
		/// Encrypt Password
		/// </summary>
		/// <param name="userId"></param>
		/// <param name="password"></param>
		/// <returns></returns>
		public static string EncryptPassword(Guid userId, string password)
		{
			string pwd = null;
			using (var hashEngine = SHA512.Create())
			{
				var bytes = Encoding.UTF8.GetBytes(userId.ToString().ToUpper() + password + Sufix);
				pwd = HexStringFromBytes(hashEngine.ComputeHash(bytes, 0, bytes.Length));
			}
			return pwd;
		}

		/// <summary>
		/// HexStringFromBytes
		/// </summary>
		/// <param name="bytes"></param>
		/// <returns></returns>
		private static string HexStringFromBytes(IEnumerable<byte> bytes)
		{
			var sb = new StringBuilder();

			foreach (var b in bytes)
			{
				var hex = b.ToString("x2");
				sb.Append(hex);
			}

			return sb.ToString();
		}
		#endregion
	}
}
