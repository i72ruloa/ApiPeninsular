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
	public class DalCMNDIV : IDalCMNDIV
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalCMNDIV() { }

		public CMNDIV GetByConoDivi(decimal cono, string divi)
		{
			var rows = new List<CMNDIV>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT CCCONO, CCDIVI, CCCONM, CCTX15, CCROW2, CCROW3, CCFACI, CCWHLO, CCDTFM, CCACGR, CCLOCD, CCTATM, CCISTA, CCRAEM, CCNPT1, CCNPT2, CCNPT3, CCNPT4, CCNPT5, CCDMCU, CCPTMP, CCPTOI, CCPTFA, CCPTPA, CCPTEI, CCVDME, CCVRNO, CCCOA1, CCCOA2, CCCOA3, CCCOA4, CCPHNO, CCPHN2, CCTLNO, CCTFNO, CCOREF, CCCSCD, CCLL01, CCLL02, CCLL03, CCLL04, CCLL05, CCLL06, CCLL07, CCLL08, CCLL09, CCLL10, CCCDCD, CCFIRM, CCPSND, CCVRNL, CCRROF, CCUNST, CCGEOC, CCCONL, CCMXAP, CCMXAR, CCMXAT, CCMXBU, CCMXCA, CCMXCF, CCMXCP, CCMXCR, CCMXDC, CCMXDO, CCMXDP, CCMXDR, CCMXDT, CCMXDS, CCMXEC, CCMXED, CCMXEM, CCMXEP, CCMXET, CCMXEV, CCMXFA, CCMXFC, CCMXGL, CCMXGM, CCMXIC, CCMXIP, CCMXJO, CCMXJQ, CCMXLI, CCMXMA, CCMXMC, CCMXMD, CCMXMF, CCMXMI, CCMXMM, CCMXMN, CCMXMO, CCMXMP, CCMXMQ, CCMXMS, CCMXOC, CCMXOD, CCMXOI, CCMXOQ, CCMXOS, CCMXPA, CCMXPC, CCMXPD, CCMXPM, CCMXPO, CCMXPP, CCMXPQ, CCMXPR, CCMXPS, CCMXQP, CCMXRC, CCMXRG, CCMXRM, CCMXRP, CCMXRR, CCMXRS, CCMXSA, CCMXSB, CCMXSE, CCMXSO, CCMXSP, CCMXTA, CCMXTE, CCMXTM, CCMXTP, CCMXWO, CCMXWP, CCMXWT, CCMXV1, CCMXV2, CCTXID, CCRGDT, CCRGTM, CCLMDT, CCCHNO, CCCHID
                                FROM MVXBENV.CMNDIV 
                                WHERE CCCONO = ? AND CCDIVI = ?"
			};

			command.Parameters.AddWithValue("@Cono", cono);
			command.Parameters.AddWithValue("@Divi", divi);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new CMNDIV
				{
					CCCONO = reader.IsDBNull(0) == false ? reader.GetDecimal(0) : decimal.Zero,
					CCDIVI = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					CCCONM = reader.IsDBNull(2) == false ? reader.GetString(2).Trim() : null,
					CCTX15 = reader.IsDBNull(3) == false ? reader.GetString(3).Trim() : null,
					CCROW2 = reader.IsDBNull(4) == false ? reader.GetString(4).Trim() : null,
					CCROW3 = reader.IsDBNull(5) == false ? reader.GetString(5).Trim() : null,
					CCFACI = reader.IsDBNull(6) == false ? reader.GetString(6).Trim() : null,
					CCWHLO = reader.IsDBNull(7) == false ? reader.GetString(7).Trim() : null,
					CCDTFM = reader.IsDBNull(8) == false ? reader.GetString(8).Trim() : null,
					CCACGR = reader.IsDBNull(9) == false ? reader.GetString(9).Trim() : null,
					CCLOCD = reader.IsDBNull(10) == false ? reader.GetString(10).Trim() : null,
					CCTATM = reader.IsDBNull(11) == false ? reader.GetDecimal(11) : decimal.Zero,
					CCISTA = reader.IsDBNull(12) == false ? reader.GetDecimal(12) : decimal.Zero,
					CCRAEM = reader.IsDBNull(13) == false ? reader.GetDecimal(13) : decimal.Zero,
					CCNPT1 = reader.IsDBNull(14) == false ? reader.GetDecimal(14) : decimal.Zero,
					CCNPT2 = reader.IsDBNull(15) == false ? reader.GetDecimal(15) : decimal.Zero,
					CCNPT3 = reader.IsDBNull(16) == false ? reader.GetDecimal(16) : decimal.Zero,
					CCNPT4 = reader.IsDBNull(17) == false ? reader.GetDecimal(17) : decimal.Zero,
					CCNPT5 = reader.IsDBNull(18) == false ? reader.GetDecimal(18) : decimal.Zero,
					CCDMCU = reader.IsDBNull(19) == false ? reader.GetDecimal(19) : decimal.Zero,
					CCPTMP = reader.IsDBNull(20) == false ? reader.GetDecimal(20) : decimal.Zero,
					CCPTOI = reader.IsDBNull(21) == false ? reader.GetDecimal(21) : decimal.Zero,
					CCPTFA = reader.IsDBNull(22) == false ? reader.GetDecimal(22) : decimal.Zero,
					CCPTPA = reader.IsDBNull(23) == false ? reader.GetDecimal(23) : decimal.Zero,
					CCPTEI = reader.IsDBNull(24) == false ? reader.GetDecimal(24) : decimal.Zero,
					CCVDME = reader.IsDBNull(25) == false ? reader.GetDecimal(25) : decimal.Zero,
					CCVRNO = reader.IsDBNull(26) == false ? reader.GetString(26).Trim() : null,
					CCCOA1 = reader.IsDBNull(27) == false ? reader.GetString(27).Trim() : null,
					CCCOA2 = reader.IsDBNull(28) == false ? reader.GetString(28).Trim() : null,
					CCCOA3 = reader.IsDBNull(29) == false ? reader.GetString(29).Trim() : null,
					CCCOA4 = reader.IsDBNull(30) == false ? reader.GetString(30).Trim() : null,
					CCPHNO = reader.IsDBNull(31) == false ? reader.GetString(31).Trim() : null,
					CCPHN2 = reader.IsDBNull(32) == false ? reader.GetString(32).Trim() : null,
					CCTLNO = reader.IsDBNull(33) == false ? reader.GetString(33).Trim() : null,
					CCTFNO = reader.IsDBNull(34) == false ? reader.GetString(34).Trim() : null,
					CCOREF = reader.IsDBNull(35) == false ? reader.GetString(35).Trim() : null,
					CCCSCD = reader.IsDBNull(36) == false ? reader.GetString(36).Trim() : null,
					CCLL01 = reader.IsDBNull(37) == false ? reader.GetString(37).Trim() : null,
					CCLL02 = reader.IsDBNull(38) == false ? reader.GetString(38).Trim() : null,
					CCLL03 = reader.IsDBNull(39) == false ? reader.GetString(39).Trim() : null,
					CCLL04 = reader.IsDBNull(40) == false ? reader.GetString(40).Trim() : null,
					CCLL05 = reader.IsDBNull(41) == false ? reader.GetString(41).Trim() : null,
					CCLL06 = reader.IsDBNull(42) == false ? reader.GetString(42).Trim() : null,
					CCLL07 = reader.IsDBNull(43) == false ? reader.GetString(43).Trim() : null,
					CCLL08 = reader.IsDBNull(44) == false ? reader.GetString(44).Trim() : null,
					CCLL09 = reader.IsDBNull(45) == false ? reader.GetString(45).Trim() : null,
					CCLL10 = reader.IsDBNull(46) == false ? reader.GetString(46).Trim() : null,
					CCCDCD = reader.IsDBNull(47) == false ? reader.GetDecimal(47) : decimal.Zero,
					CCFIRM = reader.IsDBNull(48) == false ? reader.GetString(48).Trim() : null,
					CCPSND = reader.IsDBNull(49) == false ? reader.GetString(49).Trim() : null,
					CCVRNL = reader.IsDBNull(50) == false ? reader.GetString(50).Trim() : null,
					CCRROF = reader.IsDBNull(51) == false ? reader.GetString(51).Trim() : null,
					CCUNST = reader.IsDBNull(52) == false ? reader.GetString(52).Trim() : null,
					CCGEOC = reader.IsDBNull(53) == false ? reader.GetDecimal(53) : decimal.Zero,
					CCCONL = reader.IsDBNull(54) == false ? reader.GetDecimal(54) : decimal.Zero,
					CCMXAP = reader.IsDBNull(55) == false ? reader.GetDecimal(55) : decimal.Zero,
					CCMXAR = reader.IsDBNull(56) == false ? reader.GetDecimal(56) : decimal.Zero,
					CCMXAT = reader.IsDBNull(57) == false ? reader.GetDecimal(57) : decimal.Zero,
					CCMXBU = reader.IsDBNull(58) == false ? reader.GetDecimal(58) : decimal.Zero,
					CCMXCA = reader.IsDBNull(59) == false ? reader.GetDecimal(59) : decimal.Zero,
					CCMXCF = reader.IsDBNull(60) == false ? reader.GetDecimal(60) : decimal.Zero,
					CCMXCP = reader.IsDBNull(61) == false ? reader.GetDecimal(61) : decimal.Zero,
					CCMXCR = reader.IsDBNull(62) == false ? reader.GetDecimal(62) : decimal.Zero,
					CCMXDC = reader.IsDBNull(63) == false ? reader.GetDecimal(63) : decimal.Zero,
					CCMXDO = reader.IsDBNull(64) == false ? reader.GetDecimal(64) : decimal.Zero,
					CCMXDP = reader.IsDBNull(65) == false ? reader.GetDecimal(65) : decimal.Zero,
					CCMXDR = reader.IsDBNull(66) == false ? reader.GetDecimal(66) : decimal.Zero,
					CCMXDT = reader.IsDBNull(67) == false ? reader.GetDecimal(67) : decimal.Zero,
					CCMXDS = reader.IsDBNull(68) == false ? reader.GetDecimal(68) : decimal.Zero,
					CCMXEC = reader.IsDBNull(69) == false ? reader.GetDecimal(69) : decimal.Zero,
					CCMXED = reader.IsDBNull(70) == false ? reader.GetDecimal(70) : decimal.Zero,
					CCMXEM = reader.IsDBNull(71) == false ? reader.GetDecimal(71) : decimal.Zero,
					CCMXEP = reader.IsDBNull(72) == false ? reader.GetDecimal(72) : decimal.Zero,
					CCMXET = reader.IsDBNull(73) == false ? reader.GetDecimal(73) : decimal.Zero,
					CCMXEV = reader.IsDBNull(74) == false ? reader.GetDecimal(74) : decimal.Zero,
					CCMXFA = reader.IsDBNull(75) == false ? reader.GetDecimal(75) : decimal.Zero,
					CCMXFC = reader.IsDBNull(76) == false ? reader.GetDecimal(76) : decimal.Zero,
					CCMXGL = reader.IsDBNull(77) == false ? reader.GetDecimal(77) : decimal.Zero,
					CCMXGM = reader.IsDBNull(78) == false ? reader.GetDecimal(78) : decimal.Zero,
					CCMXIC = reader.IsDBNull(79) == false ? reader.GetDecimal(79) : decimal.Zero,
					CCMXIP = reader.IsDBNull(80) == false ? reader.GetDecimal(80) : decimal.Zero,
					CCMXJO = reader.IsDBNull(81) == false ? reader.GetDecimal(81) : decimal.Zero,
					CCMXJQ = reader.IsDBNull(82) == false ? reader.GetDecimal(82) : decimal.Zero,
					CCMXLI = reader.IsDBNull(83) == false ? reader.GetDecimal(83) : decimal.Zero,
					CCMXMA = reader.IsDBNull(84) == false ? reader.GetDecimal(84) : decimal.Zero,
					CCMXMC = reader.IsDBNull(85) == false ? reader.GetDecimal(85) : decimal.Zero,
					CCMXMD = reader.IsDBNull(86) == false ? reader.GetDecimal(86) : decimal.Zero,
					CCMXMF = reader.IsDBNull(87) == false ? reader.GetDecimal(87) : decimal.Zero,
					CCMXMI = reader.IsDBNull(88) == false ? reader.GetDecimal(88) : decimal.Zero,
					CCMXMM = reader.IsDBNull(89) == false ? reader.GetDecimal(89) : decimal.Zero,
					CCMXMN = reader.IsDBNull(90) == false ? reader.GetDecimal(90) : decimal.Zero,
					CCMXMO = reader.IsDBNull(91) == false ? reader.GetDecimal(91) : decimal.Zero,
					CCMXMP = reader.IsDBNull(92) == false ? reader.GetDecimal(92) : decimal.Zero,
					CCMXMQ = reader.IsDBNull(93) == false ? reader.GetDecimal(93) : decimal.Zero,
					CCMXMS = reader.IsDBNull(94) == false ? reader.GetDecimal(94) : decimal.Zero,
					CCMXOC = reader.IsDBNull(95) == false ? reader.GetDecimal(95) : decimal.Zero,
					CCMXOD = reader.IsDBNull(96) == false ? reader.GetDecimal(96) : decimal.Zero,
					CCMXOI = reader.IsDBNull(97) == false ? reader.GetDecimal(97) : decimal.Zero,
					CCMXOQ = reader.IsDBNull(98) == false ? reader.GetDecimal(98) : decimal.Zero,
					CCMXOS = reader.IsDBNull(99) == false ? reader.GetDecimal(99) : decimal.Zero,
					CCMXPA = reader.IsDBNull(100) == false ? reader.GetDecimal(100) : decimal.Zero,
					CCMXPC = reader.IsDBNull(101) == false ? reader.GetDecimal(101) : decimal.Zero,
					CCMXPD = reader.IsDBNull(102) == false ? reader.GetDecimal(102) : decimal.Zero,
					CCMXPM = reader.IsDBNull(103) == false ? reader.GetDecimal(103) : decimal.Zero,
					CCMXPO = reader.IsDBNull(104) == false ? reader.GetDecimal(104) : decimal.Zero,
					CCMXPP = reader.IsDBNull(105) == false ? reader.GetDecimal(105) : decimal.Zero,
					CCMXPQ = reader.IsDBNull(106) == false ? reader.GetDecimal(106) : decimal.Zero,
					CCMXPR = reader.IsDBNull(107) == false ? reader.GetDecimal(107) : decimal.Zero,
					CCMXPS = reader.IsDBNull(108) == false ? reader.GetDecimal(108) : decimal.Zero,
					CCMXQP = reader.IsDBNull(109) == false ? reader.GetDecimal(109) : decimal.Zero,
					CCMXRC = reader.IsDBNull(110) == false ? reader.GetDecimal(110) : decimal.Zero,
					CCMXRG = reader.IsDBNull(111) == false ? reader.GetDecimal(111) : decimal.Zero,
					CCMXRM = reader.IsDBNull(112) == false ? reader.GetDecimal(112) : decimal.Zero,
					CCMXRP = reader.IsDBNull(113) == false ? reader.GetDecimal(113) : decimal.Zero,
					CCMXRR = reader.IsDBNull(114) == false ? reader.GetDecimal(114) : decimal.Zero,
					CCMXRS = reader.IsDBNull(115) == false ? reader.GetDecimal(115) : decimal.Zero,
					CCMXSA = reader.IsDBNull(116) == false ? reader.GetDecimal(116) : decimal.Zero,
					CCMXSB = reader.IsDBNull(117) == false ? reader.GetDecimal(117) : decimal.Zero,
					CCMXSE = reader.IsDBNull(118) == false ? reader.GetDecimal(118) : decimal.Zero,
					CCMXSO = reader.IsDBNull(119) == false ? reader.GetDecimal(119) : decimal.Zero,
					CCMXSP = reader.IsDBNull(120) == false ? reader.GetDecimal(120) : decimal.Zero,
					CCMXTA = reader.IsDBNull(121) == false ? reader.GetDecimal(121) : decimal.Zero,
					CCMXTE = reader.IsDBNull(122) == false ? reader.GetDecimal(122) : decimal.Zero,
					CCMXTM = reader.IsDBNull(123) == false ? reader.GetDecimal(123) : decimal.Zero,
					CCMXTP = reader.IsDBNull(124) == false ? reader.GetDecimal(124) : decimal.Zero,
					CCMXWO = reader.IsDBNull(125) == false ? reader.GetDecimal(125) : decimal.Zero,
					CCMXWP = reader.IsDBNull(126) == false ? reader.GetDecimal(126) : decimal.Zero,
					CCMXWT = reader.IsDBNull(127) == false ? reader.GetDecimal(127) : decimal.Zero,
					CCMXV1 = reader.IsDBNull(128) == false ? reader.GetString(128).Trim() : null,
					CCMXV2 = reader.IsDBNull(129) == false ? reader.GetString(129).Trim() : null,
					CCTXID = reader.IsDBNull(130) == false ? reader.GetDecimal(130) : decimal.Zero,
					CCRGDT = reader.IsDBNull(131) == false ? reader.GetDecimal(131) : decimal.Zero,
					CCRGTM = reader.IsDBNull(132) == false ? reader.GetDecimal(132) : decimal.Zero,
					CCLMDT = reader.IsDBNull(133) == false ? reader.GetDecimal(133) : decimal.Zero,
					CCCHNO = reader.IsDBNull(134) == false ? reader.GetDecimal(134) : decimal.Zero,
					CCCHID = reader.IsDBNull(135) == false ? reader.GetString(135).Trim() : null
				});
			}

			connection.Close();

			return rows.FirstOrDefault();
		}
	}
}
