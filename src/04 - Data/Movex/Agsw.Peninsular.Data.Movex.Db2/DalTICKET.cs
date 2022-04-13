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
				CommandText = @"SELECT MTCONO, UADIVI, UACUNO, MTRIDN, UBDLIX, UBPONR, MTITNO, MTWHLO, MTWHSL, MTBANO, MTBREF, MTTRQT
								FROM MVXBDTA.MITTRA
									 LEFT OUTER JOIN MVXBDTA.ODLINE ON UBCONO = MTCONO AND UBORNO = MTRIDN AND UBPONR * 100 = MTRIDL AND UBDLIX = MTRIDI
									 LEFT OUTER JOIN MVXBDTA.ODHEAD ON UACONO = MTCONO AND UAORNO = MTRIDN
								WHERE MTCONO = ?
								  AND MTTTYP = '31'
								  AND UAORST = '60'
								ORDER BY UACUNO, MTRIDN, UBDLIX, UBPONR, MTRGDT, MTRGTM"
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
					ORNO = reader.IsDBNull(3) == false ? reader.GetString(3).Trim() : null,
					DLIX = reader.IsDBNull(4) == false ? reader.GetDecimal(4) : decimal.Zero,
					PONR = reader.IsDBNull(5) == false ? reader.GetDecimal(5) : decimal.Zero,
					ITNO = reader.IsDBNull(6) == false ? reader.GetString(6).Trim() : null,
					WHLO = reader.IsDBNull(7) == false ? reader.GetString(7).Trim() : null,
					WHSL = reader.IsDBNull(8) == false ? reader.GetString(8).Trim() : null,
					BANO = reader.IsDBNull(9) == false ? reader.GetString(9).Trim() : null,
					BREF = reader.IsDBNull(10) == false ? reader.GetString(10).Trim() : null,
					TRQT = reader.IsDBNull(11) == false ? reader.GetDecimal(11) : decimal.Zero
				});
			}

			connection.Close();

			return rows;
		}
	}
}
