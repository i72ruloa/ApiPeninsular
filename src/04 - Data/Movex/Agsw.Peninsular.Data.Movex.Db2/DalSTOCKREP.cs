/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.Linq;
using TWCore;
using Agsw.Peninsular.Data.Movex.Entities;
using Agsw.Peninsular.Data.Movex.Interfaces;

namespace Agsw.Peninsular.Data.Movex.Db2
{
	public class DalSTOCKREP : IDalSTOCKREP
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalSTOCKREP() { }

		public List<STOCKREP> GetByConoWhlo(decimal cono, string whlo)
		{
			var rows = new List<STOCKREP>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT M9ITNO AS ARTICULO, MM.MMITDS AS DESCR , M9FANO AS STOCK 
								FROM MVXBDTA.MITFAC00 AS M9  LEFT JOIN 
								MVXBDTA.MITMAS00 AS MM ON 
								M9.M9ITNO = MM.MMITNO  AND
								M9.M9CONO = MM.MMCONO
							WHERE M9FACI = ? AND M9FANO > 0 AND M9CONO= ?"
			};

			command.CommandTimeout = 120000;
			command.Parameters.AddWithValue("@Whlo", whlo);
			command.Parameters.AddWithValue("@Cono", cono);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new STOCKREP
				{
					ARTICULO = reader.IsDBNull(1) == false ? reader.GetString(0).Trim() : null,
					DES_ARTICULO = reader.IsDBNull(2) == false ? reader.GetString(1).Trim() : null,
					UNIDADES = reader.IsDBNull(36) == false ? reader.GetDecimal(2) : decimal.Zero,

				});
			}

			connection.Close();

			return rows;
		}

	}
}
