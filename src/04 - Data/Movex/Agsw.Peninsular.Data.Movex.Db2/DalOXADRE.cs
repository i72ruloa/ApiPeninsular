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
	public class DalOXADRE : IDalOXADRE
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalOXADRE() { }

		public List<OXADRE> GetByCono(decimal cono, string orno, decimal adrt)
		{
			var rows = new List<OXADRE>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT ODCONO, ODDIVI, ODORNO, ODADRT, ODADID, ODCUNM, ODCUA1, ODCUA2, ODCUA3, ODCUA4, ODPONO, ODPHNO, ODTFNO, ODYREF, ODMEAL, ODCSCD, ODVRNO, ODEDES, ODROUT, ODRODN, ODULZO, ODECF1, ODECF2, ODECF3, ODECF4, ODECF5, ODGEOC, ODTAXC, ODECAR, ODHAFE, ODTXID, ODDLSP, ODDSTX, ODRGDT, ODRGTM, ODLMDT, ODCHNO, ODCHID
                                FROM MVXADTAPRD.OXADRE 
                                WHERE ODCONO = ? AND ODORNO = ? AND ODADRT = ?"
			};

			command.Parameters.AddWithValue("@Cono", cono);
			command.Parameters.AddWithValue("@Orno", orno);
			command.Parameters.AddWithValue("@Adrt", adrt);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new OXADRE
				{
					ODCONO = reader.IsDBNull(0) == false ? reader.GetDecimal(0) : decimal.Zero,
					ODDIVI = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					ODORNO = reader.IsDBNull(2) == false ? reader.GetString(2).Trim() : null,
					ODADRT = reader.IsDBNull(3) == false ? reader.GetDecimal(3) : decimal.Zero,
					ODADID = reader.IsDBNull(4) == false ? reader.GetString(4).Trim() : null,
					ODCUNM = reader.IsDBNull(5) == false ? reader.GetString(5).Trim() : null,
					ODCUA1 = reader.IsDBNull(6) == false ? reader.GetString(6).Trim() : null,
					ODCUA2 = reader.IsDBNull(7) == false ? reader.GetString(7).Trim() : null,
					ODCUA3 = reader.IsDBNull(8) == false ? reader.GetString(8).Trim() : null,
					ODCUA4 = reader.IsDBNull(9) == false ? reader.GetString(9).Trim() : null,
					ODPONO = reader.IsDBNull(10) == false ? reader.GetString(10).Trim() : null,
					ODPHNO = reader.IsDBNull(11) == false ? reader.GetString(11).Trim() : null,
					ODTFNO = reader.IsDBNull(12) == false ? reader.GetString(12).Trim() : null,
					ODYREF = reader.IsDBNull(13) == false ? reader.GetString(13).Trim() : null,
					ODMEAL = reader.IsDBNull(14) == false ? reader.GetString(14).Trim() : null,
					ODCSCD = reader.IsDBNull(15) == false ? reader.GetString(15).Trim() : null,
					ODVRNO = reader.IsDBNull(16) == false ? reader.GetString(16).Trim() : null,
					ODEDES = reader.IsDBNull(17) == false ? reader.GetString(17).Trim() : null,
					ODROUT = reader.IsDBNull(18) == false ? reader.GetString(18).Trim() : null,
					ODRODN = reader.IsDBNull(19) == false ? reader.GetDecimal(19) : decimal.Zero,
					ODULZO = reader.IsDBNull(20) == false ? reader.GetString(20).Trim() : null,
					ODECF1 = reader.IsDBNull(21) == false ? reader.GetString(21).Trim() : null,
					ODECF2 = reader.IsDBNull(22) == false ? reader.GetString(22).Trim() : null,
					ODECF3 = reader.IsDBNull(23) == false ? reader.GetString(23).Trim() : null,
					ODECF4 = reader.IsDBNull(24) == false ? reader.GetString(24).Trim() : null,
					ODECF5 = reader.IsDBNull(25) == false ? reader.GetString(25).Trim() : null,
					ODGEOC = reader.IsDBNull(26) == false ? reader.GetDecimal(26) : decimal.Zero,
					ODTAXC = reader.IsDBNull(27) == false ? reader.GetString(27).Trim() : null,
					ODECAR = reader.IsDBNull(28) == false ? reader.GetString(28).Trim() : null,
					ODHAFE = reader.IsDBNull(29) == false ? reader.GetString(29).Trim() : null,
					ODTXID = reader.IsDBNull(30) == false ? reader.GetDecimal(30) : decimal.Zero,
					ODDLSP = reader.IsDBNull(31) == false ? reader.GetString(31).Trim() : null,
					ODDSTX = reader.IsDBNull(32) == false ? reader.GetString(32).Trim() : null,
					ODRGDT = reader.IsDBNull(33) == false ? reader.GetDecimal(33) : decimal.Zero,
					ODRGTM = reader.IsDBNull(34) == false ? reader.GetDecimal(34) : decimal.Zero,
					ODLMDT = reader.IsDBNull(35) == false ? reader.GetDecimal(35) : decimal.Zero,
					ODCHNO = reader.IsDBNull(36) == false ? reader.GetDecimal(36) : decimal.Zero,
					ODCHID = reader.IsDBNull(37) == false ? reader.GetString(37).Trim() : null,
				});
			}

			connection.Close();

			return rows;
		}

		public int Insert(OXADRE entity)
		{
			var connection = new OdbcConnection(Settings.ConnectionString);
			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"INSERT INTO MVXBDTA.OXADRE (ODCONO, ODDIVI, ODORNO, ODADRT, ODADID, ODCUNM, ODCUA1, ODCUA2, ODCUA3, ODCUA4, ODPONO, ODPHNO, ODTFNO, ODYREF, ODMEAL, ODCSCD, ODVRNO, ODEDES, ODROUT, ODRODN, ODULZO, ODECF1, ODECF2, ODECF3, ODECF4, ODECF5, ODGEOC, ODTAXC, ODECAR, ODHAFE, ODTXID, ODDLSP, ODDSTX, ODRGDT, ODRGTM, ODLMDT, ODCHNO, ODCHID)
                                VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"
			};

			command.Parameters.AddWithValue("@ODCONO", entity.ODCONO);
			command.Parameters.AddWithValue("@ODDIVI", entity.ODDIVI);
			command.Parameters.AddWithValue("@ODORNO", entity.ODORNO);
			command.Parameters.AddWithValue("@ODADRT", entity.ODADRT);
			command.Parameters.AddWithValue("@ODADID", entity.ODADID);
			command.Parameters.AddWithValue("@ODCUNM", entity.ODCUNM);
			command.Parameters.AddWithValue("@ODCUA1", entity.ODCUA1);
			command.Parameters.AddWithValue("@ODCUA2", entity.ODCUA2);
			command.Parameters.AddWithValue("@ODCUA3", entity.ODCUA3);
			command.Parameters.AddWithValue("@ODCUA4", entity.ODCUA4);
			command.Parameters.AddWithValue("@ODPONO", entity.ODPONO);
			command.Parameters.AddWithValue("@ODPHNO", entity.ODPHNO);
			command.Parameters.AddWithValue("@ODTFNO", entity.ODTFNO);
			command.Parameters.AddWithValue("@ODYREF", entity.ODYREF);
			command.Parameters.AddWithValue("@ODMEAL", entity.ODMEAL);
			command.Parameters.AddWithValue("@ODCSCD", entity.ODCSCD);
			command.Parameters.AddWithValue("@ODVRNO", entity.ODVRNO);
			command.Parameters.AddWithValue("@ODEDES", entity.ODEDES);
			command.Parameters.AddWithValue("@ODROUT", entity.ODROUT);
			command.Parameters.AddWithValue("@ODRODN", entity.ODRODN);
			command.Parameters.AddWithValue("@ODULZO", entity.ODULZO);
			command.Parameters.AddWithValue("@ODECF1", entity.ODECF1);
			command.Parameters.AddWithValue("@ODECF2", entity.ODECF2);
			command.Parameters.AddWithValue("@ODECF3", entity.ODECF3);
			command.Parameters.AddWithValue("@ODECF4", entity.ODECF4);
			command.Parameters.AddWithValue("@ODECF5", entity.ODECF5);
			command.Parameters.AddWithValue("@ODGEOC", entity.ODGEOC);
			command.Parameters.AddWithValue("@ODTAXC", entity.ODTAXC);
			command.Parameters.AddWithValue("@ODECAR", entity.ODECAR);
			command.Parameters.AddWithValue("@ODHAFE", entity.ODHAFE);
			command.Parameters.AddWithValue("@ODTXID", entity.ODTXID);
			command.Parameters.AddWithValue("@ODDLSP", entity.ODDLSP);
			command.Parameters.AddWithValue("@ODDSTX", entity.ODDSTX);
			command.Parameters.AddWithValue("@ODRGDT", entity.ODRGDT);
			command.Parameters.AddWithValue("@ODRGTM", entity.ODRGTM);
			command.Parameters.AddWithValue("@ODLMDT", entity.ODLMDT);
			command.Parameters.AddWithValue("@ODCHNO", entity.ODCHNO);
			command.Parameters.AddWithValue("@ODCHID", entity.ODCHID);

			var response = command.ExecuteNonQuery();
			connection.Close();
			return response;
		}
	}
}
