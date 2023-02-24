/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Data.Odbc;
using TWCore;
using Agsw.Peninsular.Data.Movex.Entities;
using Agsw.Peninsular.Data.Movex.Interfaces;

namespace Agsw.Peninsular.Data.Movex.Db2
{
	public class DalTICKET : IDalTICKET
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalTICKET() { }

		public IEnumerable<TICKET> GetByCono(decimal cono)
		{
			var rows = new List<TICKET>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT MTCONO, UADIVI, UACUNO, OKCUNM, MTRIDN, UBDLIX, UBPONR, MTITNO, MMFUDS, MTWHLO, MTWHSL, MTBANO, MTBREF, MTTRQT
								FROM MVXBDTA.MITTRA
									 LEFT OUTER JOIN MVXBDTA.ODLINE ON UBCONO = MTCONO AND UBORNO = MTRIDN AND UBPONR * 100 = MTRIDL AND UBDLIX = MTRIDI
									 LEFT OUTER JOIN MVXBDTA.ODHEAD ON UACONO = MTCONO AND UAORNO = MTRIDN AND UADLIX = MTRIDI
                                     LEFT OUTER JOIN MVXBDTA.OCUSMA ON OKCONO = MTCONO AND OKCUNO = UACUNO
                                     LEFT OUTER JOIN MVXBDTA.MITMAS ON MMCONO = MTCONO AND MMITNO = MTITNO
								WHERE MTCONO = ?
									AND MTWHLO = 'PDL'
									AND MTTTYP = '31'
									AND UAORST IN ('60','62')
									AND UAYEA4 = '" + DateTime.Today.Year.ToString() + "'" +
								 "-- AND UAORST = '60'" +
								"ORDER BY UACUNO, MTRIDN, UBDLIX, UBPONR, MTRGDT, MTRGTM"
			};

			command.Parameters.AddWithValue("@Cono", cono);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new TICKET
				{
					CONO = reader.IsDBNull(0) == false ? reader.GetDecimal(0) : decimal.Zero,
					DIVI = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					CUNO = reader.IsDBNull(2) == false ? reader.GetString(2).Trim() : null,
					CUNM = reader.IsDBNull(3) == false ? reader.GetString(3).Trim() : null,
					ORNO = reader.IsDBNull(4) == false ? reader.GetString(4).Trim() : null,
					DLIX = reader.IsDBNull(5) == false ? reader.GetDecimal(5) : decimal.Zero,
					PONR = reader.IsDBNull(6) == false ? reader.GetDecimal(6) : decimal.Zero,
					ITNO = reader.IsDBNull(7) == false ? reader.GetString(7).Trim() : null,
					FUDS = reader.IsDBNull(8) == false ? reader.GetString(8).Trim() : null,
					WHLO = reader.IsDBNull(9) == false ? reader.GetString(9).Trim() : null,
					WHSL = reader.IsDBNull(10) == false ? reader.GetString(10).Trim() : null,
					BANO = reader.IsDBNull(11) == false ? reader.GetString(11).Trim() : null,
					BREF = reader.IsDBNull(12) == false ? reader.GetString(12).Trim() : null,
					TRQT = reader.IsDBNull(13) == false ? reader.GetDecimal(13) : decimal.Zero
				});
			}

			connection.Close();

			return rows;
		}

	}
}
