/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TWCore;
using TWCore.Diagnostics.Log;
using Agsw.Peninsular.Data.Interfaces.QRY;
using Agsw.Peninsular.Models.QueryAnalyzer.Users;
using Agsw.Peninsular.Models.Enums;
using Agsw.Peninsular.Models;
// ReSharper disable UnusedMember.Global

namespace Agsw.Peninsular.Business.QueryAnalyzer
{
	/// <inheritdoc />
	/// <summary>
	/// Business Users
	/// </summary>
	public class Users
	{
		#region Field
		private readonly IDalUser _dalUser = Core.Injector.New<IDalUser>();
		private readonly IDalUserAuthorization _dalUserAuthorization = Core.Injector.New<IDalUserAuthorization>();
		#endregion

		#region Users
		/// <summary>
		/// User GetAll
		/// </summary>
		/// <param name="userGetAllRQ"></param>
		/// <returns></returns>
		public async Task<UserGetAllRS> UserGetAllAsync(UserGetAllRQ userGetAllRQ)
		{
			var userGetAllRS = new UserGetAllRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Users = new List<User>()
			};

			using (var watch = Watch.Create("User GetAll request process", LogLevel.Stats))
			{
				try
				{
					#region Retrieve the user
					var userId = Token.Retrieve(userGetAllRQ.UserId);
					var user = await _dalUser.GetByUserIdAsync(userId).ConfigureAwait(false);
					if (user == null)
					{
						Core.Log.Verbose($"UserId  [{userGetAllRQ.UserId}] does not exist.");
						userGetAllRS.Status = ResponseStatus.Warning;
						userGetAllRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"UserId  [{userGetAllRQ.UserId}] does not exist." });
						userGetAllRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return userGetAllRS;
					}
					//else if (!user.Admin)
					//{
					//	Core.Log.Verbose($"the user account [{user.Account}] is not an administrator.");
					//	userGetAllRS.Status = ResponseStatus.Warning;
					//	userGetAllRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "Wrong credentials" });
					//	userGetAllRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					//	return userGetAllRS;
					//}
					#endregion

					foreach (var usr in await _dalUser.GetAllAsync().ConfigureAwait(false))
					{
						userGetAllRS.Users.Add(new User
						{
							UserId = usr.UserId,
							Account = usr.Account,
							FirstName = usr.FirstName,
							LastName = usr.LastName,
							Admin = usr.Admin,
							Password = !string.IsNullOrEmpty(usr.Password),
							Status = usr.Status,
							CreatedDate = usr.CreatedDate,
							CreatedUser = usr.CreatedUser,
							UpdatedDate = usr.UpdatedDate,
							UpdatedUser = usr.UpdatedUser
						});
					}

					userGetAllRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					userGetAllRS.Status = ResponseStatus.Error;
					userGetAllRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					userGetAllRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return userGetAllRS;
		}

		/// <summary>
		/// User GetById
		/// </summary>
		/// <param name="userGetByIdRQ"></param>
		/// <returns></returns>
		public async Task<UserGetByIdRS> UserGetByIdAsync(UserGetByIdRQ userGetByIdRQ)
		{
			var userGetByIdRS = new UserGetByIdRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				User = null
			};

			using (var watch = Watch.Create("User GetById request process", LogLevel.Stats))
			{
				try
				{
					#region Retrieve the user
					var userId = Token.Retrieve(userGetByIdRQ.UserId);
					var user = await _dalUser.GetByUserIdAsync(userId).ConfigureAwait(false);
					if (user == null)
					{
						Core.Log.Verbose($"UserId  [{userGetByIdRQ.UserId}] does not exist.");
						userGetByIdRS.Status = ResponseStatus.Warning;
						userGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"UserId  [{userGetByIdRQ.UserId}] does not exist." });
						userGetByIdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return userGetByIdRS;
					}
					//else if (!user.Admin)
					//{
					//	Core.Log.Verbose($"the user account [{user.Account}] is not an administrator.");
					//	userGetByIdRS.Status = ResponseStatus.Warning;
					//	userGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "Wrong credentials" });
					//	userGetByIdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					//	return userGetByIdRS;
					//}
					#endregion

