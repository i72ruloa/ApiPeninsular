/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Linq;
using TWCore.Data.Cache;
using Agsw.Peninsular.Data.Entities.QRY;
using Agsw.Peninsular.Data.Interfaces.QRY;

namespace Agsw.Peninsular.Storages.Caches
{
    public class CachedDalUser : CachedDal<Guid, string, User, IDalUser>, ICachedDalUser
    {
        public override void Load()
        {
			All = Dal.GetAll().ToArray();
		}

        #region ICachedDalUser
        public User[] GetAll()
        {
            return All;
        }

        public User GetByUserId(Guid userId)
        {
            return Cache.GetOrAdd(userId, mUserId =>
            {
                return (from user in All
                        where user.UserId == mUserId
						select user).ToArray();
            }).FirstOrDefault();
        }

		public User GetByAccount(string account)
		{
			return Cache2.GetOrAdd(account, mAccount =>
			{
				return (from user in All
						where user.Account == mAccount
						select user).ToArray();
			}).FirstOrDefault();
		}
        #endregion
    }
}
