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
	public class DalOSYTXH : IDalOSYTXH
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalOSYTXH() { }

		public decimal GetLastIdByCono(decimal cono)
		{
			var rows = new List<OSYTXH>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT MAX(THTXID) + 1
                                FROM MVXBDTA.OSYTXH 
                                WHERE THCONO = ?"
			};

			command.Parameters.AddWithValue("@Cono", cono);

			var id = decimal.Zero;
			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				id = reader.IsDBNull(0) == false ? reader.GetDecimal(0) : decimal.Zero;
			}

			connection.Close();

			return id;
		}

		public int Insert(OSYTXH entity)
		{
			var connection = new OdbcConnection(Settings.ConnectionString);
			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"INSERT INTO MVXBDTA.OSYTXH (THCONO, THDIVI, THTXID, THTXVR, THLNCD, THTX40, THTXCC, THTXEI, THFILE, THKFLD, THRGDT, THRGTM, THLMDT, THCHNO, THCHID)
                                VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"
			};

			command.Parameters.AddWithValue("@THCONO", entity.THCONO);
			command.Parameters.AddWithValue("@THDIVI", entity.THDIVI);
			command.Parameters.AddWithValue("@THTXID", entity.THTXID);
			command.Parameters.AddWithValue("@THTXVR", entity.THTXVR);
			command.Parameters.AddWithValue("@THLNCD", entity.THLNCD);
			command.Parameters.AddWithValue("@THTX40", entity.THTX40);
			command.Parameters.AddWithValue("@THTXCC", entity.THTXCC);
			command.Parameters.AddWithValue("@THTXEI", entity.THTXEI);
			command.Parameters.AddWithValue("@THFILE", entity.THFILE);
			command.Parameters.AddWithValue("@THKFLD", entity.THKFLD);
			command.Parameters.AddWithValue("@THRGDT", entity.THRGDT);
			command.Parameters.AddWithValue("@THRGTM", entity.THRGTM);
			command.Parameters.AddWithValue("@THLMDT", entity.THLMDT);
			command.Parameters.AddWithValue("@THCHNO", entity.THCHNO);
			command.Parameters.AddWithValue("@THCHID", entity.THCHID);

			var response = command.ExecuteNonQuery();
			connection.Close();
			return response;
		}
	}
}
