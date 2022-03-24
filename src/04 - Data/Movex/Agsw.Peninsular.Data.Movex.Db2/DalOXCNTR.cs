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
	public class DalOXCNTR : IDalOXCNTR
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalOXCNTR() { }

		public string GetLastOrderNumberByCono(decimal cono)
		{
			var rows = new List<OXCNTR>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT MAX(EVORNO)
                                FROM MVXBDTA.OXCNTR
                                WHERE EVCONO = ?"
			};

			command.Parameters.AddWithValue("@Cono", cono);

			var numeroPedidoTmp = string.Empty;
			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				numeroPedidoTmp = reader.IsDBNull(0) == false ? reader.GetString(0).Trim() : "0000000";
			}

			connection.Close();

			var tmp = int.Parse(numeroPedidoTmp);
			tmp++;
			numeroPedidoTmp = tmp.ToString().PadLeft(7, '0');

			return numeroPedidoTmp;
		}

		public int Insert(OXCNTR entity)
		{
			var connection = new OdbcConnection(Settings.ConnectionString);
			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"INSERT INTO MVXBDTA.OXCNTR (EVCONO, EVFACI, EVORNO, EVPONR, EVPOSX, EVORNR, EVCUNO, EVOPT1, EVSTAT, EVE0TB, EVE0IA, EVE0TC, EVE0IB, EVE065, EVID01, EVID02, EVID03, EVID04, EVID05, EVRGDT, EVRGTM, EVLMDT, EVCHNO, EVCHID)
                                VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"
			};

			command.Parameters.AddWithValue("@EVCONO", entity.EVCONO);
			command.Parameters.AddWithValue("@EVFACI", entity.EVFACI);
			command.Parameters.AddWithValue("@EVORNO", entity.EVORNO);
			command.Parameters.AddWithValue("@EVPONR", entity.EVPONR);
			command.Parameters.AddWithValue("@EVPOSX", entity.EVPOSX);
			command.Parameters.AddWithValue("@EVORNR", entity.EVORNR);
			command.Parameters.AddWithValue("@EVCUNO", entity.EVCUNO);
			command.Parameters.AddWithValue("@EVOPT1", entity.EVOPT1);
			command.Parameters.AddWithValue("@EVSTAT", entity.EVSTAT);
			command.Parameters.AddWithValue("@EVE0TB", entity.EVE0TB);
			command.Parameters.AddWithValue("@EVE0IA", entity.EVE0IA);
			command.Parameters.AddWithValue("@EVE0TC", entity.EVE0TC);
			command.Parameters.AddWithValue("@EVE0IB", entity.EVE0IB);
			command.Parameters.AddWithValue("@EVE065", entity.EVE065);
			command.Parameters.AddWithValue("@EVID01", entity.EVID01);
			command.Parameters.AddWithValue("@EVID02", entity.EVID02);
			command.Parameters.AddWithValue("@EVID03", entity.EVID03);
			command.Parameters.AddWithValue("@EVID04", entity.EVID04);
			command.Parameters.AddWithValue("@EVID05", entity.EVID05);
			command.Parameters.AddWithValue("@EVRGDT", entity.EVRGDT);
			command.Parameters.AddWithValue("@EVRGTM", entity.EVRGTM);
			command.Parameters.AddWithValue("@EVLMDT", entity.EVLMDT);
			command.Parameters.AddWithValue("@EVCHNO", entity.EVCHNO);
			command.Parameters.AddWithValue("@EVCHID", entity.EVCHID);

			var response = command.ExecuteNonQuery();
			connection.Close();
			return response;
		}
	}
}
