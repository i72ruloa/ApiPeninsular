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
	public class DalPICKING : IDalPICKING
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalPICKING() { }

		public List<PICKING> GetByConoWhlo(decimal cono, string whlo)
		{
			var rows = new List<PICKING>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT MQCONO, OADIVI, OACUNO, OKCUNM, OBORNO, MQRIDI, MQPLSX, OBPONR, MQITNO, MMFUDS, MMCFI2, MQWHLO, MQWHSL, MQBANO, LMBREF, MQALQT
								FROM MVXBDTA.MITALO
									 LEFT OUTER JOIN MVXBDTA.MILOMA ON LMCONO = MQCONO AND LMITNO = MQITNO AND LMBANO = MQBANO
									 LEFT OUTER JOIN MVXBDTA.OOLINE ON OBCONO = MQCONO AND OBORNO = MQRIDN AND OBPONR * 100 = MQRIDL
									 LEFT OUTER JOIN MVXBDTA.OOHEAD ON OACONO = MQCONO AND OAORNO = MQRIDN
									 LEFT OUTER JOIN MVXBDTA.OCUSMA ON OKCONO = MQCONO AND OKCUNO = OACUNO
									 LEFT OUTER JOIN MVXBDTA.MITMAS ON MMCONO = MQCONO AND MMITNO = MQITNO
									 LEFT OUTER JOIN MVXBDTA.MITLOC ON MLCONO = MQCONO AND MLWHLO = MQWHLO AND MLWHSL = MQWHSL AND MLITNO = MQITNO AND MLBANO = MQBANO
								WHERE MQCONO = ?
								  AND MQWHLO = ?
								  AND MQTTYP = 31
								  AND MQSTAT = '05'
								  AND MLCONO IS NOT NULL
								ORDER BY OACUNO, OKCUNM, MQRIDI, MQPLSX, OBPONR, OBPONR"
			};

			command.CommandTimeout = 120000;
			command.Parameters.AddWithValue("@Cono", cono);
			command.Parameters.AddWithValue("@Whlo", whlo);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new PICKING
				{
					CONO = reader.IsDBNull(0) == false ? reader.GetDecimal(0) : decimal.Zero,
					DIVI = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					CUNO = reader.IsDBNull(2) == false ? reader.GetString(2).Trim() : null,
					CUNM = reader.IsDBNull(3) == false ? reader.GetString(3).Trim() : null,
					ORNO = reader.IsDBNull(4) == false ? reader.GetString(4).Trim() : null,
					RIDI = reader.IsDBNull(5) == false ? reader.GetDecimal(5) : decimal.Zero,
					PLSX = reader.IsDBNull(6) == false ? reader.GetDecimal(6) : decimal.Zero,
					PONR = reader.IsDBNull(7) == false ? reader.GetDecimal(7) : decimal.Zero,
					ITNO = reader.IsDBNull(8) == false ? reader.GetString(8).Trim() : null,
					FUDS = reader.IsDBNull(9) == false ? reader.GetString(9).Trim() : null,
					MEDI = reader.IsDBNull(10) == false ? reader.GetDecimal(10) : decimal.Zero,
					WHLO = reader.IsDBNull(11) == false ? reader.GetString(11).Trim() : null,
					WHSL = reader.IsDBNull(12) == false ? reader.GetString(12).Trim() : null,
					BANO = reader.IsDBNull(13) == false ? reader.GetString(13).Trim() : null,
					COLA = reader.IsDBNull(14) == false ? reader.GetString(14).Trim() : null,
					ALQT = reader.IsDBNull(15) == false ? reader.GetDecimal(15) : decimal.Zero
				});
			}

			connection.Close();

			return rows;
		}
	}
}