					var usr = await _dalUser.GetByUserIdAsync(userGetByIdRQ.Id).ConfigureAwait(false);
					if (usr != null)
					{
						userGetByIdRS.User = new User
						{
							UserId = usr.UserId,
							Account = usr.Account,
							FirstName = usr.FirstName,
							LastName = usr.LastName,
							Admin = usr.Admin,
							Password = !string.IsNullOrEmpty(usr.Password),
							Status = usr.Status,
							Groups = new List<Group>(),
							Queries = new List<Query>(),
							CreatedDate = usr.CreatedDate,
							CreatedUser = usr.CreatedUser,
							UpdatedDate = usr.UpdatedDate,
							UpdatedUser = usr.UpdatedUser
						};

						//foreach (var group in await _dalUserGroup.GetByUserIdAsync(usr.UserId).ConfigureAwait(false))
						//{
						//	userGetByIdRS.User.Groups.Add(new Group
						//	{
						//		GroupId = group.Group.GroupId,
						//		Name = group.Group.Name
						//	});
						//}

						//foreach (var query in await _dalUserQuery.GetByUserIdAsync(usr.UserId).ConfigureAwait(false))
						//{
						//	userGetByIdRS.User.Queries.Add(new Query
						//	{
						//		QueryId = query.Query.QueryId,
						//		Description = query.Query.Description,
						//		AllowDownload = query.AllowDownload
						//	});
						//}

						userGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
					}
					else
					{
						userGetByIdRS.Status = ResponseStatus.Error;
						userGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"User Id {userGetByIdRQ.UserId} does not exist" });
					}
				}
				catch (Exception ex)
				{
					userGetByIdRS.Status = ResponseStatus.Error;
					userGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					userGetByIdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return userGetByIdRS;
		}

		/// <summary>
		/// User Add
		/// </summary>
		/// <param name="userAddRQ"></param>
		/// <returns></returns>
		public async Task<UserAddRS> UserAddAsync(UserAddRQ userAddRQ)
		{
			var userAddRS = new UserAddRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("User Add request process", LogLevel.Stats))
			{
				try
				{
					#region Retrieve the user
					var userId = Token.Retrieve(userAddRQ.UserId);
					var user = await _dalUser.GetByUserIdAsync(userId).ConfigureAwait(false);
					if (user == null)
					{
						Core.Log.Verbose($"UserId  [{userAddRQ.UserId}] does not exist.");
						userAddRS.Status = ResponseStatus.Warning;
						userAddRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"UserId  [{userAddRQ.UserId}] does not exist." });
						userAddRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return userAddRS;
					}
					//else if (!user.Admin)
					//{
					//	Core.Log.Verbose($"the user account [{user.Account}] is not an administrator.");
					//	userAddRS.Status = ResponseStatus.Warning;
					//	userAddRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "Wrong credentials" });
					//	userAddRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					//	return userAddRS;
					//}
					#endregion

					var usrId = Guid.NewGuid();
					var response = await _dalUser.InsertAsync(new Data.Entities.QRY.User
					{
						UserId = usrId,
						Account = userAddRQ.Account,
						Password = null,
						FirstName = userAddRQ.FirstName,
						LastName = userAddRQ.LastName,
						Admin = userAddRQ.Admin,
						Status = userAddRQ.Status
					}, user.Account).ConfigureAwait(false);

					if (response == 0)
					{
						userAddRS.Status = ResponseStatus.Error;
						userAddRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = "Error creating user" });
					}
					else
					{
						userAddRS.UserId = usrId;
						userAddRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
					}
				}
				catch (Exception ex)
				{
					userAddRS.Status = ResponseStatus.Error;
					userAddRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					userAddRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return userAddRS;
		}

		/// <summary>
		/// User Upd
		/// </summary>
		/// <param name="userUpdRQ"></param>
		/// <returns></returns>
		public async Task<UserUpdRS> UserUpdAsync(UserUpdRQ userUpdRQ)
		{
			var userUpdRS = new UserUpdRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("User Upd request process", LogLevel.Stats))
			{
				try
				{
					#region Retrieve the user
					var userId = Token.Retrieve(userUpdRQ.UserId);
					var user = await _dalUser.GetByUserIdAsync(userId).ConfigureAwait(false);
					if (user == null)
					{
						Core.Log.Verbose($"UserId  [{userUpdRQ.UserId}] does not exist.");
						userUpdRS.Status = ResponseStatus.Warning;
						userUpdRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"UserId  [{userUpdRQ.UserId}] does not exist." });
						userUpdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return userUpdRS;
					}
					//else if (!user.Admin)
					//{
					//	Core.Log.Verbose($"the user account [{user.Account}] is not an administrator.");
					//	userUpdRS.Status = ResponseStatus.Warning;
					//	userUpdRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "Wrong credentials" });
					//	userUpdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					//	return userUpdRS;
					//}
					#endregion

					var usr = await _dalUser.GetByUserIdAsync(userUpdRQ.Id);
					var response = await _dalUser.UpdateAsync(new Data.Entities.QRY.User
					{
						UserId = userUpdRQ.Id,
						Password = usr.Password,
						Account = userUpdRQ.Account,
						FirstName = userUpdRQ.FirstName,
						LastName = userUpdRQ.LastName,
						Admin = userUpdRQ.Admin,
						Status = userUpdRQ.Status
					}, user.Account).ConfigureAwait(false);

					if (response == 0)
					{
						userUpdRS.Status = ResponseStatus.Error;
						userUpdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = "Error updating user" });
					}
					else
						userUpdRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					userUpdRS.Status = ResponseStatus.Error;
					userUpdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					userUpdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return userUpdRS;
		}

		/// <summary>
		/// User Del
		/// </summary>
		/// <param name="userDelRQ"></param>
		/// <returns></returns>
		public async Task<UserDelRS> UserDelAsync(UserDelRQ userDelRQ)
		{
			var userDelRS = new UserDelRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("User Del request process", LogLevel.Stats))
			{
				try
				{
					#region Retrieve the user
					var userId = Token.Retrieve(userDelRQ.UserId);
					var user = await _dalUser.GetByUserIdAsync(userId).ConfigureAwait(false);
					if (user == null)
					{
						Core.Log.Verbose($"UserId  [{userDelRQ.UserId}] does not exist.");
						userDelRS.Status = ResponseStatus.Warning;
						userDelRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"UserId  [{userDelRQ.UserId}] does not exist." });
						userDelRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return userDelRS;
					}
					//else if (!user.Admin)
					//{
					//	Core.Log.Verbose($"the user account [{user.Account}] is not an administrator.");
					//	userDelRS.Status = ResponseStatus.Warning;
					//	userDelRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "Wrong credentials" });
					//	userDelRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					//	return userDelRS;
					//}
					#endregion

					var response = await _dalUser.DeleteAsync(userDelRQ.Id).ConfigureAwait(false);

					if (response == 0)
					{
						userDelRS.Status = ResponseStatus.Error;
						userDelRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = "Error deleting user" });
					}
					else
						userDelRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					userDelRS.Status = ResponseStatus.Error;
					userDelRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					userDelRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return userDelRS;
		}

		/// <summary>
		/// Set Password Add
		/// </summary>
		/// <param name="userSetPasswordRQ"></param>
		/// <returns></returns>
		public async Task<UserSetPasswordRS> UserSetPasswordAsync(UserSetPasswordRQ userSetPasswordRQ)
		{
			var userSetPasswordRS = new UserSetPasswordRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("User Add request process", LogLevel.Stats))
			{
				try
				{
					#region Retrieve the user
					var userId = Token.Retrieve(userSetPasswordRQ.UserId);
					var user = await _dalUser.GetByUserIdAsync(userId).ConfigureAwait(false);
					if (user == null)
					{
						Core.Log.Verbose($"UserId  [{userSetPasswordRQ.UserId}] does not exist.");
						userSetPasswordRS.Status = ResponseStatus.Warning;
						userSetPasswordRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"UserId  [{userSetPasswordRQ.UserId}] does not exist." });
						userSetPasswordRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return userSetPasswordRS;
					}
					//else if (!user.Admin)
					//{
					//	Core.Log.Verbose($"the user account [{user.Account}] is not an administrator.");
					//	userSetPasswordRS.Status = ResponseStatus.Warning;
					//	userSetPasswordRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "Wrong credentials" });
					//	userSetPasswordRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					//	return userSetPasswordRS;
					//}
					#endregion

					var usr = await _dalUser.GetByUserIdAsync(userSetPasswordRQ.Id);
					var password = Security.EncryptPassword(usr.UserId, userSetPasswordRQ.Password);
					usr.Password = password;

					var response = await _dalUser.UpdateAsync(usr, user.Account).ConfigureAwait(false);
					if (response == 0)
					{
						userSetPasswordRS.Status = ResponseStatus.Error;
						userSetPasswordRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = "Error when setting the password" });
					}
					else
						userSetPasswordRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					userSetPasswordRS.Status = ResponseStatus.Error;
					userSetPasswordRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					userSetPasswordRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return userSetPasswordRS;
		}
		#endregion

		#region User Authorizations
		/// <summary>
		/// User Authorizations GetById
		/// </summary>
		/// <param name="userAuthorizationGetByIdRQ"></param>
		/// <returns></returns>
		public async Task<UserAuthorizationGetByIdRS> UserAuthorizationGetByIdAsync(UserAuthorizationGetByIdRQ userAuthorizationGetByIdRQ)
		{
			var userAuthorizationGetByIdRS = new UserAuthorizationGetByIdRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Authorizations = null
			};

			using (var watch = Watch.Create("User Authorizations GetById request process", LogLevel.Stats))
			{
				try
				{
					#region Retrieve the user
					var userId = Token.Retrieve(userAuthorizationGetByIdRQ.UserId);
					var user = await _dalUser.GetByUserIdAsync(userId).ConfigureAwait(false);
					if (user == null)
					{
						Core.Log.Verbose($"UserId  [{userAuthorizationGetByIdRQ.UserId}] does not exist.");
						userAuthorizationGetByIdRS.Status = ResponseStatus.Warning;
						userAuthorizationGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"UserId  [{userAuthorizationGetByIdRQ.UserId}] does not exist." });
						userAuthorizationGetByIdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return userAuthorizationGetByIdRS;
					}
					#endregion

					userAuthorizationGetByIdRS.Authorizations = new List<Authorization>();
					foreach (var authorization in await _dalUserAuthorization.GetByUserIdAsync(userAuthorizationGetByIdRQ.Id).ConfigureAwait(false))
						userAuthorizationGetByIdRS.Authorizations.Add(new Authorization { Function = authorization.Function });

					userAuthorizationGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					userAuthorizationGetByIdRS.Status = ResponseStatus.Error;
					userAuthorizationGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					userAuthorizationGetByIdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return userAuthorizationGetByIdRS;
		}

		/// <summary>
		/// User Authorization Upd
		/// </summary>
		/// <param name="userAuthorizationUpdRQ"></param>
		/// <returns></returns>
		public async Task<UserAuthorizationUpdRS> UserAuthorizationUpdAsync(UserAuthorizationUpdRQ userAuthorizationUpdRQ)
		{
			var userAuthorizationUpdRS = new UserAuthorizationUpdRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("User Authorization Upd request process", LogLevel.Stats))
			{
				try
				{
					#region Retrieve the user
					var userId = Token.Retrieve(userAuthorizationUpdRQ.UserId);
					var user = await _dalUser.GetByUserIdAsync(userId).ConfigureAwait(false);
					if (user == null)
					{
						Core.Log.Verbose($"UserId  [{userAuthorizationUpdRQ.UserId}] does not exist.");
						userAuthorizationUpdRS.Status = ResponseStatus.Warning;
						userAuthorizationUpdRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = $"UserId  [{userAuthorizationUpdRQ.UserId}] does not exist." });
						userAuthorizationUpdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return userAuthorizationUpdRS;
					}
					#endregion

					var error = false;

					await _dalUserAuthorization.DeleteByUserIdAsync(userAuthorizationUpdRQ.Id).ConfigureAwait(false);
					foreach (var authorization in userAuthorizationUpdRQ.Authorizations)
					{
						var response = await _dalUserAuthorization.InsertAsync(new Data.Entities.QRY.UserAuthorization
						{
							User = new Data.Entities.QRY.User { UserId = userAuthorizationUpdRQ.Id },
							Function = authorization.Function
						}, user.Account).ConfigureAwait(false);

						if (response == 0)
						{
							error = true;
							userAuthorizationUpdRS.Status = ResponseStatus.Error;
							userAuthorizationUpdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = "Error creating user authorization" });
						}
					}

					if (!error)
						userAuthorizationUpdRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					userAuthorizationUpdRS.Status = ResponseStatus.Error;
					userAuthorizationUpdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					userAuthorizationUpdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return userAuthorizationUpdRS;
		}
		#endregion
	}
}
