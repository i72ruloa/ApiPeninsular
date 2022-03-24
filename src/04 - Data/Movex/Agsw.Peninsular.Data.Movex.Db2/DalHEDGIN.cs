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
	public class DalHEDGIN : IDalHEDGIN
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalHEDGIN() { }

		public HEDGIN GetByConoDiviBonoCuno(decimal cono, string divi, string bono, string cuno)
		{
			var rows = new List<HEDGIN>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT HGCONO, HGDIVI, HGSTAT, HGBONO, HGCBNO, HGCOTY, HGCUNO, HGSMCD, HGSUNO, HGCLCD, HGFIDT, HGVCDT, HGFMDT, HGFDDT, HGFHDT, HGMEDI, HGITTY, HGCOQT, HGDWDT, HGMECU, HGMEZN, HGCOCU, HGCOZN, HGCBMQ, HGMEVC, HGLMCU, HGLMZN, HGLMPB, HGLMDL, HGCUCD, HGCRTP, HGARAT, HGPRMT, HGNOTA, HGPRTA, HGDTTA, HGDIVP, HGPRBA, HGSACD, HGSPUN, HGTEPY, HGESQT, HGIVQT, HGIVCU, HGIVZN, HGIVPB, HGRTCU, HGRTZN, HGBOCU, HGBOZN, HGRGDT, HGRGTM, HGLMDT, HGCHNO, HGCHID
                                FROM PDLBDTA.HEDGIN 
                                WHERE HGCONO = ? AND HGDIVI = ? AND HGBONO = ? AND HGCUNO = ?"
			};

			command.Parameters.AddWithValue("@Cono", cono);
			command.Parameters.AddWithValue("@Divi", divi);
			command.Parameters.AddWithValue("@Bono", bono);
			command.Parameters.AddWithValue("@Cuno", cuno);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new HEDGIN
				{
					HGCONO = reader.IsDBNull(0) == false ? reader.GetDecimal(0) : decimal.Zero,
					HGDIVI = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					HGSTAT = reader.IsDBNull(2) == false ? reader.GetString(2).Trim() : null,
					HGBONO = reader.IsDBNull(3) == false ? reader.GetString(3).Trim() : null,
					HGCBNO = reader.IsDBNull(4) == false ? reader.GetDecimal(4) : decimal.Zero,
					HGCOTY = reader.IsDBNull(5) == false ? reader.GetString(5).Trim() : null,
					HGCUNO = reader.IsDBNull(6) == false ? reader.GetString(6).Trim() : null,
					HGSMCD = reader.IsDBNull(7) == false ? reader.GetString(7).Trim() : null,
					HGSUNO = reader.IsDBNull(8) == false ? reader.GetString(8).Trim() : null,
					HGCLCD = reader.IsDBNull(9) == false ? reader.GetString(9).Trim() : null,
					HGFIDT = reader.IsDBNull(10) == false ? reader.GetDecimal(10) : decimal.Zero,
					HGVCDT = reader.IsDBNull(11) == false ? reader.GetDecimal(11) : decimal.Zero,
					HGFMDT = reader.IsDBNull(12) == false ? reader.GetDecimal(12) : decimal.Zero,
					HGFDDT = reader.IsDBNull(13) == false ? reader.GetDecimal(13) : decimal.Zero,
					HGFHDT = reader.IsDBNull(14) == false ? reader.GetDecimal(14) : decimal.Zero,
					HGMEDI = reader.IsDBNull(15) == false ? reader.GetDecimal(15) : decimal.Zero,
					HGITTY = reader.IsDBNull(16) == false ? reader.GetString(16).Trim() : null,
					HGCOQT = reader.IsDBNull(17) == false ? reader.GetDecimal(17) : decimal.Zero,
					HGDWDT = reader.IsDBNull(18) == false ? reader.GetDecimal(18) : decimal.Zero,
					HGMECU = reader.IsDBNull(19) == false ? reader.GetDecimal(19) : decimal.Zero,
					HGMEZN = reader.IsDBNull(20) == false ? reader.GetDecimal(20) : decimal.Zero,
					HGCOCU = reader.IsDBNull(21) == false ? reader.GetDecimal(21) : decimal.Zero,
					HGCOZN = reader.IsDBNull(22) == false ? reader.GetDecimal(22) : decimal.Zero,
					HGCBMQ = reader.IsDBNull(23) == false ? reader.GetDecimal(23) : decimal.Zero,
					HGMEVC = reader.IsDBNull(24) == false ? reader.GetDecimal(24) : decimal.Zero,
					HGLMCU = reader.IsDBNull(25) == false ? reader.GetDecimal(25) : decimal.Zero,
					HGLMZN = reader.IsDBNull(26) == false ? reader.GetDecimal(26) : decimal.Zero,
					HGLMPB = reader.IsDBNull(27) == false ? reader.GetDecimal(27) : decimal.Zero,
					HGLMDL = reader.IsDBNull(28) == false ? reader.GetDecimal(28) : decimal.Zero,
					HGCUCD = reader.IsDBNull(29) == false ? reader.GetString(29).Trim() : null,
					HGCRTP = reader.IsDBNull(30) == false ? reader.GetDecimal(30) : decimal.Zero,
					HGARAT = reader.IsDBNull(31) == false ? reader.GetDecimal(31) : decimal.Zero,
					HGPRMT = reader.IsDBNull(32) == false ? reader.GetDecimal(32) : decimal.Zero,
					HGNOTA = reader.IsDBNull(33) == false ? reader.GetDecimal(33) : decimal.Zero,
					HGPRTA = reader.IsDBNull(34) == false ? reader.GetDecimal(34) : decimal.Zero,
					HGDTTA = reader.IsDBNull(35) == false ? reader.GetDecimal(35) : decimal.Zero,
					HGDIVP = reader.IsDBNull(36) == false ? reader.GetDecimal(36) : decimal.Zero,
					HGPRBA = reader.IsDBNull(37) == false ? reader.GetDecimal(37) : decimal.Zero,
					HGSACD = reader.IsDBNull(38) == false ? reader.GetDecimal(38) : decimal.Zero,
					HGSPUN = reader.IsDBNull(39) == false ? reader.GetString(39).Trim() : null,
					HGTEPY = reader.IsDBNull(40) == false ? reader.GetString(40).Trim() : null,
					HGESQT = reader.IsDBNull(41) == false ? reader.GetDecimal(41) : decimal.Zero,
					HGIVQT = reader.IsDBNull(42) == false ? reader.GetDecimal(42) : decimal.Zero,
					HGIVCU = reader.IsDBNull(43) == false ? reader.GetDecimal(43) : decimal.Zero,
					HGIVZN = reader.IsDBNull(44) == false ? reader.GetDecimal(44) : decimal.Zero,
					HGIVPB = reader.IsDBNull(45) == false ? reader.GetDecimal(45) : decimal.Zero,
					HGRTCU = reader.IsDBNull(46) == false ? reader.GetDecimal(46) : decimal.Zero,
					HGRTZN = reader.IsDBNull(47) == false ? reader.GetDecimal(47) : decimal.Zero,
					HGBOCU = reader.IsDBNull(48) == false ? reader.GetString(48).Trim() : null,
					HGBOZN = reader.IsDBNull(49) == false ? reader.GetString(49).Trim() : null,
					HGRGDT = reader.IsDBNull(50) == false ? reader.GetDecimal(50) : decimal.Zero,
					HGRGTM = reader.IsDBNull(51) == false ? reader.GetDecimal(51) : decimal.Zero,
					HGLMDT = reader.IsDBNull(52) == false ? reader.GetDecimal(52) : decimal.Zero,
					HGCHNO = reader.IsDBNull(53) == false ? reader.GetDecimal(53) : decimal.Zero,
					HGCHID = reader.IsDBNull(54) == false ? reader.GetString(54).Trim() : null
				});
			}

			connection.Close();

			return rows.FirstOrDefault();
		}
	}
}
