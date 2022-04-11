/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TWCore;
using TWCore.Data;
using Agsw.RawMaterials.Data.Entities;
using Agsw.RawMaterials.Data.Interfaces;

namespace Agsw.RawMaterials.Data.SqlServer
{
	public class DalZebraEntry : RawMaterialsDbDal, IDalZebraEntry
	{
		#region Sync Methods
		public IEnumerable<ZebraEntry> GetAll()
			=> Data.SelectElements("sp_zebra_entries_GetType11", FillEntity);
		#endregion

		#region Async Methods
		public Task<IEnumerable<ZebraEntry>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_zebra_entries_GetType11", FillEntity);
		#endregion

		#region Private Methods
		private static ZebraEntry FillEntity(EntityBinder binder, object[] rowValues)
		{
			var zebraEntry = binder.Bind<ZebraEntry>(rowValues);
			return zebraEntry;
		}
		#endregion
	}
}
