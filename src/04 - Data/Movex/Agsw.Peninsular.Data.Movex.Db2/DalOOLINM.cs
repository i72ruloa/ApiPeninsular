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
	public class DalOOLINM : IDalOOLINM
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalOOLINM() { }

		public List<OOLINM> GetByCono(decimal cono, string orno)
		{
			var rows = new List<OOLINM>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT OMCONO, OMORNO, OMPONR, OMPOSX, OMPOTR, OMDIEX, OMOBMR, OMRGDT, OMRGTM, OMCHNO, OMCHID
                                FROM PDLBDTA.OOLINM 
                                WHERE OMCONO = ? AND OMORNO= ?"
			};

			command.Parameters.AddWithValue("@Cono", cono);
			command.Parameters.AddWithValue("@Orno", orno);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new OOLINM
				{
					OMCONO = reader.IsDBNull(0) == false ? reader.GetDecimal(0) : decimal.Zero,
					OMORNO = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					OMPONR = reader.IsDBNull(2) == false ? reader.GetDecimal(2) : decimal.Zero,
					OMPOSX = reader.IsDBNull(3) == false ? reader.GetDecimal(3) : decimal.Zero,
					OMPOTR = reader.IsDBNull(4) == false ? reader.GetDecimal(4) : decimal.Zero,
					OMDIEX = reader.IsDBNull(5) == false ? reader.GetDecimal(5) : decimal.Zero,
					OMOBMR = reader.IsDBNull(6) == false ? reader.GetString(6).Trim() : null,
					OMRGDT = reader.IsDBNull(7) == false ? reader.GetDecimal(7) : decimal.Zero,
					OMRGTM = reader.IsDBNull(8) == false ? reader.GetDecimal(8) : decimal.Zero,
					OMLMDT = reader.IsDBNull(9) == false ? reader.GetDecimal(9) : decimal.Zero,
					OMCHNO = reader.IsDBNull(10) == false ? reader.GetDecimal(10) : decimal.Zero,
					OMCHID = reader.IsDBNull(11) == false ? reader.GetString(11).Trim() : null,
				});
			}

			connection.Close();

			return rows;
		}

		public int Insert(OOLINM entity)
		{
			var connection = new OdbcConnection(Settings.ConnectionString);
			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"INSERT INTO PDLBDTA.OOLINM (
				OMCONO, OMORNO, OMPONR,OMPOSX, OMPOTR, OMDIEX,
				OMOBMR, OMRGDT, OMRGTM, OMLMDT, OMCHNO, OMCHID)
                VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"
			};



			command.Parameters.AddWithValue("@OMCONO", entity.OMCONO);
			command.Parameters.AddWithValue("@OMORNO", entity.OMORNO);
			command.Parameters.AddWithValue("@OMPONR", entity.OMPONR);
			command.Parameters.AddWithValue("@OMPOSX", entity.OMPOSX);
			command.Parameters.AddWithValue("@OMPOTR", entity.OMPOTR);
			command.Parameters.AddWithValue("@OMDIEX", entity.OMDIEX);
			command.Parameters.AddWithValue("@OMOBMR", entity.OMOBMR);
			command.Parameters.AddWithValue("@OMRGDT", entity.OMRGDT);
			command.Parameters.AddWithValue("@OMRGTM", entity.OMRGTM);
			command.Parameters.AddWithValue("@OMLMDT", entity.OMLMDT);
			command.Parameters.AddWithValue("@OMCHNO", entity.OMCHNO);
			command.Parameters.AddWithValue("@OMCHID", entity.OMCHID);

			var response = command.ExecuteNonQuery();
			connection.Close();
			return response;
		}
	}
}
