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
using Agsw.ErpPeninsular.Data.Entities;
using Agsw.ErpPeninsular.Data.Interfaces;

namespace Agsw.ErpPeninsular.Data.SqlServer
{
	public class DalColada : ErpPeninsularDbDal, IDalColada
	{
		#region Sync Methods
		public IEnumerable<Colada> GetByColada(string colada)
			=> Data.SelectElements("sp_COLADAS_GetByColada", new { Colada = colada }, FillEntity);
		#endregion

		#region Async Methods
		public Task<IEnumerable<Colada>> GetByColadaAsync(string colada)
			=> DataAsync.SelectElementsAsync("sp_COLADAS_GetByColada", new { Colada = colada }, FillEntity);
		#endregion

		#region Private Methods
		private static Colada FillEntity(EntityBinder binder, object[] rowValues)
		{
			var colada = binder.Bind<Colada>(rowValues);
			return colada;
		}
		#endregion
	}
}
