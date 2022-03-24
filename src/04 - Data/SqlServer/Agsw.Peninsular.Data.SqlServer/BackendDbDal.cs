/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using TWCore.Data;
using TWCore.Data.SqlServer;

namespace Agsw.Peninsular.Data.SqlServer
{
    public abstract class BackendDbDal : EntityDal
    {
        protected override IDataAccess OnGetDataAccess(EntityDalSettings settings)
            => new SqlServerDataAccess(Settings.ConnectionString, settings.QueryType);

        protected override IDataAccessAsync OnGetDataAccessAsync(EntityDalSettings settings)
            => new SqlServerDataAccess(Settings.ConnectionString, settings.QueryType);

        protected override EntityDalSettings OnGetSettings()
            => new BackendDbDalSettings();
    }


    public class BackendDbDalSettings : EntityDalSettings
    {
        public BackendDbDalSettings()
        {
            //Este ConnectionString puede configurarse usando el settings con el key:  BackendDbDal.ConnectionString
            //ConnectionString = "Data Source=10.10.1.50;Initial Catalog=MRFLY_MIDDLE;User Id=MRFLY_SVC;Password=mISTERfLY13;Pooling=True";
            QueryType = DataAccessType.StoredProcedure;
        }
    }

    public class BackendDbDalRegister : DalRegister { }

}
