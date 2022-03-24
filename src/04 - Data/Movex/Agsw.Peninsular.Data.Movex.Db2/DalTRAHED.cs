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
	public class DalTRAHED : IDalTRAHED
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalTRAHED() { }

		public TRAHED GetByConoDiviTrnoCuno(decimal cono, string divi, string trno, string cuno)
		{
			var rows = new List<TRAHED>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT THCONO, THDIVI, THSTAT, THTRNO, THCUNO, THSMCD, THCUCD, THCRTP, THPRBA, THSACD, THSPUN, THPACU, THATQT, THATDT, THRGDT, THRGTM, THLMDT, THCHNO, THCHID
                                FROM PDLBDTA.TRAHED 
                                WHERE THCONO = ? AND THDIVI = ? AND THTRNO = ? AND THCUNO = ?"
			};

			command.Parameters.AddWithValue("@Cono", cono);
			command.Parameters.AddWithValue("@Divi", divi);
			command.Parameters.AddWithValue("@Trno", trno);
			command.Parameters.AddWithValue("@Cuno", cuno);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new TRAHED
				{
					THCONO = reader.IsDBNull(0) == false ? reader.GetDecimal(0) : decimal.Zero,
					THDIVI = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					THSTAT = reader.IsDBNull(2) == false ? reader.GetString(2).Trim() : null,
					THTRNO = reader.IsDBNull(3) == false ? reader.GetString(3).Trim() : null,
					THCUNO = reader.IsDBNull(4) == false ? reader.GetString(4).Trim() : null,
					THSMCD = reader.IsDBNull(5) == false ? reader.GetString(5).Trim() : null,
					THCUCD = reader.IsDBNull(6) == false ? reader.GetString(6).Trim() : null,
					THCRTP = reader.IsDBNull(7) == false ? reader.GetDecimal(7) : decimal.Zero,
					THPRBA = reader.IsDBNull(8) == false ? reader.GetDecimal(8) : decimal.Zero,
					THSACD = reader.IsDBNull(9) == false ? reader.GetDecimal(9) : decimal.Zero,
					THSPUN = reader.IsDBNull(10) == false ? reader.GetString(10).Trim() : null,
					THPACU = reader.IsDBNull(11) == false ? reader.GetDecimal(11) : decimal.Zero,
					THATQT = reader.IsDBNull(12) == false ? reader.GetDecimal(12) : decimal.Zero,
					THATDT = reader.IsDBNull(13) == false ? reader.GetDecimal(13) : decimal.Zero,
					THRGDT = reader.IsDBNull(14) == false ? reader.GetDecimal(14) : decimal.Zero,
					THRGTM = reader.IsDBNull(15) == false ? reader.GetDecimal(15) : decimal.Zero,
					THLMDT = reader.IsDBNull(16) == false ? reader.GetDecimal(16) : decimal.Zero,
					THCHNO = reader.IsDBNull(17) == false ? reader.GetDecimal(17) : decimal.Zero,
					THCHID = reader.IsDBNull(18) == false ? reader.GetString(18).Trim() : null,
				});
			}

			connection.Close();

			return rows.FirstOrDefault();
		}
	}
}
