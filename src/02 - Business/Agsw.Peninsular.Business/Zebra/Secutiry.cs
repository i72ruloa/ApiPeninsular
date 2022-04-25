/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using TWCore;
using TWCore.Diagnostics.Log;
using Agsw.Peninsular.Models.Enums;
using Agsw.Peninsular.Models;
using Agsw.Peninsular.Models.Zebra.Login;
using Agsw.RawMaterials.Data.Interfaces;
// ReSharper disable UnusedMember.Global

namespace Agsw.Peninsular.Business.Zebra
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
		public const string Sufix = "{4EFA55CD-9E31-49A6-8C24-ED972141E6F0}";
		private readonly IDalZebraUser _dalZebraUser = Core.Injector.New<IDalZebraUser>();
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
					var user = await _dalZebraUser.GetByAccountAsync(loginRQ.Account.Trim()).ConfigureAwait(false);
					if (user == null)
					{
						Core.Log.Verbose($"User account [{loginRQ.Account}] does not exist.");
						loginRS.Status = ResponseStatus.Warning;
						loginRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "Wrong credentials" });
						loginRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return loginRS;
					}
					else if (user.Status != ZebraUserStatus.Enabled)
					{
						loginRS.Status = ResponseStatus.Warning;
						switch (user.Status)
						{
							case ZebraUserStatus.Disabled:
								Core.Log.Verbose($"User account [{loginRQ.Account}] deactivated state.");
								loginRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "The user is in a deactivated state." });
								break;
							case ZebraUserStatus.Locked:
								Core.Log.Verbose($"User account [{loginRQ.Account}] locked status.");
								loginRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "The user is in locked status." });
								break;
						}
						loginRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return loginRS;
					}
					#endregion

					#region Encrypt password
					//var password = EncryptPassword(user.Id, loginRQ.Password);
					var password = loginRQ.Password;
					#endregion

					#region Password check
					if (user.Password != password)
					{
						Core.Log.Verbose($"Incorrect [{loginRQ.Account}] user account password. UserId: {user.Id}");
						loginRS.Status = ResponseStatus.Warning;
						loginRS.Messages.Add(new Message { Category = MessageCategory.Warning, Text = "Wrong credentials" });
						loginRS.ResponseTime = watch.GlobalElapsedMilliseconds;
						return loginRS;
					}
					else
						Core.Log.Verbose($"Successful login for the user account [{loginRQ.Account}]. UserId: {user.Id}");
					#endregion

					#region Mapping fields
					loginRS.User = new User
					{
						Id = user.Id,
						Account = user.Account,
						Name = $"{user.Firstname} {user.Lastname}"
					};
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
