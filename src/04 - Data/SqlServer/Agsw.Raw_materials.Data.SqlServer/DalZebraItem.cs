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
	public class DalZebraItem : RawMaterialsDbDal, IDalZebraItem
	{
		#region Sync Methods
		public IEnumerable<ZebraItem> GetAll()
			=> Data.SelectElements("sp_zebra_items_GetAll", FillEntity);

		public ZebraItem GetByItno(string itno)
			=> Data.SelectElement("sp_zebra_items_GetByItno", new { Itno = itno }, FillEntity);

		public int Insert(ZebraItem entity)
			=> Data.ExecuteNonQuery("sp_zebra_items_Ins", GetParameters(entity));

		public int Update(ZebraItem entity)
			=> Data.ExecuteNonQuery("sp_zebra_items_Upd", GetParameters(entity));

		public int Delete(string itno)
			=> Data.ExecuteNonQuery("sp_zebra_items_Del", new { Itno = itno });
		#endregion

		#region Async Methods
		public Task<IEnumerable<ZebraItem>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_zebra_items_GetAll", FillEntity);

		public Task<ZebraItem> GetByItnoAsync(string itno)
			=> DataAsync.SelectElementAsync("sp_zebra_items_GetByItno", new { Itno = itno }, FillEntity);

		public Task<int> InsertAsync(ZebraItem entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_items_Ins", GetParameters(entity));

		public Task<int> UpdateAsync(ZebraItem entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_items_Upd", GetParameters(entity));

		public Task<int> DeleteAsync(string itno)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_items_Del", new { Itno = itno });
		#endregion

		#region Private Methods
		private static ZebraItem FillEntity(EntityBinder binder, object[] rowValues)
		{
			var zebraItem = binder.Bind<ZebraItem>(rowValues);
			return zebraItem;
		}
		private static Dictionary<string, object> GetParameters(ZebraItem entity)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");

			var param = new Dictionary<string, object>
			{
				["@Itno"] = entity.Itno,
				["@Fuds"] = entity.Fuds
			};

			return param;
		}
		#endregion
	}
}
