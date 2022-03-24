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
	public class DalOXHEAD : IDalOXHEAD
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalOXHEAD() { }

		public List<OXHEAD> GetByCono(decimal cono, string orno)
		{
			var rows = new List<OXHEAD>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT OACONO, OADIVI, OAORNO, OADLIX, OAORTP, OAFACI, OAWHLO, OAORST, OAORSL, OACHL1, OACHL2, OACHL3, OACHL4, OACUNO, OAORDT, OACUDT, OARLDT, OARLHM, OARLDZ, OARLHZ, OATIZO, OATRTM, OARLFA, OARLTD, OADMDT, OACURD, OAFDDT, OAOPRI, OAAICD, OAOBLC, OAALCM, OAECTT, OATSIN, OAOT38, OALNCD, OATEPY, OATECD, OAMODL, OATEDL, OATEL2, OATEPA, OAADID, OASMCD, OAOFNO, OAOREF, OAYREF, OACUOR, OAPROJ, OAELNO, OAWCON, OAVRCD, OAFRE1, OAPYNO, OAINRC, OAAGNO, OABAGC, OABAGD, OAPRRF, OADISY, OAEXCD, OATINC, OAVTCD, OAVTTP, OALOCD, OACUCD, OADCCD, OACRTP, OAFECN, OAARAT, OADMCU, OABREC, OAAGNT, OAGRWE, OANEWE, OAVOL3, OACOAM, OABRAM, OABRLA, OANTAM, OANTLA, OARPIV, OAIPIV, OAOTBA, OAOTDP, OADICD, OACMPN, OATOPR, OANBNS, OAHOCD, OACHSY, OAECLC, OACPRE, OAHAFE, OATAXC, OAJNA, OAJNU, OATXID, OAPRTX, OAPOTX, OADTID, OAROUT, OARODN, OADLSP, OADSTX, OARGDT, OARGTM, OALMDT, OACHNO, OACHID
                                FROM MVXADTAPRD.OXHEAD 
                                WHERE OACONO = ? AND OAORNO = ?"
			};

			command.Parameters.AddWithValue("@Cono", cono);
			command.Parameters.AddWithValue("@Orno", orno);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new OXHEAD
				{
					OACONO = reader.IsDBNull(0) == false ? reader.GetDecimal(0) : decimal.Zero,
					OADIVI = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					OAORNO = reader.IsDBNull(2) == false ? reader.GetString(2).Trim() : null,
					OADLIX = reader.IsDBNull(3) == false ? reader.GetDecimal(3) : decimal.Zero,
					OAORTP = reader.IsDBNull(4) == false ? reader.GetString(4).Trim() : null,
					OAFACI = reader.IsDBNull(5) == false ? reader.GetString(5).Trim() : null,
					OAWHLO = reader.IsDBNull(6) == false ? reader.GetString(6).Trim() : null,
					OAORST = reader.IsDBNull(7) == false ? reader.GetString(7).Trim() : null,
					OAORSL = reader.IsDBNull(8) == false ? reader.GetString(8).Trim() : null,
					OACHL1 = reader.IsDBNull(9) == false ? reader.GetString(9).Trim() : null,
					OACHL2 = reader.IsDBNull(10) == false ? reader.GetString(10).Trim() : null,
					OACHL3 = reader.IsDBNull(11) == false ? reader.GetString(11).Trim() : null,
					OACHL4 = reader.IsDBNull(12) == false ? reader.GetString(12).Trim() : null,
					OACUNO = reader.IsDBNull(13) == false ? reader.GetString(13).Trim() : null,
					OAORDT = reader.IsDBNull(14) == false ? reader.GetDecimal(14) : decimal.Zero,
					OACUDT = reader.IsDBNull(15) == false ? reader.GetDecimal(15) : decimal.Zero,
					OARLDT = reader.IsDBNull(16) == false ? reader.GetDecimal(16) : decimal.Zero,
					OARLHM = reader.IsDBNull(17) == false ? reader.GetDecimal(17) : decimal.Zero,
					OARLDZ = reader.IsDBNull(18) == false ? reader.GetDecimal(18) : decimal.Zero,
					OARLHZ = reader.IsDBNull(19) == false ? reader.GetDecimal(19) : decimal.Zero,
					OATIZO = reader.IsDBNull(20) == false ? reader.GetString(20).Trim() : null,
					OATRTM = reader.IsDBNull(21) == false ? reader.GetDecimal(21) : decimal.Zero,
					OARLFA = reader.IsDBNull(22) == false ? reader.GetDecimal(22) : decimal.Zero,
					OARLTD = reader.IsDBNull(23) == false ? reader.GetDecimal(23) : decimal.Zero,
					OADMDT = reader.IsDBNull(24) == false ? reader.GetDecimal(24) : decimal.Zero,
					OACURD = reader.IsDBNull(25) == false ? reader.GetDecimal(25) : decimal.Zero,
					OAFDDT = reader.IsDBNull(26) == false ? reader.GetDecimal(26) : decimal.Zero,
					OAOPRI = reader.IsDBNull(27) == false ? reader.GetDecimal(27) : decimal.Zero,
					OAAICD = reader.IsDBNull(28) == false ? reader.GetDecimal(28) : decimal.Zero,
					OAOBLC = reader.IsDBNull(29) == false ? reader.GetDecimal(29) : decimal.Zero,
					OAALCM = reader.IsDBNull(30) == false ? reader.GetDecimal(30) : decimal.Zero,
					OAECTT = reader.IsDBNull(31) == false ? reader.GetDecimal(31) : decimal.Zero,
					OATSIN = reader.IsDBNull(32) == false ? reader.GetDecimal(32) : decimal.Zero,
					OAOT38 = reader.IsDBNull(33) == false ? reader.GetDecimal(33) : decimal.Zero,
					OALNCD = reader.IsDBNull(34) == false ? reader.GetString(34).Trim() : null,
					OATEPY = reader.IsDBNull(35) == false ? reader.GetString(35).Trim() : null,
					OATECD = reader.IsDBNull(36) == false ? reader.GetString(36).Trim() : null,
					OAMODL = reader.IsDBNull(37) == false ? reader.GetString(37).Trim() : null,
					OATEDL = reader.IsDBNull(38) == false ? reader.GetString(38).Trim() : null,
					OATEL2 = reader.IsDBNull(39) == false ? reader.GetString(39).Trim() : null,
					OATEPA = reader.IsDBNull(40) == false ? reader.GetString(40).Trim() : null,
					OAADID = reader.IsDBNull(41) == false ? reader.GetString(41).Trim() : null,
					OASMCD = reader.IsDBNull(42) == false ? reader.GetString(42).Trim() : null,
					OAOFNO = reader.IsDBNull(43) == false ? reader.GetString(43).Trim() : null,
					OAOREF = reader.IsDBNull(44) == false ? reader.GetString(44).Trim() : null,
					OAYREF = reader.IsDBNull(45) == false ? reader.GetString(45).Trim() : null,
					OACUOR = reader.IsDBNull(46) == false ? reader.GetString(46).Trim() : null,
					OAPROJ = reader.IsDBNull(47) == false ? reader.GetString(47).Trim() : null,
					OAELNO = reader.IsDBNull(48) == false ? reader.GetString(48).Trim() : null,
					OAWCON = reader.IsDBNull(49) == false ? reader.GetString(49).Trim() : null,
					OAVRCD = reader.IsDBNull(50) == false ? reader.GetString(50).Trim() : null,
					OAFRE1 = reader.IsDBNull(51) == false ? reader.GetString(51).Trim() : null,
					OAPYNO = reader.IsDBNull(52) == false ? reader.GetString(52).Trim() : null,
					OAINRC = reader.IsDBNull(53) == false ? reader.GetString(53).Trim() : null,
					OAAGNO = reader.IsDBNull(54) == false ? reader.GetString(54).Trim() : null,
					OABAGC = reader.IsDBNull(55) == false ? reader.GetString(55).Trim() : null,
					OABAGD = reader.IsDBNull(56) == false ? reader.GetDecimal(56) : decimal.Zero,
					OAPRRF = reader.IsDBNull(57) == false ? reader.GetString(57).Trim() : null,
					OADISY = reader.IsDBNull(58) == false ? reader.GetString(58).Trim() : null,
					OAEXCD = reader.IsDBNull(59) == false ? reader.GetString(59).Trim() : null,
					OATINC = reader.IsDBNull(60) == false ? reader.GetDecimal(60) : decimal.Zero,
					OAVTCD = reader.IsDBNull(61) == false ? reader.GetDecimal(61) : decimal.Zero,
					OAVTTP = reader.IsDBNull(62) == false ? reader.GetString(62).Trim() : null,
					OALOCD = reader.IsDBNull(63) == false ? reader.GetString(63).Trim() : null,
					OACUCD = reader.IsDBNull(64) == false ? reader.GetString(64).Trim() : null,
					OADCCD = reader.IsDBNull(65) == false ? reader.GetDecimal(65) : decimal.Zero,
					OACRTP = reader.IsDBNull(66) == false ? reader.GetDecimal(66) : decimal.Zero,
					OAFECN = reader.IsDBNull(67) == false ? reader.GetString(67).Trim() : null,
					OAARAT = reader.IsDBNull(68) == false ? reader.GetDecimal(68) : decimal.Zero,
					OADMCU = reader.IsDBNull(69) == false ? reader.GetDecimal(69) : decimal.Zero,
					OABREC = reader.IsDBNull(70) == false ? reader.GetString(70).Trim() : null,
					OAAGNT = reader.IsDBNull(71) == false ? reader.GetString(71).Trim() : null,
					OAGRWE = reader.IsDBNull(72) == false ? reader.GetDecimal(72) : decimal.Zero,
					OANEWE = reader.IsDBNull(73) == false ? reader.GetDecimal(73) : decimal.Zero,
					OAVOL3 = reader.IsDBNull(74) == false ? reader.GetDecimal(74) : decimal.Zero,
					OACOAM = reader.IsDBNull(75) == false ? reader.GetDecimal(75) : decimal.Zero,
					OABRAM = reader.IsDBNull(76) == false ? reader.GetDecimal(76) : decimal.Zero,
					OABRLA = reader.IsDBNull(77) == false ? reader.GetDecimal(77) : decimal.Zero,
					OANTAM = reader.IsDBNull(78) == false ? reader.GetDecimal(78) : decimal.Zero,
					OANTLA = reader.IsDBNull(79) == false ? reader.GetDecimal(79) : decimal.Zero,
					OARPIV = reader.IsDBNull(80) == false ? reader.GetDecimal(80) : decimal.Zero,
					OAIPIV = reader.IsDBNull(81) == false ? reader.GetDecimal(81) : decimal.Zero,
					OAOTBA = reader.IsDBNull(82) == false ? reader.GetDecimal(82) : decimal.Zero,
					OAOTDP = reader.IsDBNull(83) == false ? reader.GetDecimal(83) : decimal.Zero,
					OADICD = reader.IsDBNull(84) == false ? reader.GetDecimal(84) : decimal.Zero,
					OACMPN = reader.IsDBNull(85) == false ? reader.GetString(85).Trim() : null,
					OATOPR = reader.IsDBNull(86) == false ? reader.GetDecimal(86) : decimal.Zero,
					OANBNS = reader.IsDBNull(87) == false ? reader.GetDecimal(87) : decimal.Zero,
					OAHOCD = reader.IsDBNull(88) == false ? reader.GetDecimal(88) : decimal.Zero,
					OACHSY = reader.IsDBNull(89) == false ? reader.GetString(89).Trim() : null,
					OAECLC = reader.IsDBNull(90) == false ? reader.GetString(90).Trim() : null,
					OACPRE = reader.IsDBNull(91) == false ? reader.GetString(91).Trim() : null,
					OAHAFE = reader.IsDBNull(92) == false ? reader.GetString(92).Trim() : null,
					OATAXC = reader.IsDBNull(93) == false ? reader.GetString(93).Trim() : null,
					OAJNA = reader.IsDBNull(94) == false ? reader.GetString(94).Trim() : null,
					OAJNU = reader.IsDBNull(95) == false ? reader.GetDecimal(95) : decimal.Zero,
					OATXID = reader.IsDBNull(96) == false ? reader.GetDecimal(96) : decimal.Zero,
					OAPRTX = reader.IsDBNull(97) == false ? reader.GetDecimal(97) : decimal.Zero,
					OAPOTX = reader.IsDBNull(98) == false ? reader.GetDecimal(98) : decimal.Zero,
					OADTID = reader.IsDBNull(99) == false ? reader.GetDecimal(99) : decimal.Zero,
					OAROUT = reader.IsDBNull(100) == false ? reader.GetString(100).Trim() : null,
					OARODN = reader.IsDBNull(101) == false ? reader.GetDecimal(101) : decimal.Zero,
					OADLSP = reader.IsDBNull(102) == false ? reader.GetString(102).Trim() : null,
					OADSTX = reader.IsDBNull(103) == false ? reader.GetString(103).Trim() : null,
					OARGDT = reader.IsDBNull(104) == false ? reader.GetDecimal(104) : decimal.Zero,
					OARGTM = reader.IsDBNull(105) == false ? reader.GetDecimal(105) : decimal.Zero,
					OALMDT = reader.IsDBNull(106) == false ? reader.GetDecimal(106) : decimal.Zero,
					OACHNO = reader.IsDBNull(107) == false ? reader.GetDecimal(107) : decimal.Zero,
					OACHID = reader.IsDBNull(108) == false ? reader.GetString(108).Trim() : null,
				});
			}

			connection.Close();

			return rows;
		}

		public int Insert(OXHEAD entity)
		{
			var connection = new OdbcConnection(Settings.ConnectionString);
			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"INSERT INTO MVXBDTA.OXHEAD (OACONO, OADIVI, OAORNO, OADLIX, OAORTP, OAFACI, OAWHLO, OAORST, OAORSL, OACHL1, OACHL2, OACHL3, OACHL4, OACUNO, OAORDT, OACUDT, OARLDT, OARLHM, OARLDZ, OARLHZ, OATIZO, OATRTM, OARLFA, OARLTD, OADMDT, OACURD, OAFDDT, OAOPRI, OAAICD, OAOBLC, OAALCM, OAECTT, OATSIN, OAOT38, OALNCD, OATEPY, OATECD, OAMODL, OATEDL, OATEL2, OATEPA, OAADID, OASMCD, OAOFNO, OAOREF, OAYREF, OACUOR, OAPROJ, OAELNO, OAWCON, OAVRCD, OAFRE1, OAPYNO, OAINRC, OAAGNO, OABAGC, OABAGD, OAPRRF, OADISY, OAEXCD, OATINC, OAVTCD, OAVTTP, OALOCD, OACUCD, OADCCD, OACRTP, OAFECN, OAARAT, OADMCU, OABREC, OAAGNT, OAGRWE, OANEWE, OAVOL3, OACOAM, OABRAM, OABRLA, OANTAM, OANTLA, OARPIV, OAIPIV, OAOTBA, OAOTDP, OADICD, OACMPN, OATOPR, OANBNS, OAHOCD, OACHSY, OAECLC, OACPRE, OAHAFE, OATAXC, OAJNA, OAJNU, OATXID, OAPRTX, OAPOTX, OADTID, OAROUT, OARODN, OADLSP, OADSTX, OARGDT, OARGTM, OALMDT, OACHNO, OACHID)
                                VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"
			};

			command.Parameters.AddWithValue("@OACONO", entity.OACONO);
			command.Parameters.AddWithValue("@OADIVI", entity.OADIVI);
			command.Parameters.AddWithValue("@OAORNO", entity.OAORNO);
			command.Parameters.AddWithValue("@OADLIX", entity.OADLIX);
			command.Parameters.AddWithValue("@OAORTP", entity.OAORTP);
			command.Parameters.AddWithValue("@OAFACI", entity.OAFACI);
			command.Parameters.AddWithValue("@OAWHLO", entity.OAWHLO);
			command.Parameters.AddWithValue("@OAORST", entity.OAORST);
			command.Parameters.AddWithValue("@OAORSL", entity.OAORSL);
			command.Parameters.AddWithValue("@OACHL1", entity.OACHL1);
			command.Parameters.AddWithValue("@OACHL2", entity.OACHL2);
			command.Parameters.AddWithValue("@OACHL3", entity.OACHL3);
			command.Parameters.AddWithValue("@OACHL4", entity.OACHL4);
			command.Parameters.AddWithValue("@OACUNO", entity.OACUNO);
			command.Parameters.AddWithValue("@OAORDT", entity.OAORDT);
			command.Parameters.AddWithValue("@OACUDT", entity.OACUDT);
			command.Parameters.AddWithValue("@OARLDT", entity.OARLDT);
			command.Parameters.AddWithValue("@OARLHM", entity.OARLHM);
			command.Parameters.AddWithValue("@OARLDZ", entity.OARLDZ);
			command.Parameters.AddWithValue("@OARLHZ", entity.OARLHZ);
			command.Parameters.AddWithValue("@OATIZO", entity.OATIZO);
			command.Parameters.AddWithValue("@OATRTM", entity.OATRTM);
			command.Parameters.AddWithValue("@OARLFA", entity.OARLFA);
			command.Parameters.AddWithValue("@OARLTD", entity.OARLTD);
			command.Parameters.AddWithValue("@OADMDT", entity.OADMDT);
			command.Parameters.AddWithValue("@OACURD", entity.OACURD);
			command.Parameters.AddWithValue("@OAFDDT", entity.OAFDDT);
			command.Parameters.AddWithValue("@OAOPRI", entity.OAOPRI);
			command.Parameters.AddWithValue("@OAAICD", entity.OAAICD);
			command.Parameters.AddWithValue("@OAOBLC", entity.OAOBLC);
			command.Parameters.AddWithValue("@OAALCM", entity.OAALCM);
			command.Parameters.AddWithValue("@OAECTT", entity.OAECTT);
			command.Parameters.AddWithValue("@OATSIN", entity.OATSIN);
			command.Parameters.AddWithValue("@OAOT38", entity.OAOT38);
			command.Parameters.AddWithValue("@OALNCD", entity.OALNCD);
			command.Parameters.AddWithValue("@OATEPY", entity.OATEPY);
			command.Parameters.AddWithValue("@OATECD", entity.OATECD);
			command.Parameters.AddWithValue("@OAMODL", entity.OAMODL);
			command.Parameters.AddWithValue("@OATEDL", entity.OATEDL);
			command.Parameters.AddWithValue("@OATEL2", entity.OATEL2);
			command.Parameters.AddWithValue("@OATEPA", entity.OATEPA);
			command.Parameters.AddWithValue("@OAADID", entity.OAADID);
			command.Parameters.AddWithValue("@OASMCD", entity.OASMCD);
			command.Parameters.AddWithValue("@OAOFNO", entity.OAOFNO);
			command.Parameters.AddWithValue("@OAOREF", entity.OAOREF);
			command.Parameters.AddWithValue("@OAYREF", entity.OAYREF);
			command.Parameters.AddWithValue("@OACUOR", entity.OACUOR);
			command.Parameters.AddWithValue("@OAPROJ", entity.OAPROJ);
			command.Parameters.AddWithValue("@OAELNO", entity.OAELNO);
			command.Parameters.AddWithValue("@OAWCON", entity.OAWCON);
			command.Parameters.AddWithValue("@OAVRCD", entity.OAVRCD);
			command.Parameters.AddWithValue("@OAFRE1", entity.OAFRE1);
			command.Parameters.AddWithValue("@OAPYNO", entity.OAPYNO);
			command.Parameters.AddWithValue("@OAINRC", entity.OAINRC);
			command.Parameters.AddWithValue("@OAAGNO", entity.OAAGNO);
			command.Parameters.AddWithValue("@OABAGC", entity.OABAGC);
			command.Parameters.AddWithValue("@OABAGD", entity.OABAGD);
			command.Parameters.AddWithValue("@OAPRRF", entity.OAPRRF);
			command.Parameters.AddWithValue("@OADISY", entity.OADISY);
			command.Parameters.AddWithValue("@OAEXCD", entity.OAEXCD);
			command.Parameters.AddWithValue("@OATINC", entity.OATINC);
			command.Parameters.AddWithValue("@OAVTCD", entity.OAVTCD);
			command.Parameters.AddWithValue("@OAVTTP", entity.OAVTTP);
			command.Parameters.AddWithValue("@OALOCD", entity.OALOCD);
			command.Parameters.AddWithValue("@OACUCD", entity.OACUCD);
			command.Parameters.AddWithValue("@OADCCD", entity.OADCCD);
			command.Parameters.AddWithValue("@OACRTP", entity.OACRTP);
			command.Parameters.AddWithValue("@OAFECN", entity.OAFECN);
			command.Parameters.AddWithValue("@OAARAT", entity.OAARAT);
			command.Parameters.AddWithValue("@OADMCU", entity.OADMCU);
			command.Parameters.AddWithValue("@OABREC", entity.OABREC);
			command.Parameters.AddWithValue("@OAAGNT", entity.OAAGNT);
			command.Parameters.AddWithValue("@OAGRWE", entity.OAGRWE);
			command.Parameters.AddWithValue("@OANEWE", entity.OANEWE);
			command.Parameters.AddWithValue("@OAVOL3", entity.OAVOL3);
			command.Parameters.AddWithValue("@OACOAM", entity.OACOAM);
			command.Parameters.AddWithValue("@OABRAM", entity.OABRAM);
			command.Parameters.AddWithValue("@OABRLA", entity.OABRLA);
			command.Parameters.AddWithValue("@OANTAM", entity.OANTAM);
			command.Parameters.AddWithValue("@OANTLA", entity.OANTLA);
			command.Parameters.AddWithValue("@OARPIV", entity.OARPIV);
			command.Parameters.AddWithValue("@OAIPIV", entity.OAIPIV);
			command.Parameters.AddWithValue("@OAOTBA", entity.OAOTBA);
			command.Parameters.AddWithValue("@OAOTDP", entity.OAOTDP);
			command.Parameters.AddWithValue("@OADICD", entity.OADICD);
			command.Parameters.AddWithValue("@OACMPN", entity.OACMPN);
			command.Parameters.AddWithValue("@OATOPR", entity.OATOPR);
			command.Parameters.AddWithValue("@OANBNS", entity.OANBNS);
			command.Parameters.AddWithValue("@OAHOCD", entity.OAHOCD);
			command.Parameters.AddWithValue("@OACHSY", entity.OACHSY);
			command.Parameters.AddWithValue("@OAECLC", entity.OAECLC);
			command.Parameters.AddWithValue("@OACPRE", entity.OACPRE);
			command.Parameters.AddWithValue("@OAHAFE", entity.OAHAFE);
			command.Parameters.AddWithValue("@OATAXC", entity.OATAXC);
			command.Parameters.AddWithValue("@OAJNA", entity.OAJNA);
			command.Parameters.AddWithValue("@OAJNU", entity.OAJNU);
			command.Parameters.AddWithValue("@OATXID", entity.OATXID);
			command.Parameters.AddWithValue("@OAPRTX", entity.OAPRTX);
			command.Parameters.AddWithValue("@OAPOTX", entity.OAPOTX);
			command.Parameters.AddWithValue("@OADTID", entity.OADTID);
			command.Parameters.AddWithValue("@OAROUT", entity.OAROUT);
			command.Parameters.AddWithValue("@OARODN", entity.OARODN);
			command.Parameters.AddWithValue("@OADLSP", entity.OADLSP);
			command.Parameters.AddWithValue("@OADSTX", entity.OADSTX);
			command.Parameters.AddWithValue("@OARGDT", entity.OARGDT);
			command.Parameters.AddWithValue("@OARGTM", entity.OARGTM);
			command.Parameters.AddWithValue("@OALMDT", entity.OALMDT);
			command.Parameters.AddWithValue("@OACHNO", entity.OACHNO);
			command.Parameters.AddWithValue("@OACHID", entity.OACHID);

			var response = command.ExecuteNonQuery();
			connection.Close();
			return response;
		}
	}
}
