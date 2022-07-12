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
				CommandText = @"SELECT MQCONO, OADIVI, OACUNO, OKCUNM, MQRIDN, OBPONR, MQITNO, MMFUDS, MMCFI2, MQWHLO, MQWHSL, MQBANO, LMBREF, MQALQT
								FROM MVXBDTA.MITALO
                                     LEFT OUTER JOIN MVXBDTA.MILOMA ON LMCONO = MQCONO AND LMITNO = MQITNO AND LMBANO = MQBANO
                                     LEFT OUTER JOIN MVXBDTA.OOLINE ON OBCONO = MQCONO AND OBORNO = MQRIDN AND OBPONR * 100 = MQRIDL
                                     LEFT OUTER JOIN MVXBDTA.OOHEAD ON OACONO = MQCONO AND OAORNO = MQRIDN
                                     LEFT OUTER JOIN MVXBDTA.OCUSMA ON OKCONO = MQCONO AND OKCUNO = OACUNO
                                     LEFT OUTER JOIN MVXBDTA.MITMAS ON MMCONO = MQCONO AND MMITNO = MQITNO
								WHERE MQCONO = ?
								  AND MQWHLO = ?
								  AND MQTTYP = 31
								  AND MQSTAT = '05'
								ORDER BY OACUNO, OKCUNM, MQRIDN, OBPONR"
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
					PONR = reader.IsDBNull(5) == false ? reader.GetDecimal(5) : decimal.Zero,
					ITNO = reader.IsDBNull(6) == false ? reader.GetString(6).Trim() : null,
					FUDS = reader.IsDBNull(7) == false ? reader.GetString(7).Trim() : null,
					MEDI = reader.IsDBNull(8) == false ? reader.GetDecimal(8) : decimal.Zero,
					WHLO = reader.IsDBNull(9) == false ? reader.GetString(9).Trim() : null,
					WHSL = reader.IsDBNull(10) == false ? reader.GetString(10).Trim() : null,
					BANO = reader.IsDBNull(11) == false ? reader.GetString(11).Trim() : null,
					COLA = reader.IsDBNull(12) == false ? reader.GetString(12).Trim() : null,
					ALQT = reader.IsDBNull(13) == false ? reader.GetDecimal(13) : decimal.Zero
				});
			}

			connection.Close();

			return rows;
		}

		public PICKING GetByConoWhloBano(decimal cono, string whlo, string bano)
		{
			var rows = new List<PICKING>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT MQCONO, OADIVI, OACUNO, OKCUNM, MQRIDN, OBORNO, OBPONR, MQITNO, MMFUDS, MMCFI2, MQWHLO, MQWHSL, MQBANO, MQALQT
								FROM MVXBDTA.MITALO
                                     LEFT OUTER JOIN MVXBDTA.OOLINE ON OBCONO = MQCONO AND OBORNO = MQRIDN AND OBPONR * 100 = MQRIDL
                                     LEFT OUTER JOIN MVXBDTA.OOHEAD ON OACONO = MQCONO AND OAORNO = MQRIDN
                                     LEFT OUTER JOIN MVXBDTA.OCUSMA ON OKCONO = MQCONO AND OKCUNO = OACUNO
                                     LEFT OUTER JOIN MVXBDTA.MITMAS ON MMCONO = MQCONO AND MMITNO = MQITNO
								WHERE MQCONO = ?
								  AND MQWHLO = ?
								  AND MQTTYP = 31
								  AND MQSTAT = '05'
								ORDER BY OACUNO, OKCUNM, MQRIDN, OBPONR"
			};

			command.CommandTimeout = 120000;
			command.Parameters.AddWithValue("@Cono", cono);
			command.Parameters.AddWithValue("@Whlo", whlo);
			command.Parameters.AddWithValue("@Bano", bano);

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
					PONR = reader.IsDBNull(5) == false ? reader.GetDecimal(5) : decimal.Zero,
					ITNO = reader.IsDBNull(6) == false ? reader.GetString(6).Trim() : null,
					FUDS = reader.IsDBNull(7) == false ? reader.GetString(7).Trim() : null,
					MEDI = reader.IsDBNull(8) == false ? reader.GetDecimal(8) : decimal.Zero,
					WHLO = reader.IsDBNull(9) == false ? reader.GetString(9).Trim() : null,
					WHSL = reader.IsDBNull(10) == false ? reader.GetString(10).Trim() : null,
					BANO = reader.IsDBNull(11) == false ? reader.GetString(11).Trim() : null,
					ALQT = reader.IsDBNull(12) == false ? reader.GetDecimal(12) : decimal.Zero
				});
			}

			connection.Close();

			return rows.FirstOrDefault();
		}
	}
}
