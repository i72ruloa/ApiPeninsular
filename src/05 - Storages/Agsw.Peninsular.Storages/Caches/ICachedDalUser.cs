/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using TWCore.Data.Cache;
using Agsw.Peninsular.Data.Entities.QRY;
// ReSharper disable UnusedMemberInSuper.Global
// ReSharper disable UnusedMember.Global

namespace Agsw.Peninsular.Storages.Caches
{
    public interface ICachedDalUser : ICachedDal
    {
		User[] GetAll();
		User GetByUserId(Guid UserId);
		User GetByAccount(string account);

	}
}
