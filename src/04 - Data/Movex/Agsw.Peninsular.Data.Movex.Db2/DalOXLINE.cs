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
	public class DalOXLINE : IDalOXLINE
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalOXLINE() { }

		public List<OXLINE> GetByCono(decimal cono, string orno, decimal ponr, decimal posx)
		{
			var rows = new List<OXLINE>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT OBCONO, OBDIVI, OBORNO, OBPONR, OBPOSX, OBLTYP, OBORST, OBFACI, OBWHLO, OBITNO, OBREPI, OBITDS, OBTEDS, OBORQT, OBORQA, OBRNQT, OBRNQA, OBALQT, OBALQA, OBPLQT, OBPLQA, OBDLQT, OBDLQA, OBIVQT, OBIVQA, OBDCCD, OBALUN, OBDCCA, OBCOFA, OBDMCF, OBSPUN, OBPCOF, OBDCCS, OBCOFS, OBDMCS, OBPOPN, OBALWT, OBALWQ, OBSAPR, OBSACD, OBPRMO, OBDIC1, OBDIC2, OBDIC3, OBDIC4, OBDIC5, OBDIC6, OBDIP1, OBDIP2, OBDIP3, OBDIP4, OBDIP5, OBDIP6, OBDIA1, OBDIA2, OBDIA3, OBDIA4, OBDIA5, OBDIA6, OBCMP1, OBCMP2, OBCMP3, OBCMP4, OBCMP5, OBCMP6, OBDIBE, OBDIRE, OBDCHA, OBDPST, OBDDSU, OBIDSC, OBACRF, OBOTDI, OBDWDT, OBDWHM, OBCODT, OBCOHM, OBDWDZ, OBDWHZ, OBCODZ, OBCOHZ, OBTIZO, OBDLTS, OBSTCD, OBPRCH, OBRORC, OBRORN, OBRORL, OBUCOS, OBCOCD, OBUCCD, OBCMNO, OBHDPR, OBCFIN, OBECVS, OBVTCD, OBJDCD, OBDLSP, OBLNAM, OBLNA2, OBDINR, OBDISX, OBAGNO, OBBAGC, OBBAGD, OBPRRF, OBNTCD, OBCNQT, OBEDFP, OBSMCD, OBBNCD, OBPRAC, OBVRCD, OBECLC, OBORCO, OBPRTX, OBPOTX, OBDTID, OBDELS, OBE0PA, OBDSGP, OBMOYE, OBPUSN, OBPUTP, OBQTQL, OBTEPA, OBPACT, OBCUPA, OBD1QT, OBCUNO, OBCUOR, OBCUPO, OBCUSX, OBSMCC, OBRSCD, OBMUFT, OBINPR, OBCUCT, OBABNO, OBPROJ, OBELNO, OBBPAT, OBBPST, OBNOAA, OBCPRE, OBHAFE, OBCAWE, OBWHSL, OBBANO, OBCAMU, OBSEA1, OBADID, OBROUT, OBRODN, OBDSDT, OBDSHM, OBDSTX, OBDEFC, OBPLDT, OBPLHM, OBSRCD, OBSPLC, OBDLBU, OBSPOS, OBRGDT, OBRGTM, OBLMDT, OBCHNO, OBCHID
                                FROM MVXADTAPRD.OXLINE 
                                WHERE OBCONO = ? AND OBORNO = ? AND OBPONR = ? AND OBPOSX = ?"
			};

			command.Parameters.AddWithValue("@Cono", cono);
			command.Parameters.AddWithValue("@Orno", orno);
			command.Parameters.AddWithValue("@Ponr", ponr);
			command.Parameters.AddWithValue("@Posx", posx);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new OXLINE
				{
					OBCONO = reader.IsDBNull(0) == false ? reader.GetDecimal(0) : decimal.Zero,
					OBDIVI = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					OBORNO = reader.IsDBNull(2) == false ? reader.GetString(2).Trim() : null,
					OBPONR = reader.IsDBNull(3) == false ? reader.GetDecimal(3) : decimal.Zero,
					OBPOSX = reader.IsDBNull(4) == false ? reader.GetDecimal(4) : decimal.Zero,
					OBLTYP = reader.IsDBNull(5) == false ? reader.GetString(5).Trim() : null,
					OBORST = reader.IsDBNull(6) == false ? reader.GetString(6).Trim() : null,
					OBFACI = reader.IsDBNull(7) == false ? reader.GetString(7).Trim() : null,
					OBWHLO = reader.IsDBNull(8) == false ? reader.GetString(8).Trim() : null,
					OBITNO = reader.IsDBNull(9) == false ? reader.GetString(9).Trim() : null,
					OBREPI = reader.IsDBNull(10) == false ? reader.GetString(10).Trim() : null,
					OBITDS = reader.IsDBNull(11) == false ? reader.GetString(11).Trim() : null,
					OBTEDS = reader.IsDBNull(12) == false ? reader.GetString(12).Trim() : null,
					OBORQT = reader.IsDBNull(13) == false ? reader.GetDecimal(13) : decimal.Zero,
					OBORQA = reader.IsDBNull(14) == false ? reader.GetDecimal(14) : decimal.Zero,
					OBRNQT = reader.IsDBNull(15) == false ? reader.GetDecimal(15) : decimal.Zero,
					OBRNQA = reader.IsDBNull(16) == false ? reader.GetDecimal(16) : decimal.Zero,
					OBALQT = reader.IsDBNull(17) == false ? reader.GetDecimal(17) : decimal.Zero,
					OBALQA = reader.IsDBNull(18) == false ? reader.GetDecimal(18) : decimal.Zero,
					OBPLQT = reader.IsDBNull(19) == false ? reader.GetDecimal(19) : decimal.Zero,
					OBPLQA = reader.IsDBNull(20) == false ? reader.GetDecimal(20) : decimal.Zero,
					OBDLQT = reader.IsDBNull(21) == false ? reader.GetDecimal(21) : decimal.Zero,
					OBDLQA = reader.IsDBNull(22) == false ? reader.GetDecimal(22) : decimal.Zero,
					OBIVQT = reader.IsDBNull(23) == false ? reader.GetDecimal(23) : decimal.Zero,
					OBIVQA = reader.IsDBNull(24) == false ? reader.GetDecimal(24) : decimal.Zero,
					OBDCCD = reader.IsDBNull(25) == false ? reader.GetDecimal(25) : decimal.Zero,
					OBALUN = reader.IsDBNull(26) == false ? reader.GetString(26).Trim() : null,
					OBDCCA = reader.IsDBNull(27) == false ? reader.GetDecimal(27) : decimal.Zero,
					OBCOFA = reader.IsDBNull(28) == false ? reader.GetDecimal(28) : decimal.Zero,
					OBDMCF = reader.IsDBNull(29) == false ? reader.GetDecimal(29) : decimal.Zero,
					OBSPUN = reader.IsDBNull(30) == false ? reader.GetString(30).Trim() : null,
					OBPCOF = reader.IsDBNull(31) == false ? reader.GetDecimal(31) : decimal.Zero,
					OBDCCS = reader.IsDBNull(32) == false ? reader.GetDecimal(32) : decimal.Zero,
					OBCOFS = reader.IsDBNull(33) == false ? reader.GetDecimal(33) : decimal.Zero,
					OBDMCS = reader.IsDBNull(34) == false ? reader.GetDecimal(34) : decimal.Zero,
					OBPOPN = reader.IsDBNull(35) == false ? reader.GetString(35).Trim() : null,
					OBALWT = reader.IsDBNull(36) == false ? reader.GetDecimal(36) : decimal.Zero,
					OBALWQ = reader.IsDBNull(37) == false ? reader.GetString(37).Trim() : null,
					OBSAPR = reader.IsDBNull(38) == false ? reader.GetDecimal(38) : decimal.Zero,
					OBSACD = reader.IsDBNull(39) == false ? reader.GetDecimal(39) : decimal.Zero,
					OBPRMO = reader.IsDBNull(40) == false ? reader.GetString(40).Trim() : null,
					OBDIC1 = reader.IsDBNull(41) == false ? reader.GetDecimal(41) : decimal.Zero,
					OBDIC2 = reader.IsDBNull(42) == false ? reader.GetDecimal(42) : decimal.Zero,
					OBDIC3 = reader.IsDBNull(43) == false ? reader.GetDecimal(43) : decimal.Zero,
					OBDIC4 = reader.IsDBNull(44) == false ? reader.GetDecimal(44) : decimal.Zero,
					OBDIC5 = reader.IsDBNull(45) == false ? reader.GetDecimal(45) : decimal.Zero,
					OBDIC6 = reader.IsDBNull(46) == false ? reader.GetDecimal(46) : decimal.Zero,
					OBDIP1 = reader.IsDBNull(47) == false ? reader.GetDecimal(47) : decimal.Zero,
					OBDIP2 = reader.IsDBNull(48) == false ? reader.GetDecimal(48) : decimal.Zero,
					OBDIP3 = reader.IsDBNull(49) == false ? reader.GetDecimal(49) : decimal.Zero,
					OBDIP4 = reader.IsDBNull(50) == false ? reader.GetDecimal(50) : decimal.Zero,
					OBDIP5 = reader.IsDBNull(51) == false ? reader.GetDecimal(51) : decimal.Zero,
					OBDIP6 = reader.IsDBNull(52) == false ? reader.GetDecimal(52) : decimal.Zero,
					OBDIA1 = reader.IsDBNull(53) == false ? reader.GetDecimal(53) : decimal.Zero,
					OBDIA2 = reader.IsDBNull(54) == false ? reader.GetDecimal(54) : decimal.Zero,
					OBDIA3 = reader.IsDBNull(55) == false ? reader.GetDecimal(55) : decimal.Zero,
					OBDIA4 = reader.IsDBNull(56) == false ? reader.GetDecimal(56) : decimal.Zero,
					OBDIA5 = reader.IsDBNull(57) == false ? reader.GetDecimal(57) : decimal.Zero,
					OBDIA6 = reader.IsDBNull(58) == false ? reader.GetDecimal(58) : decimal.Zero,
					OBCMP1 = reader.IsDBNull(59) == false ? reader.GetString(59).Trim() : null,
					OBCMP2 = reader.IsDBNull(60) == false ? reader.GetString(60).Trim() : null,
					OBCMP3 = reader.IsDBNull(61) == false ? reader.GetString(61).Trim() : null,
					OBCMP4 = reader.IsDBNull(62) == false ? reader.GetString(62).Trim() : null,
					OBCMP5 = reader.IsDBNull(63) == false ? reader.GetString(63).Trim() : null,
					OBCMP6 = reader.IsDBNull(64) == false ? reader.GetString(64).Trim() : null,
					OBDIBE = reader.IsDBNull(65) == false ? reader.GetString(65).Trim() : null,
					OBDIRE = reader.IsDBNull(66) == false ? reader.GetString(66).Trim() : null,
					OBDCHA = reader.IsDBNull(67) == false ? reader.GetDecimal(67) : decimal.Zero,
					OBDPST = reader.IsDBNull(68) == false ? reader.GetDecimal(68) : decimal.Zero,
					OBDDSU = reader.IsDBNull(69) == false ? reader.GetDecimal(69) : decimal.Zero,
					OBIDSC = reader.IsDBNull(70) == false ? reader.GetDecimal(70) : decimal.Zero,
					OBACRF = reader.IsDBNull(71) == false ? reader.GetString(71).Trim() : null,
					OBOTDI = reader.IsDBNull(72) == false ? reader.GetDecimal(72) : decimal.Zero,
					OBDWDT = reader.IsDBNull(73) == false ? reader.GetDecimal(73) : decimal.Zero,
					OBDWHM = reader.IsDBNull(74) == false ? reader.GetDecimal(74) : decimal.Zero,
					OBCODT = reader.IsDBNull(75) == false ? reader.GetDecimal(75) : decimal.Zero,
					OBCOHM = reader.IsDBNull(76) == false ? reader.GetDecimal(76) : decimal.Zero,
					OBDWDZ = reader.IsDBNull(77) == false ? reader.GetDecimal(77) : decimal.Zero,
					OBDWHZ = reader.IsDBNull(78) == false ? reader.GetDecimal(78) : decimal.Zero,
					OBCODZ = reader.IsDBNull(79) == false ? reader.GetDecimal(79) : decimal.Zero,
					OBCOHZ = reader.IsDBNull(80) == false ? reader.GetDecimal(80) : decimal.Zero,
					OBTIZO = reader.IsDBNull(81) == false ? reader.GetString(81).Trim() : null,
					OBDLTS = reader.IsDBNull(82) == false ? reader.GetDecimal(82) : decimal.Zero,
					OBSTCD = reader.IsDBNull(83) == false ? reader.GetDecimal(83) : decimal.Zero,
					OBPRCH = reader.IsDBNull(84) == false ? reader.GetDecimal(84) : decimal.Zero,
					OBRORC = reader.IsDBNull(85) == false ? reader.GetDecimal(85) : decimal.Zero,
					OBRORN = reader.IsDBNull(86) == false ? reader.GetString(86).Trim() : null,
					OBRORL = reader.IsDBNull(87) == false ? reader.GetDecimal(87) : decimal.Zero,
					OBUCOS = reader.IsDBNull(88) == false ? reader.GetDecimal(88) : decimal.Zero,
					OBCOCD = reader.IsDBNull(89) == false ? reader.GetDecimal(89) : decimal.Zero,
					OBUCCD = reader.IsDBNull(90) == false ? reader.GetDecimal(90) : decimal.Zero,
					OBCMNO = reader.IsDBNull(91) == false ? reader.GetString(91).Trim() : null,
					OBHDPR = reader.IsDBNull(92) == false ? reader.GetString(92).Trim() : null,
					OBCFIN = reader.IsDBNull(93) == false ? reader.GetDecimal(93) : decimal.Zero,
					OBECVS = reader.IsDBNull(94) == false ? reader.GetDecimal(94) : decimal.Zero,
					OBVTCD = reader.IsDBNull(95) == false ? reader.GetDecimal(95) : decimal.Zero,
					OBJDCD = reader.IsDBNull(96) == false ? reader.GetString(96).Trim() : null,
					OBDLSP = reader.IsDBNull(97) == false ? reader.GetString(97).Trim() : null,
					OBLNAM = reader.IsDBNull(98) == false ? reader.GetDecimal(98) : decimal.Zero,
					OBLNA2 = reader.IsDBNull(99) == false ? reader.GetDecimal(99) : decimal.Zero,
					OBDINR = reader.IsDBNull(100) == false ? reader.GetDecimal(100) : decimal.Zero,
					OBDISX = reader.IsDBNull(101) == false ? reader.GetDecimal(101) : decimal.Zero,
					OBAGNO = reader.IsDBNull(102) == false ? reader.GetString(102).Trim() : null,
					OBBAGC = reader.IsDBNull(103) == false ? reader.GetString(103).Trim() : null,
					OBBAGD = reader.IsDBNull(104) == false ? reader.GetDecimal(104) : decimal.Zero,
					OBPRRF = reader.IsDBNull(105) == false ? reader.GetString(105).Trim() : null,
					OBNTCD = reader.IsDBNull(106) == false ? reader.GetDecimal(106) : decimal.Zero,
					OBCNQT = reader.IsDBNull(107) == false ? reader.GetDecimal(107) : decimal.Zero,
					OBEDFP = reader.IsDBNull(108) == false ? reader.GetDecimal(108) : decimal.Zero,
					OBSMCD = reader.IsDBNull(109) == false ? reader.GetString(109).Trim() : null,
					OBBNCD = reader.IsDBNull(110) == false ? reader.GetDecimal(110) : decimal.Zero,
					OBPRAC = reader.IsDBNull(111) == false ? reader.GetDecimal(111) : decimal.Zero,
					OBVRCD = reader.IsDBNull(112) == false ? reader.GetString(112).Trim() : null,
					OBECLC = reader.IsDBNull(113) == false ? reader.GetString(113).Trim() : null,
					OBORCO = reader.IsDBNull(114) == false ? reader.GetString(114).Trim() : null,
					OBPRTX = reader.IsDBNull(115) == false ? reader.GetDecimal(115) : decimal.Zero,
					OBPOTX = reader.IsDBNull(116) == false ? reader.GetDecimal(116) : decimal.Zero,
					OBDTID = reader.IsDBNull(117) == false ? reader.GetDecimal(117) : decimal.Zero,
					OBDELS = reader.IsDBNull(118) == false ? reader.GetDecimal(118) : decimal.Zero,
					OBE0PA = reader.IsDBNull(119) == false ? reader.GetString(119).Trim() : null,
					OBDSGP = reader.IsDBNull(120) == false ? reader.GetString(120).Trim() : null,
					OBMOYE = reader.IsDBNull(121) == false ? reader.GetString(121).Trim() : null,
					OBPUSN = reader.IsDBNull(122) == false ? reader.GetString(122).Trim() : null,
					OBPUTP = reader.IsDBNull(123) == false ? reader.GetDecimal(123) : decimal.Zero,
					OBQTQL = reader.IsDBNull(124) == false ? reader.GetDecimal(124) : decimal.Zero,
					OBTEPA = reader.IsDBNull(125) == false ? reader.GetString(125).Trim() : null,
					OBPACT = reader.IsDBNull(126) == false ? reader.GetString(126).Trim() : null,
					OBCUPA = reader.IsDBNull(127) == false ? reader.GetString(127).Trim() : null,
					OBD1QT = reader.IsDBNull(128) == false ? reader.GetDecimal(128) : decimal.Zero,
					OBCUNO = reader.IsDBNull(129) == false ? reader.GetString(129).Trim() : null,
					OBCUOR = reader.IsDBNull(130) == false ? reader.GetString(130).Trim() : null,
					OBCUPO = reader.IsDBNull(131) == false ? reader.GetDecimal(131) : decimal.Zero,
					OBCUSX = reader.IsDBNull(132) == false ? reader.GetDecimal(132) : decimal.Zero,
					OBSMCC = reader.IsDBNull(133) == false ? reader.GetDecimal(133) : decimal.Zero,
					OBRSCD = reader.IsDBNull(134) == false ? reader.GetString(134).Trim() : null,
					OBMUFT = reader.IsDBNull(135) == false ? reader.GetDecimal(135) : decimal.Zero,
					OBINPR = reader.IsDBNull(136) == false ? reader.GetDecimal(136) : decimal.Zero,
					OBCUCT = reader.IsDBNull(137) == false ? reader.GetString(137).Trim() : null,
					OBABNO = reader.IsDBNull(138) == false ? reader.GetDecimal(138) : decimal.Zero,
					OBPROJ = reader.IsDBNull(139) == false ? reader.GetString(139).Trim() : null,
					OBELNO = reader.IsDBNull(140) == false ? reader.GetString(140).Trim() : null,
					OBBPAT = reader.IsDBNull(141) == false ? reader.GetString(141).Trim() : null,
					OBBPST = reader.IsDBNull(142) == false ? reader.GetDecimal(142) : decimal.Zero,
					OBNOAA = reader.IsDBNull(143) == false ? reader.GetDecimal(143) : decimal.Zero,
					OBCPRE = reader.IsDBNull(144) == false ? reader.GetString(144).Trim() : null,
					OBHAFE = reader.IsDBNull(145) == false ? reader.GetString(145).Trim() : null,
					OBCAWE = reader.IsDBNull(146) == false ? reader.GetDecimal(146) : decimal.Zero,
					OBWHSL = reader.IsDBNull(147) == false ? reader.GetString(147).Trim() : null,
					OBBANO = reader.IsDBNull(148) == false ? reader.GetString(148).Trim() : null,
					OBCAMU = reader.IsDBNull(149) == false ? reader.GetString(149).Trim() : null,
					OBSEA1 = reader.IsDBNull(150) == false ? reader.GetString(150).Trim() : null,
					OBADID = reader.IsDBNull(151) == false ? reader.GetString(151).Trim() : null,
					OBROUT = reader.IsDBNull(152) == false ? reader.GetString(152).Trim() : null,
					OBRODN = reader.IsDBNull(153) == false ? reader.GetDecimal(153) : decimal.Zero,
					OBDSDT = reader.IsDBNull(154) == false ? reader.GetDecimal(154) : decimal.Zero,
					OBDSHM = reader.IsDBNull(155) == false ? reader.GetDecimal(155) : decimal.Zero,
					OBDSTX = reader.IsDBNull(156) == false ? reader.GetString(156).Trim() : null,
					OBDEFC = reader.IsDBNull(157) == false ? reader.GetDecimal(157) : decimal.Zero,
					OBPLDT = reader.IsDBNull(158) == false ? reader.GetDecimal(158) : decimal.Zero,
					OBPLHM = reader.IsDBNull(159) == false ? reader.GetDecimal(159) : decimal.Zero,
					OBSRCD = reader.IsDBNull(160) == false ? reader.GetDecimal(160) : decimal.Zero,
					OBSPLC = reader.IsDBNull(161) == false ? reader.GetString(161).Trim() : null,
					OBDLBU = reader.IsDBNull(162) == false ? reader.GetDecimal(162) : decimal.Zero,
					OBSPOS = reader.IsDBNull(163) == false ? reader.GetDecimal(163) : decimal.Zero,
					OBRGDT = reader.IsDBNull(164) == false ? reader.GetDecimal(164) : decimal.Zero,
					OBRGTM = reader.IsDBNull(165) == false ? reader.GetDecimal(165) : decimal.Zero,
					OBLMDT = reader.IsDBNull(166) == false ? reader.GetDecimal(166) : decimal.Zero,
					OBCHNO = reader.IsDBNull(167) == false ? reader.GetDecimal(167) : decimal.Zero,
					OBCHID = reader.IsDBNull(168) == false ? reader.GetString(168).Trim() : null,
				});
			}

			connection.Close();

			return rows;
		}

		public int Insert(OXLINE entity)
		{
			var connection = new OdbcConnection(Settings.ConnectionString);
			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"INSERT INTO MVXBDTA.OXLINE (OBCONO, OBDIVI, OBORNO, OBPONR, OBPOSX, OBLTYP, OBORST, OBFACI, OBWHLO, OBITNO, OBREPI, OBITDS, OBTEDS, OBORQT, OBORQA, OBRNQT, OBRNQA, OBALQT, OBALQA, OBPLQT, OBPLQA, OBDLQT, OBDLQA, OBIVQT, OBIVQA, OBDCCD, OBALUN, OBDCCA, OBCOFA, OBDMCF, OBSPUN, OBPCOF, OBDCCS, OBCOFS, OBDMCS, OBPOPN, OBALWT, OBALWQ, OBSAPR, OBSACD, OBPRMO, OBDIC1, OBDIC2, OBDIC3, OBDIC4, OBDIC5, OBDIC6, OBDIP1, OBDIP2, OBDIP3, OBDIP4, OBDIP5, OBDIP6, OBDIA1, OBDIA2, OBDIA3, OBDIA4, OBDIA5, OBDIA6, OBCMP1, OBCMP2, OBCMP3, OBCMP4, OBCMP5, OBCMP6, OBDIBE, OBDIRE, OBDCHA, OBDPST, OBDDSU, OBIDSC, OBACRF, OBOTDI, OBDWDT, OBDWHM, OBCODT, OBCOHM, OBDWDZ, OBDWHZ, OBCODZ, OBCOHZ, OBTIZO, OBDLTS, OBSTCD, OBPRCH, OBRORC, OBRORN, OBRORL, OBUCOS, OBCOCD, OBUCCD, OBCMNO, OBHDPR, OBCFIN, OBECVS, OBVTCD, OBJDCD, OBDLSP, OBLNAM, OBLNA2, OBDINR, OBDISX, OBAGNO, OBBAGC, OBBAGD, OBPRRF, OBNTCD, OBCNQT, OBEDFP, OBSMCD, OBBNCD, OBPRAC, OBVRCD, OBECLC, OBORCO, OBPRTX, OBPOTX, OBDTID, OBDELS, OBE0PA, OBDSGP, OBMOYE, OBPUSN, OBPUTP, OBQTQL, OBTEPA, OBPACT, OBCUPA, OBD1QT, OBCUNO, OBCUOR, OBCUPO, OBCUSX, OBSMCC, OBRSCD, OBMUFT, OBINPR, OBCUCT, OBABNO, OBPROJ, OBELNO, OBBPAT, OBBPST, OBNOAA, OBCPRE, OBHAFE, OBCAWE, OBWHSL, OBBANO, OBCAMU, OBSEA1, OBADID, OBROUT, OBRODN, OBDSDT, OBDSHM, OBDSTX, OBDEFC, OBPLDT, OBPLHM, OBSRCD, OBSPLC, OBDLBU, OBSPOS, OBRGDT, OBRGTM, OBLMDT, OBCHNO, OBCHID)
                                VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"
			};

			command.Parameters.AddWithValue("@OBCONO", entity.OBCONO);
			command.Parameters.AddWithValue("@OBDIVI", entity.OBDIVI);
			command.Parameters.AddWithValue("@OBORNO", entity.OBORNO);
			command.Parameters.AddWithValue("@OBPONR", entity.OBPONR);
			command.Parameters.AddWithValue("@OBPOSX", entity.OBPOSX);
			command.Parameters.AddWithValue("@OBLTYP", entity.OBLTYP);
			command.Parameters.AddWithValue("@OBORST", entity.OBORST);
			command.Parameters.AddWithValue("@OBFACI", entity.OBFACI);
			command.Parameters.AddWithValue("@OBWHLO", entity.OBWHLO);
			command.Parameters.AddWithValue("@OBITNO", entity.OBITNO);
			command.Parameters.AddWithValue("@OBREPI", entity.OBREPI);
			command.Parameters.AddWithValue("@OBITDS", entity.OBITDS);
			command.Parameters.AddWithValue("@OBTEDS", entity.OBTEDS);
			command.Parameters.AddWithValue("@OBORQT", entity.OBORQT);
			command.Parameters.AddWithValue("@OBORQA", entity.OBORQA);
			command.Parameters.AddWithValue("@OBRNQT", entity.OBRNQT);
			command.Parameters.AddWithValue("@OBRNQA", entity.OBRNQA);
			command.Parameters.AddWithValue("@OBALQT", entity.OBALQT);
			command.Parameters.AddWithValue("@OBALQA", entity.OBALQA);
			command.Parameters.AddWithValue("@OBPLQT", entity.OBPLQT);
			command.Parameters.AddWithValue("@OBPLQA", entity.OBPLQA);
			command.Parameters.AddWithValue("@OBDLQT", entity.OBDLQT);
			command.Parameters.AddWithValue("@OBDLQA", entity.OBDLQA);
			command.Parameters.AddWithValue("@OBIVQT", entity.OBIVQT);
			command.Parameters.AddWithValue("@OBIVQA", entity.OBIVQA);
			command.Parameters.AddWithValue("@OBDCCD", entity.OBDCCD);
			command.Parameters.AddWithValue("@OBALUN", entity.OBALUN);
			command.Parameters.AddWithValue("@OBDCCA", entity.OBDCCA);
			command.Parameters.AddWithValue("@OBCOFA", entity.OBCOFA);
			command.Parameters.AddWithValue("@OBDMCF", entity.OBDMCF);
			command.Parameters.AddWithValue("@OBSPUN", entity.OBSPUN);
			command.Parameters.AddWithValue("@OBPCOF", entity.OBPCOF);
			command.Parameters.AddWithValue("@OBDCCS", entity.OBDCCS);
			command.Parameters.AddWithValue("@OBCOFS", entity.OBCOFS);
			command.Parameters.AddWithValue("@OBDMCS", entity.OBDMCS);
			command.Parameters.AddWithValue("@OBPOPN", entity.OBPOPN);
			command.Parameters.AddWithValue("@OBALWT", entity.OBALWT);
			command.Parameters.AddWithValue("@OBALWQ", entity.OBALWQ);
			command.Parameters.AddWithValue("@OBSAPR", entity.OBSAPR);
			command.Parameters.AddWithValue("@OBSACD", entity.OBSACD);
			command.Parameters.AddWithValue("@OBPRMO", entity.OBPRMO);
			command.Parameters.AddWithValue("@OBDIC1", entity.OBDIC1);
			command.Parameters.AddWithValue("@OBDIC2", entity.OBDIC2);
			command.Parameters.AddWithValue("@OBDIC3", entity.OBDIC3);
			command.Parameters.AddWithValue("@OBDIC4", entity.OBDIC4);
			command.Parameters.AddWithValue("@OBDIC5", entity.OBDIC5);
			command.Parameters.AddWithValue("@OBDIC6", entity.OBDIC6);
			command.Parameters.AddWithValue("@OBDIP1", entity.OBDIP1);
			command.Parameters.AddWithValue("@OBDIP2", entity.OBDIP2);
			command.Parameters.AddWithValue("@OBDIP3", entity.OBDIP3);
			command.Parameters.AddWithValue("@OBDIP4", entity.OBDIP4);
			command.Parameters.AddWithValue("@OBDIP5", entity.OBDIP5);
			command.Parameters.AddWithValue("@OBDIP6", entity.OBDIP6);
			command.Parameters.AddWithValue("@OBDIA1", entity.OBDIA1);
			command.Parameters.AddWithValue("@OBDIA2", entity.OBDIA2);
			command.Parameters.AddWithValue("@OBDIA3", entity.OBDIA3);
			command.Parameters.AddWithValue("@OBDIA4", entity.OBDIA4);
			command.Parameters.AddWithValue("@OBDIA5", entity.OBDIA5);
			command.Parameters.AddWithValue("@OBDIA6", entity.OBDIA6);
			command.Parameters.AddWithValue("@OBCMP1", entity.OBCMP1);
			command.Parameters.AddWithValue("@OBCMP2", entity.OBCMP2);
			command.Parameters.AddWithValue("@OBCMP3", entity.OBCMP3);
			command.Parameters.AddWithValue("@OBCMP4", entity.OBCMP4);
			command.Parameters.AddWithValue("@OBCMP5", entity.OBCMP5);
			command.Parameters.AddWithValue("@OBCMP6", entity.OBCMP6);
			command.Parameters.AddWithValue("@OBDIBE", entity.OBDIBE);
			command.Parameters.AddWithValue("@OBDIRE", entity.OBDIRE);
			command.Parameters.AddWithValue("@OBDCHA", entity.OBDCHA);
			command.Parameters.AddWithValue("@OBDPST", entity.OBDPST);
			command.Parameters.AddWithValue("@OBDDSU", entity.OBDDSU);
			command.Parameters.AddWithValue("@OBIDSC", entity.OBIDSC);
			command.Parameters.AddWithValue("@OBACRF", entity.OBACRF);
			command.Parameters.AddWithValue("@OBOTDI", entity.OBOTDI);
			command.Parameters.AddWithValue("@OBDWDT", entity.OBDWDT);
			command.Parameters.AddWithValue("@OBDWHM", entity.OBDWHM);
			command.Parameters.AddWithValue("@OBCODT", entity.OBCODT);
			command.Parameters.AddWithValue("@OBCOHM", entity.OBCOHM);
			command.Parameters.AddWithValue("@OBDWDZ", entity.OBDWDZ);
			command.Parameters.AddWithValue("@OBDWHZ", entity.OBDWHZ);
			command.Parameters.AddWithValue("@OBCODZ", entity.OBCODZ);
			command.Parameters.AddWithValue("@OBCOHZ", entity.OBCOHZ);
			command.Parameters.AddWithValue("@OBTIZO", entity.OBTIZO);
			command.Parameters.AddWithValue("@OBDLTS", entity.OBDLTS);
			command.Parameters.AddWithValue("@OBSTCD", entity.OBSTCD);
			command.Parameters.AddWithValue("@OBPRCH", entity.OBPRCH);
			command.Parameters.AddWithValue("@OBRORC", entity.OBRORC);
			command.Parameters.AddWithValue("@OBRORN", entity.OBRORN);
			command.Parameters.AddWithValue("@OBRORL", entity.OBRORL);
			command.Parameters.AddWithValue("@OBUCOS", entity.OBUCOS);
			command.Parameters.AddWithValue("@OBCOCD", entity.OBCOCD);
			command.Parameters.AddWithValue("@OBUCCD", entity.OBUCCD);
			command.Parameters.AddWithValue("@OBCMNO", entity.OBCMNO);
			command.Parameters.AddWithValue("@OBHDPR", entity.OBHDPR);
			command.Parameters.AddWithValue("@OBCFIN", entity.OBCFIN);
			command.Parameters.AddWithValue("@OBECVS", entity.OBECVS);
			command.Parameters.AddWithValue("@OBVTCD", entity.OBVTCD);
			command.Parameters.AddWithValue("@OBJDCD", entity.OBJDCD);
			command.Parameters.AddWithValue("@OBDLSP", entity.OBDLSP);
			command.Parameters.AddWithValue("@OBLNAM", entity.OBLNAM);
			command.Parameters.AddWithValue("@OBLNA2", entity.OBLNA2);
			command.Parameters.AddWithValue("@OBDINR", entity.OBDINR);
			command.Parameters.AddWithValue("@OBDISX", entity.OBDISX);
			command.Parameters.AddWithValue("@OBAGNO", entity.OBAGNO);
			command.Parameters.AddWithValue("@OBBAGC", entity.OBBAGC);
			command.Parameters.AddWithValue("@OBBAGD", entity.OBBAGD);
			command.Parameters.AddWithValue("@OBPRRF", entity.OBPRRF);
			command.Parameters.AddWithValue("@OBNTCD", entity.OBNTCD);
			command.Parameters.AddWithValue("@OBCNQT", entity.OBCNQT);
			command.Parameters.AddWithValue("@OBEDFP", entity.OBEDFP);
			command.Parameters.AddWithValue("@OBSMCD", entity.OBSMCD);
			command.Parameters.AddWithValue("@OBBNCD", entity.OBBNCD);
			command.Parameters.AddWithValue("@OBPRAC", entity.OBPRAC);
			command.Parameters.AddWithValue("@OBVRCD", entity.OBVRCD);
			command.Parameters.AddWithValue("@OBECLC", entity.OBECLC);
			command.Parameters.AddWithValue("@OBORCO", entity.OBORCO);
			command.Parameters.AddWithValue("@OBPRTX", entity.OBPRTX);
			command.Parameters.AddWithValue("@OBPOTX", entity.OBPOTX);
			command.Parameters.AddWithValue("@OBDTID", entity.OBDTID);
			command.Parameters.AddWithValue("@OBDELS", entity.OBDELS);
			command.Parameters.AddWithValue("@OBE0PA", entity.OBE0PA);
			command.Parameters.AddWithValue("@OBDSGP", entity.OBDSGP);
			command.Parameters.AddWithValue("@OBMOYE", entity.OBMOYE);
			command.Parameters.AddWithValue("@OBPUSN", entity.OBPUSN);
			command.Parameters.AddWithValue("@OBPUTP", entity.OBPUTP);
			command.Parameters.AddWithValue("@OBQTQL", entity.OBQTQL);
			command.Parameters.AddWithValue("@OBTEPA", entity.OBTEPA);
			command.Parameters.AddWithValue("@OBPACT", entity.OBPACT);
			command.Parameters.AddWithValue("@OBCUPA", entity.OBCUPA);
			command.Parameters.AddWithValue("@OBD1QT", entity.OBD1QT);
			command.Parameters.AddWithValue("@OBCUNO", entity.OBCUNO);
			command.Parameters.AddWithValue("@OBCUOR", entity.OBCUOR);
			command.Parameters.AddWithValue("@OBCUPO", entity.OBCUPO);
			command.Parameters.AddWithValue("@OBCUSX", entity.OBCUSX);
			command.Parameters.AddWithValue("@OBSMCC", entity.OBSMCC);
			command.Parameters.AddWithValue("@OBRSCD", entity.OBRSCD);
			command.Parameters.AddWithValue("@OBMUFT", entity.OBMUFT);
			command.Parameters.AddWithValue("@OBINPR", entity.OBINPR);
			command.Parameters.AddWithValue("@OBCUCT", entity.OBCUCT);
			command.Parameters.AddWithValue("@OBABNO", entity.OBABNO);
			command.Parameters.AddWithValue("@OBPROJ", entity.OBPROJ);
			command.Parameters.AddWithValue("@OBELNO", entity.OBELNO);
			command.Parameters.AddWithValue("@OBBPAT", entity.OBBPAT);
			command.Parameters.AddWithValue("@OBBPST", entity.OBBPST);
			command.Parameters.AddWithValue("@OBNOAA", entity.OBNOAA);
			command.Parameters.AddWithValue("@OBCPRE", entity.OBCPRE);
			command.Parameters.AddWithValue("@OBHAFE", entity.OBHAFE);
			command.Parameters.AddWithValue("@OBCAWE", entity.OBCAWE);
			command.Parameters.AddWithValue("@OBWHSL", entity.OBWHSL);
			command.Parameters.AddWithValue("@OBBANO", entity.OBBANO);
			command.Parameters.AddWithValue("@OBCAMU", entity.OBCAMU);
			command.Parameters.AddWithValue("@OBSEA1", entity.OBSEA1);
			command.Parameters.AddWithValue("@OBADID", entity.OBADID);
			command.Parameters.AddWithValue("@OBROUT", entity.OBROUT);
			command.Parameters.AddWithValue("@OBRODN", entity.OBRODN);
			command.Parameters.AddWithValue("@OBDSDT", entity.OBDSDT);
			command.Parameters.AddWithValue("@OBDSHM", entity.OBDSHM);
			command.Parameters.AddWithValue("@OBDSTX", entity.OBDSTX);
			command.Parameters.AddWithValue("@OBDEFC", entity.OBDEFC);
			command.Parameters.AddWithValue("@OBPLDT", entity.OBPLDT);
			command.Parameters.AddWithValue("@OBPLHM", entity.OBPLHM);
			command.Parameters.AddWithValue("@OBSRCD", entity.OBSRCD);
			command.Parameters.AddWithValue("@OBSPLC", entity.OBSPLC);
			command.Parameters.AddWithValue("@OBDLBU", entity.OBDLBU);
			command.Parameters.AddWithValue("@OBSPOS", entity.OBSPOS);
			command.Parameters.AddWithValue("@OBRGDT", entity.OBRGDT);
			command.Parameters.AddWithValue("@OBRGTM", entity.OBRGTM);
			command.Parameters.AddWithValue("@OBLMDT", entity.OBLMDT);
			command.Parameters.AddWithValue("@OBCHNO", entity.OBCHNO);
			command.Parameters.AddWithValue("@OBCHID", entity.OBCHID);

			var response = command.ExecuteNonQuery();
			connection.Close();
			return response;
		}

		#region Comprobar posible Duplicidad de pedidos de cliente 
		public int GetCustomerNumber(decimal cono , string faci , string cuor)
		{
			var connection = new OdbcConnection(Settings.ConnectionString);
			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT  * FROM MVXBDTA.OXLINE WHERE
				OBCONO=? AND OBCUOR = ? AND OBFACI = ?)"
			};

			command.Parameters.AddWithValue("@OBCONO", cono);
			command.Parameters.AddWithValue("@OBCUOR", faci);
			command.Parameters.AddWithValue("@OBFACI", cuor);

			var response = command.ExecuteNonQuery();
			connection.Close();
			return response;
		}
		#endregion
	}
}
