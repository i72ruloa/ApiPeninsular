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
	public class DalOCUSMA : IDalOCUSMA
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalOCUSMA() { }

		public OCUSMA GetByConoCuno(decimal cono, string cuno)
		{
			var rows = new List<OCUSMA>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT OKCONO, OKDIVI, OKSTAT, OKCUNO, OKCUCL, OKCUTP, OKALCU, OKCUNM, OKCUA1, OKCUA2, OKCUA3, OKCUA4, OKADID, OKADBO, OKPHNO, OKPHN2, OKTFNO, OKCORG, OKCOR2, OKYREF, OKYRE2, OKOREF, OKCUSU, OKEXCD, OKTEPY, OKOT75, OKTECD, OKTEDL, OKMODL, OKSMCD, OKRESP, OKRONO, OKDIPC, OKDISY, OKDIGC, OKVTCD, OKVTTP, OKCUCD, OKCRTP, OKPRRF, OKPRR2, OKPRR3, OKPRR4, OKPRR5, OKPRVG, OKBREC, OKDTFM, OKEDIT, OKORTP, OKWHLO, OKPRIC, OKSDST, OKCSCD, OKAGNT, OKAGN2, OKAGN3, OKAGN4, OKAGN5, OKAGN6, OKAGN7, OKINSU, OKPYNO, OKCUST, OKTEPA, OKLHCD, OKCRLM, OKCRL2, OKCRL3, OKBLCD, OKPRIO, OKTBLG, OKTOIN, OKTDIN, OKLIDT, OKININ, OKACRF, OKAICD, OKBOCD, OKFRE1, OKFRE2, OKBGRP, OKDOGR, OKBLII, OKIICT, OKCLCD, OKBLPR, OKRMCT, OKBLAC, OKADCA, OKPYDI, OKPONO, OKAUGI, OKAGPA, OKCCUS, OKWAYB, OKADTG, OKODTG, OKMAIL, OKENHD, OKEURI, OKEDIP, OKCFC1, OKCFC2, OKCFC3, OKCFC4, OKCFC5, OKCFC6, OKCFC7, OKCFC8, OKCFC9, OKCFC0, OKLSID, OKLSAD, OKMEAL, OKVRNO, OKAGCH, OKAGCT, OKDUCD, OKUSR1, OKUSR2, OKUSR3, OKDTE1, OKDTE2, OKDTE3, OKCDRC, OKINCO, OKINSN, OKCUIC, OKINSS, OKNALI, OKDTL1, OKUSL1, OKINLI, OKDTL2, OKUSL2, OKVRCD, OKEDES, OKROUT, OKRODN, OKULZO, OKECLC, OKECF1, OKECF2, OKECF3, OKECF4, OKECF5, OKPYCD, OKGRPY, OKTXID, OKSERC, OKSRES, OKTECH, OKTRTI, OKLZON, OKDIST, OKTVCD, OKSOTP, OKMTIC, OKPWMT, OKBPCD, OKBPEX, OKACHK, OKTINC, OKBUSE, OKTCEX, OKPYOP, OKALWT, OKPOPN, OKSOOP, OKPRS1, OKPRS2, OKPRS3, OKPRS4, OKPRS5, OKDMSO, OKLSOI, OKODUD, OKODUE, OKEALO, OKECAR, OKGEOC, OKTECN, OKTEEC, OKAGPY, OKAGCP, OKAGAC, OKAGBP, OKACLB, OKAACB, OKAGPN, OKAGBG, OKAGPG, OKAGCA, OKAGTD, OKAGTN, OKINRC, OKCESA, OKCHSY, OKTAXC, OKHAFE, OKOT89, OKRGDT, OKRGTM, OKLMDT, OKCHNO, OKCHID
                                FROM MVXBDTA.OCUSMA 
                                WHERE OKCONO = ? AND OKCUNO = ?"
			};

			command.Parameters.AddWithValue("@Cono", cono);
			command.Parameters.AddWithValue("@Cuno", cuno);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new OCUSMA
				{
					OKCONO = reader.IsDBNull(0) == false ? reader.GetDecimal(0) : decimal.Zero,
					OKDIVI = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					OKSTAT = reader.IsDBNull(2) == false ? reader.GetString(2).Trim() : null,
					OKCUNO = reader.IsDBNull(3) == false ? reader.GetString(3).Trim() : null,
					OKCUCL = reader.IsDBNull(4) == false ? reader.GetString(4).Trim() : null,
					OKCUTP = reader.IsDBNull(5) == false ? reader.GetDecimal(5) : decimal.Zero,
					OKALCU = reader.IsDBNull(6) == false ? reader.GetString(6).Trim() : null,
					OKCUNM = reader.IsDBNull(7) == false ? reader.GetString(7).Trim() : null,
					OKCUA1 = reader.IsDBNull(8) == false ? reader.GetString(8).Trim() : null,
					OKCUA2 = reader.IsDBNull(9) == false ? reader.GetString(9).Trim() : null,
					OKCUA3 = reader.IsDBNull(10) == false ? reader.GetString(10).Trim() : null,
					OKCUA4 = reader.IsDBNull(11) == false ? reader.GetString(11).Trim() : null,
					OKADID = reader.IsDBNull(12) == false ? reader.GetString(12).Trim() : null,
					OKADBO = reader.IsDBNull(13) == false ? reader.GetDecimal(13) : decimal.Zero,
					OKPHNO = reader.IsDBNull(14) == false ? reader.GetString(14).Trim() : null,
					OKPHN2 = reader.IsDBNull(15) == false ? reader.GetString(15).Trim() : null,
					OKTFNO = reader.IsDBNull(16) == false ? reader.GetString(16).Trim() : null,
					OKCORG = reader.IsDBNull(17) == false ? reader.GetString(17).Trim() : null,
					OKCOR2 = reader.IsDBNull(18) == false ? reader.GetString(18).Trim() : null,
					OKYREF = reader.IsDBNull(19) == false ? reader.GetString(19).Trim() : null,
					OKYRE2 = reader.IsDBNull(20) == false ? reader.GetString(20).Trim() : null,
					OKOREF = reader.IsDBNull(21) == false ? reader.GetString(21).Trim() : null,
					OKCUSU = reader.IsDBNull(22) == false ? reader.GetString(22).Trim() : null,
					OKEXCD = reader.IsDBNull(23) == false ? reader.GetString(23).Trim() : null,
					OKTEPY = reader.IsDBNull(24) == false ? reader.GetString(24).Trim() : null,
					OKOT75 = reader.IsDBNull(25) == false ? reader.GetDecimal(25) : decimal.Zero,
					OKTECD = reader.IsDBNull(26) == false ? reader.GetString(26).Trim() : null,
					OKTEDL = reader.IsDBNull(27) == false ? reader.GetString(27).Trim() : null,
					OKMODL = reader.IsDBNull(28) == false ? reader.GetString(28).Trim() : null,
					OKSMCD = reader.IsDBNull(29) == false ? reader.GetString(29).Trim() : null,
					OKRESP = reader.IsDBNull(30) == false ? reader.GetString(30).Trim() : null,
					OKRONO = reader.IsDBNull(31) == false ? reader.GetString(31).Trim() : null,
					OKDIPC = reader.IsDBNull(32) == false ? reader.GetDecimal(32) : decimal.Zero,
					OKDISY = reader.IsDBNull(33) == false ? reader.GetString(33).Trim() : null,
					OKDIGC = reader.IsDBNull(34) == false ? reader.GetString(34).Trim() : null,
					OKVTCD = reader.IsDBNull(35) == false ? reader.GetDecimal(35) : decimal.Zero,
					OKVTTP = reader.IsDBNull(36) == false ? reader.GetString(36).Trim() : null,
					OKCUCD = reader.IsDBNull(37) == false ? reader.GetString(37).Trim() : null,
					OKCRTP = reader.IsDBNull(38) == false ? reader.GetDecimal(38) : decimal.Zero,
					OKPRRF = reader.IsDBNull(39) == false ? reader.GetString(39).Trim() : null,
					OKPRR2 = reader.IsDBNull(40) == false ? reader.GetString(40).Trim() : null,
					OKPRR3 = reader.IsDBNull(41) == false ? reader.GetString(41).Trim() : null,
					OKPRR4 = reader.IsDBNull(42) == false ? reader.GetString(42).Trim() : null,
					OKPRR5 = reader.IsDBNull(43) == false ? reader.GetString(43).Trim() : null,
					OKPRVG = reader.IsDBNull(44) == false ? reader.GetString(44).Trim() : null,
					OKBREC = reader.IsDBNull(45) == false ? reader.GetString(45).Trim() : null,
					OKDTFM = reader.IsDBNull(46) == false ? reader.GetString(46).Trim() : null,
					OKEDIT = reader.IsDBNull(47) == false ? reader.GetString(47).Trim() : null,
					OKORTP = reader.IsDBNull(48) == false ? reader.GetString(48).Trim() : null,
					OKWHLO = reader.IsDBNull(49) == false ? reader.GetString(49).Trim() : null,
					OKPRIC = reader.IsDBNull(50) == false ? reader.GetDecimal(50) : decimal.Zero,
					OKSDST = reader.IsDBNull(51) == false ? reader.GetString(51).Trim() : null,
					OKCSCD = reader.IsDBNull(52) == false ? reader.GetString(52).Trim() : null,
					OKAGNT = reader.IsDBNull(53) == false ? reader.GetString(53).Trim() : null,
					OKAGN2 = reader.IsDBNull(54) == false ? reader.GetString(54).Trim() : null,
					OKAGN3 = reader.IsDBNull(55) == false ? reader.GetString(55).Trim() : null,
					OKAGN4 = reader.IsDBNull(56) == false ? reader.GetString(56).Trim() : null,
					OKAGN5 = reader.IsDBNull(57) == false ? reader.GetString(57).Trim() : null,
					OKAGN6 = reader.IsDBNull(58) == false ? reader.GetString(58).Trim() : null,
					OKAGN7 = reader.IsDBNull(59) == false ? reader.GetString(59).Trim() : null,
					OKINSU = reader.IsDBNull(60) == false ? reader.GetString(60).Trim() : null,
					OKPYNO = reader.IsDBNull(61) == false ? reader.GetString(61).Trim() : null,
					OKCUST = reader.IsDBNull(62) == false ? reader.GetString(62).Trim() : null,
					OKTEPA = reader.IsDBNull(63) == false ? reader.GetString(63).Trim() : null,
					OKLHCD = reader.IsDBNull(64) == false ? reader.GetString(64).Trim() : null,
					OKCRLM = reader.IsDBNull(65) == false ? reader.GetDecimal(65) : decimal.Zero,
					OKCRL2 = reader.IsDBNull(66) == false ? reader.GetDecimal(66) : decimal.Zero,
					OKCRL3 = reader.IsDBNull(67) == false ? reader.GetDecimal(67) : decimal.Zero,
					OKBLCD = reader.IsDBNull(68) == false ? reader.GetDecimal(68) : decimal.Zero,
					OKPRIO = reader.IsDBNull(69) == false ? reader.GetDecimal(69) : decimal.Zero,
					OKTBLG = reader.IsDBNull(70) == false ? reader.GetDecimal(70) : decimal.Zero,
					OKTOIN = reader.IsDBNull(71) == false ? reader.GetDecimal(71) : decimal.Zero,
					OKTDIN = reader.IsDBNull(72) == false ? reader.GetDecimal(72) : decimal.Zero,
					OKLIDT = reader.IsDBNull(73) == false ? reader.GetDecimal(73) : decimal.Zero,
					OKININ = reader.IsDBNull(74) == false ? reader.GetDecimal(74) : decimal.Zero,
					OKACRF = reader.IsDBNull(75) == false ? reader.GetString(75).Trim() : null,
					OKAICD = reader.IsDBNull(76) == false ? reader.GetDecimal(76) : decimal.Zero,
					OKBOCD = reader.IsDBNull(77) == false ? reader.GetDecimal(77) : decimal.Zero,
					OKFRE1 = reader.IsDBNull(78) == false ? reader.GetString(78).Trim() : null,
					OKFRE2 = reader.IsDBNull(79) == false ? reader.GetString(79).Trim() : null,
					OKBGRP = reader.IsDBNull(80) == false ? reader.GetString(80).Trim() : null,
					OKDOGR = reader.IsDBNull(81) == false ? reader.GetString(81).Trim() : null,
					OKBLII = reader.IsDBNull(82) == false ? reader.GetDecimal(82) : decimal.Zero,
					OKIICT = reader.IsDBNull(83) == false ? reader.GetString(83).Trim() : null,
					OKCLCD = reader.IsDBNull(84) == false ? reader.GetDecimal(84) : decimal.Zero,
					OKBLPR = reader.IsDBNull(85) == false ? reader.GetDecimal(85) : decimal.Zero,
					OKRMCT = reader.IsDBNull(86) == false ? reader.GetString(86).Trim() : null,
					OKBLAC = reader.IsDBNull(87) == false ? reader.GetDecimal(87) : decimal.Zero,
					OKADCA = reader.IsDBNull(88) == false ? reader.GetString(88).Trim() : null,
					OKPYDI = reader.IsDBNull(89) == false ? reader.GetString(89).Trim() : null,
					OKPONO = reader.IsDBNull(90) == false ? reader.GetString(90).Trim() : null,
					OKAUGI = reader.IsDBNull(91) == false ? reader.GetDecimal(91) : decimal.Zero,
					OKAGPA = reader.IsDBNull(92) == false ? reader.GetDecimal(92) : decimal.Zero,
					OKCCUS = reader.IsDBNull(93) == false ? reader.GetString(93).Trim() : null,
					OKWAYB = reader.IsDBNull(94) == false ? reader.GetDecimal(94) : decimal.Zero,
					OKADTG = reader.IsDBNull(95) == false ? reader.GetDecimal(95) : decimal.Zero,
					OKODTG = reader.IsDBNull(96) == false ? reader.GetDecimal(96) : decimal.Zero,
					OKMAIL = reader.IsDBNull(97) == false ? reader.GetDecimal(97) : decimal.Zero,
					OKENHD = reader.IsDBNull(98) == false ? reader.GetDecimal(98) : decimal.Zero,
					OKEURI = reader.IsDBNull(99) == false ? reader.GetDecimal(99) : decimal.Zero,
					OKEDIP = reader.IsDBNull(100) == false ? reader.GetDecimal(100) : decimal.Zero,
					OKCFC1 = reader.IsDBNull(101) == false ? reader.GetString(101).Trim() : null,
					OKCFC2 = reader.IsDBNull(102) == false ? reader.GetDecimal(102) : decimal.Zero,
					OKCFC3 = reader.IsDBNull(103) == false ? reader.GetString(103).Trim() : null,
					OKCFC4 = reader.IsDBNull(104) == false ? reader.GetString(104).Trim() : null,
					OKCFC5 = reader.IsDBNull(105) == false ? reader.GetString(105).Trim() : null,
					OKCFC6 = reader.IsDBNull(106) == false ? reader.GetString(106).Trim() : null,
					OKCFC7 = reader.IsDBNull(107) == false ? reader.GetDecimal(107) : decimal.Zero,
					OKCFC8 = reader.IsDBNull(108) == false ? reader.GetString(108).Trim() : null,
					OKCFC9 = reader.IsDBNull(109) == false ? reader.GetString(109).Trim() : null,
					OKCFC0 = reader.IsDBNull(110) == false ? reader.GetString(110).Trim() : null,
					OKLSID = reader.IsDBNull(111) == false ? reader.GetString(111).Trim() : null,
					OKLSAD = reader.IsDBNull(112) == false ? reader.GetString(112).Trim() : null,
					OKMEAL = reader.IsDBNull(113) == false ? reader.GetString(113).Trim() : null,
					OKVRNO = reader.IsDBNull(114) == false ? reader.GetString(114).Trim() : null,
					OKAGCH = reader.IsDBNull(115) == false ? reader.GetDecimal(115) : decimal.Zero,
					OKAGCT = reader.IsDBNull(116) == false ? reader.GetDecimal(116) : decimal.Zero,
					OKDUCD = reader.IsDBNull(117) == false ? reader.GetDecimal(117) : decimal.Zero,
					OKUSR1 = reader.IsDBNull(118) == false ? reader.GetString(118).Trim() : null,
					OKUSR2 = reader.IsDBNull(119) == false ? reader.GetString(119).Trim() : null,
					OKUSR3 = reader.IsDBNull(120) == false ? reader.GetString(120).Trim() : null,
					OKDTE1 = reader.IsDBNull(121) == false ? reader.GetDecimal(121) : decimal.Zero,
					OKDTE2 = reader.IsDBNull(122) == false ? reader.GetDecimal(122) : decimal.Zero,
					OKDTE3 = reader.IsDBNull(123) == false ? reader.GetDecimal(123) : decimal.Zero,
					OKCDRC = reader.IsDBNull(124) == false ? reader.GetString(124).Trim() : null,
					OKINCO = reader.IsDBNull(125) == false ? reader.GetString(125).Trim() : null,
					OKINSN = reader.IsDBNull(126) == false ? reader.GetString(126).Trim() : null,
					OKCUIC = reader.IsDBNull(127) == false ? reader.GetString(127).Trim() : null,
					OKINSS = reader.IsDBNull(128) == false ? reader.GetDecimal(128) : decimal.Zero,
					OKNALI = reader.IsDBNull(129) == false ? reader.GetDecimal(129) : decimal.Zero,
					OKDTL1 = reader.IsDBNull(130) == false ? reader.GetDecimal(130) : decimal.Zero,
					OKUSL1 = reader.IsDBNull(131) == false ? reader.GetString(131).Trim() : null,
					OKINLI = reader.IsDBNull(132) == false ? reader.GetDecimal(132) : decimal.Zero,
					OKDTL2 = reader.IsDBNull(133) == false ? reader.GetDecimal(133) : decimal.Zero,
					OKUSL2 = reader.IsDBNull(134) == false ? reader.GetString(134).Trim() : null,
					OKVRCD = reader.IsDBNull(135) == false ? reader.GetString(135).Trim() : null,
					OKEDES = reader.IsDBNull(136) == false ? reader.GetString(136).Trim() : null,
					OKROUT = reader.IsDBNull(137) == false ? reader.GetString(137).Trim() : null,
					OKRODN = reader.IsDBNull(138) == false ? reader.GetDecimal(138) : decimal.Zero,
					OKULZO = reader.IsDBNull(139) == false ? reader.GetString(139).Trim() : null,
					OKECLC = reader.IsDBNull(140) == false ? reader.GetString(140).Trim() : null,
					OKECF1 = reader.IsDBNull(141) == false ? reader.GetString(141).Trim() : null,
					OKECF2 = reader.IsDBNull(142) == false ? reader.GetString(142).Trim() : null,
					OKECF3 = reader.IsDBNull(143) == false ? reader.GetString(143).Trim() : null,
					OKECF4 = reader.IsDBNull(144) == false ? reader.GetString(144).Trim() : null,
					OKECF5 = reader.IsDBNull(145) == false ? reader.GetString(145).Trim() : null,
					OKPYCD = reader.IsDBNull(146) == false ? reader.GetString(146).Trim() : null,
					OKGRPY = reader.IsDBNull(147) == false ? reader.GetDecimal(147) : decimal.Zero,
					OKTXID = reader.IsDBNull(148) == false ? reader.GetDecimal(148) : decimal.Zero,
					OKSERC = reader.IsDBNull(149) == false ? reader.GetDecimal(149) : decimal.Zero,
					OKSRES = reader.IsDBNull(150) == false ? reader.GetString(150).Trim() : null,
					OKTECH = reader.IsDBNull(151) == false ? reader.GetString(151).Trim() : null,
					OKTRTI = reader.IsDBNull(152) == false ? reader.GetDecimal(152) : decimal.Zero,
					OKLZON = reader.IsDBNull(153) == false ? reader.GetDecimal(153) : decimal.Zero,
					OKDIST = reader.IsDBNull(154) == false ? reader.GetDecimal(154) : decimal.Zero,
					OKTVCD = reader.IsDBNull(155) == false ? reader.GetString(155).Trim() : null,
					OKSOTP = reader.IsDBNull(156) == false ? reader.GetString(156).Trim() : null,
					OKMTIC = reader.IsDBNull(157) == false ? reader.GetDecimal(157) : decimal.Zero,
					OKPWMT = reader.IsDBNull(158) == false ? reader.GetString(158).Trim() : null,
					OKBPCD = reader.IsDBNull(159) == false ? reader.GetDecimal(159) : decimal.Zero,
					OKBPEX = reader.IsDBNull(160) == false ? reader.GetDecimal(160) : decimal.Zero,
					OKACHK = reader.IsDBNull(161) == false ? reader.GetDecimal(161) : decimal.Zero,
					OKTINC = reader.IsDBNull(162) == false ? reader.GetDecimal(162) : decimal.Zero,
					OKBUSE = reader.IsDBNull(163) == false ? reader.GetDecimal(163) : decimal.Zero,
					OKTCEX = reader.IsDBNull(164) == false ? reader.GetDecimal(164) : decimal.Zero,
					OKPYOP = reader.IsDBNull(165) == false ? reader.GetDecimal(165) : decimal.Zero,
					OKALWT = reader.IsDBNull(166) == false ? reader.GetDecimal(166) : decimal.Zero,
					OKPOPN = reader.IsDBNull(167) == false ? reader.GetString(167).Trim() : null,
					OKSOOP = reader.IsDBNull(168) == false ? reader.GetDecimal(168) : decimal.Zero,
					OKPRS1 = reader.IsDBNull(169) == false ? reader.GetString(169).Trim() : null,
					OKPRS2 = reader.IsDBNull(170) == false ? reader.GetString(170).Trim() : null,
					OKPRS3 = reader.IsDBNull(171) == false ? reader.GetString(171).Trim() : null,
					OKPRS4 = reader.IsDBNull(172) == false ? reader.GetString(172).Trim() : null,
					OKPRS5 = reader.IsDBNull(173) == false ? reader.GetString(173).Trim() : null,
					OKDMSO = reader.IsDBNull(174) == false ? reader.GetString(174).Trim() : null,
					OKLSOI = reader.IsDBNull(175) == false ? reader.GetDecimal(175) : decimal.Zero,
					OKODUD = reader.IsDBNull(176) == false ? reader.GetDecimal(176) : decimal.Zero,
					OKODUE = reader.IsDBNull(177) == false ? reader.GetDecimal(177) : decimal.Zero,
					OKEALO = reader.IsDBNull(178) == false ? reader.GetDecimal(178) : decimal.Zero,
					OKECAR = reader.IsDBNull(179) == false ? reader.GetString(179).Trim() : null,
					OKGEOC = reader.IsDBNull(180) == false ? reader.GetDecimal(180) : decimal.Zero,
					OKTECN = reader.IsDBNull(181) == false ? reader.GetString(181).Trim() : null,
					OKTEEC = reader.IsDBNull(182) == false ? reader.GetDecimal(182) : decimal.Zero,
					OKAGPY = reader.IsDBNull(183) == false ? reader.GetString(183).Trim() : null,
					OKAGCP = reader.IsDBNull(184) == false ? reader.GetString(184).Trim() : null,
					OKAGAC = reader.IsDBNull(185) == false ? reader.GetString(185).Trim() : null,
					OKAGBP = reader.IsDBNull(186) == false ? reader.GetString(186).Trim() : null,
					OKACLB = reader.IsDBNull(187) == false ? reader.GetString(187).Trim() : null,
					OKAACB = reader.IsDBNull(188) == false ? reader.GetString(188).Trim() : null,
					OKAGPN = reader.IsDBNull(189) == false ? reader.GetString(189).Trim() : null,
					OKAGBG = reader.IsDBNull(190) == false ? reader.GetDecimal(190) : decimal.Zero,
					OKAGPG = reader.IsDBNull(191) == false ? reader.GetDecimal(191) : decimal.Zero,
					OKAGCA = reader.IsDBNull(192) == false ? reader.GetDecimal(192) : decimal.Zero,
					OKAGTD = reader.IsDBNull(193) == false ? reader.GetDecimal(193) : decimal.Zero,
					OKAGTN = reader.IsDBNull(194) == false ? reader.GetDecimal(194) : decimal.Zero,
					OKINRC = reader.IsDBNull(195) == false ? reader.GetString(195).Trim() : null,
					OKCESA = reader.IsDBNull(196) == false ? reader.GetString(196).Trim() : null,
					OKCHSY = reader.IsDBNull(197) == false ? reader.GetString(197).Trim() : null,
					OKTAXC = reader.IsDBNull(198) == false ? reader.GetString(198).Trim() : null,
					OKHAFE = reader.IsDBNull(199) == false ? reader.GetString(199).Trim() : null,
					OKOT89 = reader.IsDBNull(200) == false ? reader.GetDecimal(200) : decimal.Zero,
					OKRGDT = reader.IsDBNull(201) == false ? reader.GetDecimal(201) : decimal.Zero,
					OKRGTM = reader.IsDBNull(202) == false ? reader.GetDecimal(202) : decimal.Zero,
					OKLMDT = reader.IsDBNull(203) == false ? reader.GetDecimal(203) : decimal.Zero,
					OKCHNO = reader.IsDBNull(204) == false ? reader.GetDecimal(204) : decimal.Zero,
					OKCHID = reader.IsDBNull(205) == false ? reader.GetString(205).Trim() : null
				});
			}

			connection.Close();

			return rows.FirstOrDefault();
		}
	}
}
