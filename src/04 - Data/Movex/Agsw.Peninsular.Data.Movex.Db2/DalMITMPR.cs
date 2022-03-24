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
	public class DalMITMPR : IDalMITMPR
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalMITMPR() { }

		public MITMPR GetByConoItno(decimal cono, string itno)
		{
			var rows = new List<MITMPR>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT MMCONO, MMITNO, MMSUNO, MMPUPR, MMPUCD, MMCUCD, MMPPDT, MMSAPR, MMSTUN, MMSACD, MMCUCS, MMSPDT, MMDIGI, MMBGRP, MMPRVG, MMFRE3, MMFRE4, MMEACD, MMOTDI, MMBOGR, MMPRGR, MMLAMA, MMACHK, MMBPEY, MMSPUN, MMSPUC, MMALUN, MMRGDT, MMRGTM, MMLMDT, MMCHNO, MMCHID
                                FROM MVXBDTA.MITMPR 
                                WHERE MMCONO = ? AND MMITNO = ?"
			};

			command.Parameters.AddWithValue("@Cono", cono);
			command.Parameters.AddWithValue("@Itno", itno);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new MITMPR
				{
					MMCONO = reader.IsDBNull(0) == false ? reader.GetDecimal(0) : decimal.Zero,
					MMITNO = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					MMSUNO = reader.IsDBNull(2) == false ? reader.GetString(2).Trim() : null,
					MMPUPR = reader.IsDBNull(3) == false ? reader.GetDecimal(3) : decimal.Zero,
					MMPUCD = reader.IsDBNull(4) == false ? reader.GetDecimal(4) : decimal.Zero,
					MMCUCD = reader.IsDBNull(5) == false ? reader.GetString(5).Trim() : null,
					MMPPDT = reader.IsDBNull(6) == false ? reader.GetDecimal(6) : decimal.Zero,
					MMSAPR = reader.IsDBNull(7) == false ? reader.GetDecimal(7) : decimal.Zero,
					MMSTUN = reader.IsDBNull(8) == false ? reader.GetString(8).Trim() : null,
					MMSACD = reader.IsDBNull(9) == false ? reader.GetDecimal(9) : decimal.Zero,
					MMCUCS = reader.IsDBNull(10) == false ? reader.GetString(10).Trim() : null,
					MMSPDT = reader.IsDBNull(11) == false ? reader.GetDecimal(11) : decimal.Zero,
					MMDIGI = reader.IsDBNull(12) == false ? reader.GetString(12).Trim() : null,
					MMBGRP = reader.IsDBNull(13) == false ? reader.GetString(13).Trim() : null,
					MMPRVG = reader.IsDBNull(14) == false ? reader.GetString(14).Trim() : null,
					MMFRE3 = reader.IsDBNull(15) == false ? reader.GetString(15).Trim() : null,
					MMFRE4 = reader.IsDBNull(16) == false ? reader.GetString(16).Trim() : null,
					MMEACD = reader.IsDBNull(17) == false ? reader.GetDecimal(17) : decimal.Zero,
					MMOTDI = reader.IsDBNull(18) == false ? reader.GetDecimal(18) : decimal.Zero,
					MMBOGR = reader.IsDBNull(19) == false ? reader.GetDecimal(19) : decimal.Zero,
					MMPRGR = reader.IsDBNull(20) == false ? reader.GetDecimal(20) : decimal.Zero,
					MMLAMA = reader.IsDBNull(21) == false ? reader.GetDecimal(21) : decimal.Zero,
					MMACHK = reader.IsDBNull(22) == false ? reader.GetDecimal(22) : decimal.Zero,
					MMBPEY = reader.IsDBNull(23) == false ? reader.GetDecimal(23) : decimal.Zero,
					MMSPUN = reader.IsDBNull(24) == false ? reader.GetString(24).Trim() : null,
					MMSPUC = reader.IsDBNull(25) == false ? reader.GetDecimal(25) : decimal.Zero,
					MMALUN = reader.IsDBNull(26) == false ? reader.GetString(26).Trim() : null,
					MMRGDT = reader.IsDBNull(27) == false ? reader.GetDecimal(27) : decimal.Zero,
					MMRGTM = reader.IsDBNull(28) == false ? reader.GetDecimal(28) : decimal.Zero,
					MMLMDT = reader.IsDBNull(29) == false ? reader.GetDecimal(29) : decimal.Zero,
					MMCHNO = reader.IsDBNull(30) == false ? reader.GetDecimal(30) : decimal.Zero,
					MMCHID = reader.IsDBNull(31) == false ? reader.GetString(31).Trim() : null
				});
			}

			connection.Close();

			return rows.FirstOrDefault();
		}
	}
}
