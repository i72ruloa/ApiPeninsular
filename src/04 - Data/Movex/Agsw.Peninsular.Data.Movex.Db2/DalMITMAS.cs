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
	public class DalMITMAS : IDalMITMAS
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalMITMAS() { }

		public MITMAS GetByConoItno(decimal cono, string itno)
		{
			var rows = new List<MITMAS>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT MMCONO, MMSTAT, MMITNO, MMITDS, MMFUDS, MMDWNO, MMRESP, MMDCCD, MMUNMS, MMITGR, MMITCL, MMBUAR, MMEVGR, MMITTY, MMTPCD, MMMABU, MMCHCD, MMSTCD, MMBACD, MMVAMT, MMVTCD, MMVOL3, MMNEWE, MMGRWE, MMPPUN, MMBYPR, MMWAPC, MMCOCD, MMQACD, MMEPCD, MMPOCY, MMACTI, MMCFI1, MMCFI2, MMCFI3, MMCFI4, MMCFI5, MMECCC, MMTXID, MMDTID, MMECVE, MMECAC, MMECMA, MMECFL, MMWSCA, MMPRGP, MMETRF, MMACRF, MMINDI, MMPUUN, MMAUTC, MMALUC, MMPDCC, MMCPDC, MMIEAA, MMRIDE, MMRIDC, MMGRTI, MMGRTS, MMEXPD, MMITRF, MMPRCM, MMGRMT, MMHAZI, MMSALE, MMFRAG, MMTAXC, MMRGDT, MMRGTM, MMLMDT, MMCHNO, MMCHID
                                FROM MVXBDTA.MITMAS 
                                WHERE MMCONO = ? AND MMITNO = ?"
			};

			command.Parameters.AddWithValue("@Cono", cono);
			command.Parameters.AddWithValue("@Itno", itno);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new MITMAS
				{
					MMCONO = reader.IsDBNull(0) == false ? reader.GetDecimal(0) : decimal.Zero,
					MMSTAT = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					MMITNO = reader.IsDBNull(2) == false ? reader.GetString(2).Trim() : null,
					MMITDS = reader.IsDBNull(3) == false ? reader.GetString(3).Trim() : null,
					MMFUDS = reader.IsDBNull(4) == false ? reader.GetString(4).Trim() : null,
					MMDWNO = reader.IsDBNull(5) == false ? reader.GetString(5).Trim() : null,
					MMRESP = reader.IsDBNull(6) == false ? reader.GetString(6).Trim() : null,
					MMDCCD = reader.IsDBNull(7) == false ? reader.GetDecimal(7) : decimal.Zero,
					MMUNMS = reader.IsDBNull(8) == false ? reader.GetString(8).Trim() : null,
					MMITGR = reader.IsDBNull(9) == false ? reader.GetString(9).Trim() : null,
					MMITCL = reader.IsDBNull(10) == false ? reader.GetString(10).Trim() : null,
					MMBUAR = reader.IsDBNull(11) == false ? reader.GetString(11).Trim() : null,
					MMEVGR = reader.IsDBNull(12) == false ? reader.GetString(12).Trim() : null,
					MMITTY = reader.IsDBNull(13) == false ? reader.GetString(13).Trim() : null,
					MMTPCD = reader.IsDBNull(14) == false ? reader.GetDecimal(14) : decimal.Zero,
					MMMABU = reader.IsDBNull(15) == false ? reader.GetDecimal(15) : decimal.Zero,
					MMCHCD = reader.IsDBNull(16) == false ? reader.GetDecimal(16) : decimal.Zero,
					MMSTCD = reader.IsDBNull(17) == false ? reader.GetDecimal(17) : decimal.Zero,
					MMBACD = reader.IsDBNull(18) == false ? reader.GetDecimal(18) : decimal.Zero,
					MMVAMT = reader.IsDBNull(19) == false ? reader.GetDecimal(19) : decimal.Zero,
					MMVTCD = reader.IsDBNull(20) == false ? reader.GetDecimal(20) : decimal.Zero,
					MMVOL3 = reader.IsDBNull(21) == false ? reader.GetDecimal(21) : decimal.Zero,
					MMNEWE = reader.IsDBNull(22) == false ? reader.GetDecimal(22) : decimal.Zero,
					MMGRWE = reader.IsDBNull(23) == false ? reader.GetDecimal(23) : decimal.Zero,
					MMPPUN = reader.IsDBNull(24) == false ? reader.GetString(24).Trim() : null,
					MMBYPR = reader.IsDBNull(25) == false ? reader.GetDecimal(25) : decimal.Zero,
					MMWAPC = reader.IsDBNull(26) == false ? reader.GetDecimal(26) : decimal.Zero,
					MMCOCD = reader.IsDBNull(27) == false ? reader.GetDecimal(27) : decimal.Zero,
					MMQACD = reader.IsDBNull(28) == false ? reader.GetDecimal(28) : decimal.Zero,
					MMEPCD = reader.IsDBNull(29) == false ? reader.GetDecimal(29) : decimal.Zero,
					MMPOCY = reader.IsDBNull(30) == false ? reader.GetDecimal(30) : decimal.Zero,
					MMACTI = reader.IsDBNull(31) == false ? reader.GetDecimal(31) : decimal.Zero,
					MMCFI1 = reader.IsDBNull(32) == false ? reader.GetString(32).Trim() : null,
					MMCFI2 = reader.IsDBNull(33) == false ? reader.GetDecimal(33) : decimal.Zero,
					MMCFI3 = reader.IsDBNull(34) == false ? reader.GetString(34).Trim() : null,
					MMCFI4 = reader.IsDBNull(35) == false ? reader.GetString(35).Trim() : null,
					MMCFI5 = reader.IsDBNull(36) == false ? reader.GetString(36).Trim() : null,
					MMECCC = reader.IsDBNull(37) == false ? reader.GetString(37).Trim() : null,
					MMTXID = reader.IsDBNull(38) == false ? reader.GetDecimal(38) : decimal.Zero,
					MMDTID = reader.IsDBNull(39) == false ? reader.GetDecimal(39) : decimal.Zero,
					MMECVE = reader.IsDBNull(40) == false ? reader.GetString(40).Trim() : null,
					MMECAC = reader.IsDBNull(41) == false ? reader.GetString(41).Trim() : null,
					MMECMA = reader.IsDBNull(42) == false ? reader.GetDecimal(42) : decimal.Zero,
					MMECFL = reader.IsDBNull(43) == false ? reader.GetDecimal(43) : decimal.Zero,
					MMWSCA = reader.IsDBNull(44) == false ? reader.GetString(44).Trim() : null,
					MMPRGP = reader.IsDBNull(45) == false ? reader.GetString(45).Trim() : null,
					MMETRF = reader.IsDBNull(46) == false ? reader.GetString(46).Trim() : null,
					MMACRF = reader.IsDBNull(47) == false ? reader.GetString(47).Trim() : null,
					MMINDI = reader.IsDBNull(48) == false ? reader.GetDecimal(48) : decimal.Zero,
					MMPUUN = reader.IsDBNull(49) == false ? reader.GetString(49).Trim() : null,
					MMAUTC = reader.IsDBNull(50) == false ? reader.GetDecimal(50) : decimal.Zero,
					MMALUC = reader.IsDBNull(51) == false ? reader.GetDecimal(51) : decimal.Zero,
					MMPDCC = reader.IsDBNull(52) == false ? reader.GetDecimal(52) : decimal.Zero,
					MMCPDC = reader.IsDBNull(53) == false ? reader.GetDecimal(53) : decimal.Zero,
					MMIEAA = reader.IsDBNull(54) == false ? reader.GetDecimal(54) : decimal.Zero,
					MMRIDE = reader.IsDBNull(55) == false ? reader.GetString(55).Trim() : null,
					MMRIDC = reader.IsDBNull(56) == false ? reader.GetDecimal(56) : decimal.Zero,
					MMGRTI = reader.IsDBNull(57) == false ? reader.GetString(57).Trim() : null,
					MMGRTS = reader.IsDBNull(58) == false ? reader.GetString(58).Trim() : null,
					MMEXPD = reader.IsDBNull(59) == false ? reader.GetDecimal(59) : decimal.Zero,
					MMITRF = reader.IsDBNull(60) == false ? reader.GetString(60).Trim() : null,
					MMPRCM = reader.IsDBNull(61) == false ? reader.GetString(61).Trim() : null,
					MMGRMT = reader.IsDBNull(62) == false ? reader.GetString(62).Trim() : null,
					MMHAZI = reader.IsDBNull(63) == false ? reader.GetDecimal(63) : decimal.Zero,
					MMSALE = reader.IsDBNull(64) == false ? reader.GetDecimal(64) : decimal.Zero,
					MMFRAG = reader.IsDBNull(65) == false ? reader.GetDecimal(65) : decimal.Zero,
					MMTAXC = reader.IsDBNull(66) == false ? reader.GetString(66).Trim() : null,
					MMRGDT = reader.IsDBNull(67) == false ? reader.GetDecimal(67) : decimal.Zero,
					MMRGTM = reader.IsDBNull(68) == false ? reader.GetDecimal(68) : decimal.Zero,
					MMLMDT = reader.IsDBNull(69) == false ? reader.GetDecimal(69) : decimal.Zero,
					MMCHNO = reader.IsDBNull(70) == false ? reader.GetDecimal(70) : decimal.Zero,
					MMCHID = reader.IsDBNull(71) == false ? reader.GetString(71).Trim() : null
				});
			}

			connection.Close();

			return rows.FirstOrDefault();
		}
	}
}
