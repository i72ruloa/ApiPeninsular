/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Concurrent;
using TWCore;
using Agsw.Peninsular.Data.Entities.QRY;
using Agsw.Peninsular.Data.Interfaces.QRY;

namespace Agsw.Peninsular.Business.QueryAnalyzer
{
	/// <summary>
	/// Token
	/// </summary>
	public class Token
	{
		private static Token _instance = null;
		private static readonly object _padlock = new object();
		private static readonly IDalUserSession _dalUserSession = Core.Injector.New<IDalUserSession>();

		/// <summary>
		/// Securities
		/// </summary>
		public ConcurrentDictionary<Guid, Guid> Securities { get; set; }

		/// <summary>
		/// Users
		/// </summary>
		public ConcurrentDictionary<Guid, Guid> Users { get; set; }

		private Token() { }

		/// <summary>
		/// GetInstance
		/// </summary>
		/// <returns></returns>
		public static Token GetInstance()
		{
			if (_instance == null)
			{
				lock (_padlock)
					if (_instance == null) CreateInstance();
			}
			return _instance;
		}

		/// <summary>
		/// 
		/// </summary>
		private static void CreateInstance()
		{
			_instance = new Token
			{
				Securities = new ConcurrentDictionary<Guid, Guid>(),
				Users = new ConcurrentDictionary<Guid, Guid>()
			};
		}

		/// <summary>
		/// Add
		/// </summary>
		/// <param name="userId"></param>
		/// <param name="securityId"></param>
		/// <returns></returns>
		public static bool Add(Guid securityId, Guid userId)
		{
			try
			{
				if (_instance == null)
				{
					lock (_padlock)
						if (_instance == null) CreateInstance();
				}

				TokenAdd(securityId, userId);

				return true;
			}
			catch (Exception ex)
			{
				Core.Log.Write(ex);
			}

			return false;
		}

		/// <summary>
		/// Retrieve
		/// </summary>
		/// <param name="securityId"></param>
		/// <returns></returns>
		public static Guid Retrieve(Guid securityId)
		{
			try
			{
				if (_instance == null)
				{
					lock (_padlock)
						if (_instance == null) CreateInstance();
				}

				if (_instance.Securities.ContainsKey(securityId))
					return _instance.Securities[securityId];
				else
				{
					UserSession userSession = null;
					lock (_padlock)
						userSession = _dalUserSession.GetBySecurityIdAsync(securityId).WaitAndResults();
					if (userSession != null)
					{
						TokenAdd(securityId, userSession.User.UserId);
						return userSession.User.UserId;
					}
				}
			}
			catch (Exception ex)
			{
				Core.Log.Write(ex);
			}

			return Guid.Empty;
		}

		private static void TokenAdd(Guid securityId, Guid userId)
		{
			if (_instance.Users.ContainsKey(userId))
			{
				_instance.Securities.TryRemove(_instance.Users[userId], out _);
				_instance.Users[userId] = securityId;
			}
			else
				_instance.Users.TryAdd(userId, securityId);

			_instance.Securities.TryAdd(securityId, userId);
		}
	}
}
