/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Threading.Tasks;
using TWCore;
using TWCore.Data;
using Agsw.Peninsular.Data.Entities;
using Agsw.Peninsular.Data.Interfaces;

namespace Agsw.Peninsular.Data.SqlServer
{
	public class DalStorage : BackendDbDal, IDalStorage
    {
        #region Sync Methods
        public Storage Get()
            => Data.SelectElement("sp_ENV_STORAGES_Get", FillEntity);

		public Storage IncreaseVersion()
			=> Data.SelectElement("sp_ENV_STORAGES_IncreaseVersion", FillEntity);
        #endregion

        #region Async Methods
        public Task<Storage> GetAsync()
            => DataAsync.SelectElementAsync("sp_ENV_STORAGES_Get", FillEntity);

		public Task<Storage> IncreaseVersionAsync()
			=> DataAsync.SelectElementAsync("sp_ENV_STORAGES_IncreaseVersion", FillEntity);
        #endregion

        #region Private Methods
        private static Storage FillEntity(EntityBinder binder, object[] rowValues)
        {
            var storage = binder.Bind<Storage>(rowValues);
            return storage;
        }
        #endregion
    }
}
