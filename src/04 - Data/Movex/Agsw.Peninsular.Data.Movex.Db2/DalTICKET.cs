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
				CommandText = @"SELECT MTCONO, UADIVI, CCCONM, UACUNO, OKCUNM, MTRIDN, UBDLIX, UBPONR, MTITNO, MTBANO, MTBREF, MTTRQT
								FROM MVXBDTA.MITTRA
									 LEFT OUTER JOIN MVXBDTA.ODLINE ON UBCONO = MTCONO AND UBORNO = MTRIDN AND UBPONR * 100 = MTRIDL
									 LEFT OUTER JOIN MVXBDTA.ODHEAD ON UACONO = MTCONO AND UAORNO = MTRIDN
                                     LEFT OUTER JOIN MVXBENV.CMNDIV ON CCCONO = MTCONO AND CCDIVI = UADIVI
                                     LEFT OUTER JOIN MVXBDTA.OCUSMA ON OKCONO = MTCONO AND OKCUNO = UACUNO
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
					CONM = reader.IsDBNull(2) == false ? reader.GetString(2).Trim() : null,
					CUNO = reader.IsDBNull(3) == false ? reader.GetString(3).Trim() : null,
					CUNM = reader.IsDBNull(4) == false ? reader.GetString(4).Trim() : null,
					ORNO = reader.IsDBNull(5) == false ? reader.GetString(5).Trim() : null,
					DLIX = reader.IsDBNull(6) == false ? reader.GetDecimal(6) : decimal.Zero,
					PONR = reader.IsDBNull(7) == false ? reader.GetDecimal(7) : decimal.Zero,
					ITNO = reader.IsDBNull(8) == false ? reader.GetString(8).Trim() : null,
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
