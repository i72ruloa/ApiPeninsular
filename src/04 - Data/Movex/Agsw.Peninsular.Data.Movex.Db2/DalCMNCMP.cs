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
	public class DalCMNCMP : IDalCMNCMP
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalCMNCMP() { }

		public CMNCMP GetByCono(decimal cono)
		{
			var rows = new List<CMNCMP>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT JICONO, JITX40, JIMNVR, JIDFMN, JIMNMN, JISTMN, JICMTP, JICCUC, JICCRT, JILL01, JILL02, JILL03, JILL04, JILL05, JILL06, JILL07, JILL08, JILL09, JILL10, JITXID, JIRGDT, JIRGTM, JILMDT, JICHNO, JICHID
                                FROM MVXBENV.CMNCMP 
                                WHERE JICONO = ?"
			};

			command.Parameters.AddWithValue("@Cono", cono);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new CMNCMP
				{
					JICONO = reader.IsDBNull(0) == false ? reader.GetDecimal(0) : decimal.Zero,
					JITX40 = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					JIMNVR = reader.IsDBNull(2) == false ? reader.GetString(2).Trim() : null,
					JIDFMN = reader.IsDBNull(3) == false ? reader.GetString(3).Trim() : null,
					JIMNMN = reader.IsDBNull(4) == false ? reader.GetDecimal(4) : decimal.Zero,
					JISTMN = reader.IsDBNull(5) == false ? reader.GetString(5).Trim() : null,
					JICMTP = reader.IsDBNull(6) == false ? reader.GetDecimal(6) : decimal.Zero,
					JICCUC = reader.IsDBNull(7) == false ? reader.GetString(7).Trim() : null,
					JICCRT = reader.IsDBNull(8) == false ? reader.GetDecimal(8) : decimal.Zero,
					JILL01 = reader.IsDBNull(9) == false ? reader.GetString(9).Trim() : null,
					JILL02 = reader.IsDBNull(10) == false ? reader.GetString(10).Trim() : null,
					JILL03 = reader.IsDBNull(11) == false ? reader.GetString(11).Trim() : null,
					JILL04 = reader.IsDBNull(12) == false ? reader.GetString(12).Trim() : null,
					JILL05 = reader.IsDBNull(13) == false ? reader.GetString(13).Trim() : null,
					JILL06 = reader.IsDBNull(14) == false ? reader.GetString(14).Trim() : null,
					JILL07 = reader.IsDBNull(15) == false ? reader.GetString(15).Trim() : null,
					JILL08 = reader.IsDBNull(16) == false ? reader.GetString(16).Trim() : null,
					JILL09 = reader.IsDBNull(17) == false ? reader.GetString(17).Trim() : null,
					JILL10 = reader.IsDBNull(18) == false ? reader.GetString(18).Trim() : null,
					JITXID = reader.IsDBNull(19) == false ? reader.GetDecimal(19) : decimal.Zero,
					JIRGDT = reader.IsDBNull(20) == false ? reader.GetDecimal(20) : decimal.Zero,
					JIRGTM = reader.IsDBNull(21) == false ? reader.GetDecimal(21) : decimal.Zero,
					JILMDT = reader.IsDBNull(22) == false ? reader.GetDecimal(22) : decimal.Zero,
					JICHNO = reader.IsDBNull(23) == false ? reader.GetDecimal(23) : decimal.Zero,
					JICHID = reader.IsDBNull(24) == false ? reader.GetString(24).Trim() : null
				});
			}

			connection.Close();

			return rows.FirstOrDefault();
		}
	}
}
