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
	public class DalMITWHL : IDalMITWHL
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalMITWHL() { }

		public List<MITWHL> GetByCono(decimal cono)
		{
			var rows = new List<MITWHL>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT MWCONO, MWWHLO, MWWHNM, MWDIVI, MWFACI, MWWHTY, MWWHSY, MWWHPL, MWOREF, MWPHNO, MWCOMA, MWCUNO, MWSUNO, MWSDES, MWSHNM, MWPLIS, MWCSCD, MWECAR, MWLNCD, MWCPWH, MWAUAD, MWALWH, MWALAC, MWRESP, MWTWSL, MWGEOC, MWTAXC, MWUNST, MWTXID, MWDTID, MWEXTU, MWRGDT, MWRGTM, MWLMDT, MWCHNO, MWCHID
                                FROM MVXBDTA.MITWHL 
                                WHERE MWCONO = ?
                                ORDER BY MWWHLO"
			};

			command.Parameters.AddWithValue("@Cono", cono);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new MITWHL
				{
					MWCONO = reader.IsDBNull(0) == false ? reader.GetDecimal(0) : decimal.Zero,
					MWWHLO = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					MWWHNM = reader.IsDBNull(2) == false ? reader.GetString(2).Trim() : null,
					MWDIVI = reader.IsDBNull(3) == false ? reader.GetString(3).Trim() : null,
					MWFACI = reader.IsDBNull(4) == false ? reader.GetString(4).Trim() : null,
					MWWHTY = reader.IsDBNull(5) == false ? reader.GetString(5).Trim() : null,
					MWWHSY = reader.IsDBNull(6) == false ? reader.GetString(6).Trim() : null,
					MWWHPL = reader.IsDBNull(7) == false ? reader.GetString(7).Trim() : null,
					MWOREF = reader.IsDBNull(8) == false ? reader.GetString(8).Trim() : null,
					MWPHNO = reader.IsDBNull(9) == false ? reader.GetString(9).Trim() : null,
					MWCOMA = reader.IsDBNull(10) == false ? reader.GetString(10).Trim() : null,
					MWCUNO = reader.IsDBNull(11) == false ? reader.GetString(11).Trim() : null,
					MWSUNO = reader.IsDBNull(12) == false ? reader.GetString(12).Trim() : null,
					MWSDES = reader.IsDBNull(13) == false ? reader.GetString(13).Trim() : null,
					MWSHNM = reader.IsDBNull(14) == false ? reader.GetString(14).Trim() : null,
					MWPLIS = reader.IsDBNull(15) == false ? reader.GetString(15).Trim() : null,
					MWCSCD = reader.IsDBNull(16) == false ? reader.GetString(16).Trim() : null,
					MWECAR = reader.IsDBNull(17) == false ? reader.GetString(17).Trim() : null,
					MWLNCD = reader.IsDBNull(18) == false ? reader.GetString(18).Trim() : null,
					MWCPWH = reader.IsDBNull(19) == false ? reader.GetString(19).Trim() : null,
					MWAUAD = reader.IsDBNull(20) == false ? reader.GetDecimal(20) : decimal.Zero,
					MWALWH = reader.IsDBNull(21) == false ? reader.GetString(21).Trim() : null,
					MWALAC = reader.IsDBNull(22) == false ? reader.GetDecimal(22) : decimal.Zero,
					MWRESP = reader.IsDBNull(23) == false ? reader.GetString(23).Trim() : null,
					MWTWSL = reader.IsDBNull(24) == false ? reader.GetString(24).Trim() : null,
					MWGEOC = reader.IsDBNull(25) == false ? reader.GetDecimal(25) : decimal.Zero,
					MWTAXC = reader.IsDBNull(26) == false ? reader.GetString(26).Trim() : null,
					MWUNST = reader.IsDBNull(27) == false ? reader.GetString(27).Trim() : null,
					MWTXID = reader.IsDBNull(28) == false ? reader.GetDecimal(28) : decimal.Zero,
					MWDTID = reader.IsDBNull(29) == false ? reader.GetDecimal(29) : decimal.Zero,
					MWEXTU = reader.IsDBNull(30) == false ? reader.GetDecimal(30) : decimal.Zero,
					MWRGDT = reader.IsDBNull(31) == false ? reader.GetDecimal(31) : decimal.Zero,
					MWRGTM = reader.IsDBNull(32) == false ? reader.GetDecimal(32) : decimal.Zero,
					MWLMDT = reader.IsDBNull(33) == false ? reader.GetDecimal(33) : decimal.Zero,
					MWCHNO = reader.IsDBNull(34) == false ? reader.GetDecimal(34) : decimal.Zero,
					MWCHID = reader.IsDBNull(35) == false ? reader.GetString(35).Trim() : null
				});
			}

			connection.Close();

			return rows;
		}

		public MITWHL GetByConoWhlo(decimal cono, string whlo)
		{
			var rows = new List<MITWHL>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT MWCONO, MWWHLO, MWWHNM, MWDIVI, MWFACI, MWWHTY, MWWHSY, MWWHPL, MWOREF, MWPHNO, MWCOMA, MWCUNO, MWSUNO, MWSDES, MWSHNM, MWPLIS, MWCSCD, MWECAR, MWLNCD, MWCPWH, MWAUAD, MWALWH, MWALAC, MWRESP, MWTWSL, MWGEOC, MWTAXC, MWUNST, MWTXID, MWDTID, MWEXTU, MWRGDT, MWRGTM, MWLMDT, MWCHNO, MWCHID
                                FROM MVXBDTA.MITWHL 
                                WHERE MWCONO = ? AND MWWHLO = ?"
			};

			command.Parameters.AddWithValue("@Cono", cono);
			command.Parameters.AddWithValue("@Whlo", whlo);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new MITWHL
				{
					MWCONO = reader.IsDBNull(0) == false ? reader.GetDecimal(0) : decimal.Zero,
					MWWHLO = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					MWWHNM = reader.IsDBNull(2) == false ? reader.GetString(2).Trim() : null,
					MWDIVI = reader.IsDBNull(3) == false ? reader.GetString(3).Trim() : null,
					MWFACI = reader.IsDBNull(4) == false ? reader.GetString(4).Trim() : null,
					MWWHTY = reader.IsDBNull(5) == false ? reader.GetString(5).Trim() : null,
					MWWHSY = reader.IsDBNull(6) == false ? reader.GetString(6).Trim() : null,
					MWWHPL = reader.IsDBNull(7) == false ? reader.GetString(7).Trim() : null,
					MWOREF = reader.IsDBNull(8) == false ? reader.GetString(8).Trim() : null,
					MWPHNO = reader.IsDBNull(9) == false ? reader.GetString(9).Trim() : null,
					MWCOMA = reader.IsDBNull(10) == false ? reader.GetString(10).Trim() : null,
					MWCUNO = reader.IsDBNull(11) == false ? reader.GetString(11).Trim() : null,
					MWSUNO = reader.IsDBNull(12) == false ? reader.GetString(12).Trim() : null,
					MWSDES = reader.IsDBNull(13) == false ? reader.GetString(13).Trim() : null,
					MWSHNM = reader.IsDBNull(14) == false ? reader.GetString(14).Trim() : null,
					MWPLIS = reader.IsDBNull(15) == false ? reader.GetString(15).Trim() : null,
					MWCSCD = reader.IsDBNull(16) == false ? reader.GetString(16).Trim() : null,
					MWECAR = reader.IsDBNull(17) == false ? reader.GetString(17).Trim() : null,
					MWLNCD = reader.IsDBNull(18) == false ? reader.GetString(18).Trim() : null,
					MWCPWH = reader.IsDBNull(19) == false ? reader.GetString(19).Trim() : null,
					MWAUAD = reader.IsDBNull(20) == false ? reader.GetDecimal(20) : decimal.Zero,
					MWALWH = reader.IsDBNull(21) == false ? reader.GetString(21).Trim() : null,
					MWALAC = reader.IsDBNull(22) == false ? reader.GetDecimal(22) : decimal.Zero,
					MWRESP = reader.IsDBNull(23) == false ? reader.GetString(23).Trim() : null,
					MWTWSL = reader.IsDBNull(24) == false ? reader.GetString(24).Trim() : null,
					MWGEOC = reader.IsDBNull(25) == false ? reader.GetDecimal(25) : decimal.Zero,
					MWTAXC = reader.IsDBNull(26) == false ? reader.GetString(26).Trim() : null,
					MWUNST = reader.IsDBNull(27) == false ? reader.GetString(27).Trim() : null,
					MWTXID = reader.IsDBNull(28) == false ? reader.GetDecimal(28) : decimal.Zero,
					MWDTID = reader.IsDBNull(29) == false ? reader.GetDecimal(29) : decimal.Zero,
					MWEXTU = reader.IsDBNull(30) == false ? reader.GetDecimal(30) : decimal.Zero,
					MWRGDT = reader.IsDBNull(31) == false ? reader.GetDecimal(31) : decimal.Zero,
					MWRGTM = reader.IsDBNull(32) == false ? reader.GetDecimal(32) : decimal.Zero,
					MWLMDT = reader.IsDBNull(33) == false ? reader.GetDecimal(33) : decimal.Zero,
					MWCHNO = reader.IsDBNull(34) == false ? reader.GetDecimal(34) : decimal.Zero,
					MWCHID = reader.IsDBNull(35) == false ? reader.GetString(35).Trim() : null
				});
			}

			connection.Close();

			return rows.FirstOrDefault();
		}
	}
}
