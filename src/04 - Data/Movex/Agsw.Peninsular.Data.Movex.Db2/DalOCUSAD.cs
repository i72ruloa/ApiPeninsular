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
	public class DalOCUSAD : IDalOCUSAD
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalOCUSAD() { }

		public OCUSAD GetByConoCunoAdrtAdid(decimal cono, string cuno, decimal adrt, string adid)
		{
			var rows = new List<OCUSAD>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT OPCONO, OPDIVI, OPCUNO, OPADRT, OPADID, OPCUNM, OPCUA1, OPCUA2, OPCUA3, OPCUA4, OPPONO, OPEALO, OPECAR, OPRONO, OPMODL, OPTEDL, OPTEL2, OPPHNO, OPTFNO, OPYREF, OPLSID, OPLSAD, OPMEAL, OPCSCD, OPVRNO, OPEDES, OPROUT, OPRODN, OPULZO, OPCESA, OPGEOC, OPTAXC, OPHAFE, OPTEPA, OPCALV, OPDLPA, OPDNVA, OPLAVA, OPTXID, OPRGDT, OPRGTM, OPLMDT, OPCHNO, OPCHID
                                FROM MVXBDTA.OCUSAD 
                                WHERE OPCONO = ? AND OPCUNO = ? AND OPADRT = ? AND OPADID = ?"
			};

			command.Parameters.AddWithValue("@Cono", cono);
			command.Parameters.AddWithValue("@Cuno", cuno);
			command.Parameters.AddWithValue("@Adrt", adrt);
			command.Parameters.AddWithValue("@Adid", adid);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new OCUSAD
				{
					OPCONO = reader.IsDBNull(0) == false ? reader.GetDecimal(0) : decimal.Zero,
					OPDIVI = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					OPCUNO = reader.IsDBNull(2) == false ? reader.GetString(2).Trim() : null,
					OPADRT = reader.IsDBNull(3) == false ? reader.GetDecimal(3) : decimal.Zero,
					OPADID = reader.IsDBNull(4) == false ? reader.GetString(4).Trim() : null,
					OPCUNM = reader.IsDBNull(5) == false ? reader.GetString(5).Trim() : null,
					OPCUA1 = reader.IsDBNull(6) == false ? reader.GetString(6).Trim() : null,
					OPCUA2 = reader.IsDBNull(7) == false ? reader.GetString(7).Trim() : null,
					OPCUA3 = reader.IsDBNull(8) == false ? reader.GetString(8).Trim() : null,
					OPCUA4 = reader.IsDBNull(9) == false ? reader.GetString(9).Trim() : null,
					OPPONO = reader.IsDBNull(10) == false ? reader.GetString(10).Trim() : null,
					OPEALO = reader.IsDBNull(11) == false ? reader.GetDecimal(11) : decimal.Zero,
					OPECAR = reader.IsDBNull(12) == false ? reader.GetString(12).Trim() : null,
					OPRONO = reader.IsDBNull(13) == false ? reader.GetString(13).Trim() : null,
					OPMODL = reader.IsDBNull(14) == false ? reader.GetString(14).Trim() : null,
					OPTEDL = reader.IsDBNull(15) == false ? reader.GetString(15).Trim() : null,
					OPTEL2 = reader.IsDBNull(16) == false ? reader.GetString(16).Trim() : null,
					OPPHNO = reader.IsDBNull(17) == false ? reader.GetString(17).Trim() : null,
					OPTFNO = reader.IsDBNull(18) == false ? reader.GetString(18).Trim() : null,
					OPYREF = reader.IsDBNull(19) == false ? reader.GetString(19).Trim() : null,
					OPLSID = reader.IsDBNull(20) == false ? reader.GetString(20).Trim() : null,
					OPLSAD = reader.IsDBNull(21) == false ? reader.GetString(21).Trim() : null,
					OPMEAL = reader.IsDBNull(22) == false ? reader.GetString(22).Trim() : null,
					OPCSCD = reader.IsDBNull(23) == false ? reader.GetString(23).Trim() : null,
					OPVRNO = reader.IsDBNull(24) == false ? reader.GetString(24).Trim() : null,
					OPEDES = reader.IsDBNull(25) == false ? reader.GetString(25).Trim() : null,
					OPROUT = reader.IsDBNull(26) == false ? reader.GetString(26).Trim() : null,
					OPRODN = reader.IsDBNull(27) == false ? reader.GetDecimal(27) : decimal.Zero,
					OPULZO = reader.IsDBNull(28) == false ? reader.GetString(28).Trim() : null,
					OPCESA = reader.IsDBNull(29) == false ? reader.GetString(29).Trim() : null,
					OPGEOC = reader.IsDBNull(30) == false ? reader.GetDecimal(30) : decimal.Zero,
					OPTAXC = reader.IsDBNull(31) == false ? reader.GetString(31).Trim() : null,
					OPHAFE = reader.IsDBNull(32) == false ? reader.GetString(32).Trim() : null,
					OPTEPA = reader.IsDBNull(33) == false ? reader.GetString(33).Trim() : null,
					OPCALV = reader.IsDBNull(34) == false ? reader.GetString(34).Trim() : null,
					OPDLPA = reader.IsDBNull(35) == false ? reader.GetString(35).Trim() : null,
					OPDNVA = reader.IsDBNull(36) == false ? reader.GetString(36).Trim() : null,
					OPLAVA = reader.IsDBNull(37) == false ? reader.GetString(37).Trim() : null,
					OPTXID = reader.IsDBNull(38) == false ? reader.GetDecimal(38) : decimal.Zero,
					OPRGDT = reader.IsDBNull(39) == false ? reader.GetDecimal(39) : decimal.Zero,
					OPRGTM = reader.IsDBNull(40) == false ? reader.GetDecimal(40) : decimal.Zero,
					OPLMDT = reader.IsDBNull(41) == false ? reader.GetDecimal(41) : decimal.Zero,
					OPCHNO = reader.IsDBNull(42) == false ? reader.GetDecimal(42) : decimal.Zero,
					OPCHID = reader.IsDBNull(43) == false ? reader.GetString(43).Trim() : null
				});
			}

			connection.Close();

			return rows.FirstOrDefault();
		}
	}
}
