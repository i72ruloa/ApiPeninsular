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
	public class DalOSYTXL : IDalOSYTXL
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalOSYTXL() { }

		public OSYTXL GetByConoDiviTxidTxvrLncdLino(decimal cono, string divi, decimal txid, string txvr, string lncd, string lino)
		{
			var rows = new List<OSYTXL>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT TLCONO, TLDIVI, TLTXID, TLTXVR, TLLNCD, TLLINO, TLTX60
                                FROM MVXBDTA.OSYTXL 
                                WHERE TLCONO = ? AND TLDIVI = ? AND TLTXID = ? AND TLTXVR = ? AND TLLNCD = ? AND TLLINO = ?"
			};

			command.Parameters.AddWithValue("@Cono", cono);
			command.Parameters.AddWithValue("@divi", divi);
			command.Parameters.AddWithValue("@txid", txid);
			command.Parameters.AddWithValue("@txvr", txvr);
			command.Parameters.AddWithValue("@lncd", lncd);
			command.Parameters.AddWithValue("@lncd", lncd);
			command.Parameters.AddWithValue("@Lino", lino);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new OSYTXL
				{
					TLCONO = reader.IsDBNull(0) == false ? reader.GetDecimal(0) : decimal.Zero,
					TLDIVI = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					TLTXID = reader.IsDBNull(2) == false ? reader.GetDecimal(2) : decimal.Zero,
					TLTXVR = reader.IsDBNull(3) == false ? reader.GetString(3).Trim() : null,
					TLLNCD = reader.IsDBNull(4) == false ? reader.GetString(4).Trim() : null,
					TLLINO = reader.IsDBNull(5) == false ? reader.GetDecimal(5) : decimal.Zero,
					TLTX60 = reader.IsDBNull(6) == false ? reader.GetString(6).Trim() : null
				});
			}

			connection.Close();

			return rows.FirstOrDefault();
		}

		public int Insert(OSYTXL entity)
		{
			var connection = new OdbcConnection(Settings.ConnectionString);
			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"INSERT INTO MVXBDTA.OSYTXL (TLCONO, TLDIVI, TLTXID, TLTXVR, TLLNCD, TLLINO, TLTX60)
                                VALUES (?, ?, ?, ?, ?, ?, ?)"
			};

			command.Parameters.AddWithValue("@TLCONO", entity.TLCONO);
			command.Parameters.AddWithValue("@TLDIVI", entity.TLDIVI);
			command.Parameters.AddWithValue("@TLTXID", entity.TLTXID);
			command.Parameters.AddWithValue("@TLTXVR", entity.TLTXVR);
			command.Parameters.AddWithValue("@TLLNCD", entity.TLLNCD);
			command.Parameters.AddWithValue("@TLLINO", entity.TLLINO);
			command.Parameters.AddWithValue("@TLTX60", entity.TLTX60);

			var response = command.ExecuteNonQuery();
			connection.Close();
			return response;
		}
	}
}
