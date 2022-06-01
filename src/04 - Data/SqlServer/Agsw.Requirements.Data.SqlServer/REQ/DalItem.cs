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
using Agsw.Requirements.Data.Entities.REQ;
using Agsw.Requirements.Data.Interfaces.REQ;

namespace Agsw.Requirements.Data.SqlServer.REQ
{
	public class DalItem : RequirementsDbDal, IDalItem
	{
		#region Sync Methods
		public IEnumerable<Item> GetAll()
			=> Data.SelectElements("sp_REQ_ITEMS_GetAll", FillEntity);

		public Item GetByArticulo(string articulo)
			=> Data.SelectElement("sp_REQ_ITEMS_GetByArticulo", new { Articulo = articulo }, FillEntity);

		public int Insert(Item entity, string user)
			=> Data.ExecuteNonQuery("sp_REQ_ITEMS_Ins", GetParameters(entity, user, "Insert"));

		public int Update(Item entity, string user)
			=> Data.ExecuteNonQuery("sp_REQ_ITEMS_Upd", GetParameters(entity, user, "Update"));

		public int Delete(string articulo)
			=> Data.ExecuteNonQuery("sp_REQ_ITEMS_Del", new { Articulo = articulo });
		#endregion

		#region Async Methods
		public Task<IEnumerable<Item>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_REQ_ITEMS_GetAll", FillEntity);

		public Task<Item> GetByArticuloAsync(string articulo)
			=> DataAsync.SelectElementAsync("sp_REQ_ITEMS_GetByArticulo", new { Articulo = articulo }, FillEntity);

		public Task<int> InsertAsync(Item entity, string user)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_ITEMS_Ins", GetParameters(entity, user, "Insert"));

		public Task<int> UpdateAsync(Item entity, string user)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_ITEMS_Upd", GetParameters(entity, user, "Update"));

		public Task<int> DeleteAsync(string articulo)
			=> DataAsync.ExecuteNonQueryAsync("sp_REQ_ITEMS_Del", new { Articulo = articulo });
		#endregion

		#region Private Methods
		private static Item FillEntity(EntityBinder binder, object[] rowValues)
		{
			var item = binder.Bind<Item>(rowValues);
			return item;
		}
		private static Dictionary<string, object> GetParameters(Item entity, string user, string transaction)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");
			Ensure.ArgumentNotNull(user, "The item can't be null");
			Ensure.ArgumentNotNull(transaction, "The transaction can't be null");

			var param = new Dictionary<string, object>
			{
				["@Articulo"] = entity.Articulo,
				["@Nombre"] = entity.Nombre,
				["@Descripcion"] = entity.Descripcion,
				["@Tipo"] = entity.Tipo,
				["@Forma"] = entity.Forma,
				["@Norma"] = entity.Norma,
				["@Dimension"] = entity.Dimension,
				["@AleacionInterna"] = entity.AleacionInterna,
				["@Aleacion"] = entity.Aleacion,
				["@Largo"] = entity.Largo,
				["@Decapado"] = entity.Decapado,
				["@Revenido"] = entity.Revenido,
				["@Terminacion"] = entity.Terminacion,
				["@Familia"] = entity.Familia
			};

			switch (transaction)
			{
				case "Insert":
					param.Add("CreatedUser", user);
					break;
				case "Update":
					param.Add("UpdatedUser", user);
					break;
			}

			return param;
		}
		#endregion
	}
}
