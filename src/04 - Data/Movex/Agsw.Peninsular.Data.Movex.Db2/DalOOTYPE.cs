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
	public class DalOOTYPE : IDalOOTYPE
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalOOTYPE() { }

		public OOTYPE GetByConoOrtp(decimal cono, string ortp)
		{
			var rows = new List<OOTYPE>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT OOCONO, OOORTP, OOORTK, OONEXT, OOTX40, OOTX15, OOAUGP, OOOT01, OOOT04, OOOT05, OOOT06, OOOT10, OOOT11, OOOT12, OOOT14, OOOT15, OOOT17, OOOT18, OOOT19, OOOT20, OOOT22, OOOT25, OOOT26, OOOT30, OOOT31, OOOT34, OOOT35, OOOT36, OOOT37, OOOT38, OOOT39, OOOT42, OOOT45, OOOT46, OOOT47, OOOT53, OOOT54, OOOT55, OOOT59, OOOT60, OOOT61, OOOT63, OOOT65, OOOT66, OOOT67, OOOT68, OOOT69, OOOT70, OOOT71, OOOT72, OOOT73, OOOT74, OOOT75, OOOT77, OOOT80, OOOT81, OOOT84, OOOT85, OOOT86, OOOT88, OOPDAD, OOQFCT, OOCLOE, OOCLLE, OOCLOQ, OOCLFD, OOIVGP, OOTSIN, OOTOTP, OOALCM, OORLFA, OORLFB, OORLTD, OORLTB, OOOVIS, OODOVA, OODEVC, OOPLSS, OOPRWV, OOALIP, OOTRPP, OOTRPH, OOMQOH, OORITS, OOTOLI, OOSFUP, OOQTTH, OOPAVR, OOAGWU, OOROPP, OOCINA, OOTRLV, OOIVLV, OOSHLV, OOCMOP, OOAUFM, OOSPIC, OOAGCL, OOSEA1, OODPCH, OOTXID, OOOT89, OOWHMR, OODEFC, OODELP, OOROPK, OORGDT, OORGTM, OOLMDT, OOCHNO, OOCHID
                                FROM MVXBDTA.OOTYPE 
                                WHERE OOCONO = ? AND OOORTP = ?"
			};

			command.Parameters.AddWithValue("@Cono", cono);
			command.Parameters.AddWithValue("@Ortp", ortp);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new OOTYPE
				{
					OOCONO = reader.IsDBNull(0) == false ? reader.GetDecimal(0) : decimal.Zero,
					OOORTP = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					OOORTK = reader.IsDBNull(2) == false ? reader.GetString(2).Trim() : null,
					OONEXT = reader.IsDBNull(3) == false ? reader.GetDecimal(3) : decimal.Zero,
					OOTX40 = reader.IsDBNull(4) == false ? reader.GetString(4).Trim() : null,
					OOTX15 = reader.IsDBNull(5) == false ? reader.GetString(5).Trim() : null,
					OOAUGP = reader.IsDBNull(6) == false ? reader.GetString(6).Trim() : null,
					OOOT01 = reader.IsDBNull(7) == false ? reader.GetDecimal(7) : decimal.Zero,
					OOOT04 = reader.IsDBNull(8) == false ? reader.GetString(8).Trim() : null,
					OOOT05 = reader.IsDBNull(9) == false ? reader.GetString(9).Trim() : null,
					OOOT06 = reader.IsDBNull(10) == false ? reader.GetDecimal(10) : decimal.Zero,
					OOOT10 = reader.IsDBNull(11) == false ? reader.GetDecimal(11) : decimal.Zero,
					OOOT11 = reader.IsDBNull(12) == false ? reader.GetDecimal(12) : decimal.Zero,
					OOOT12 = reader.IsDBNull(13) == false ? reader.GetDecimal(13) : decimal.Zero,
					OOOT14 = reader.IsDBNull(14) == false ? reader.GetDecimal(14) : decimal.Zero,
					OOOT15 = reader.IsDBNull(15) == false ? reader.GetDecimal(15) : decimal.Zero,
					OOOT17 = reader.IsDBNull(16) == false ? reader.GetDecimal(16) : decimal.Zero,
					OOOT18 = reader.IsDBNull(17) == false ? reader.GetDecimal(17) : decimal.Zero,
					OOOT19 = reader.IsDBNull(18) == false ? reader.GetString(18).Trim() : null,
					OOOT20 = reader.IsDBNull(19) == false ? reader.GetDecimal(19) : decimal.Zero,
					OOOT22 = reader.IsDBNull(20) == false ? reader.GetDecimal(20) : decimal.Zero,
					OOOT25 = reader.IsDBNull(21) == false ? reader.GetDecimal(21) : decimal.Zero,
					OOOT26 = reader.IsDBNull(22) == false ? reader.GetDecimal(22) : decimal.Zero,
					OOOT30 = reader.IsDBNull(23) == false ? reader.GetDecimal(23) : decimal.Zero,
					OOOT31 = reader.IsDBNull(24) == false ? reader.GetDecimal(24) : decimal.Zero,
					OOOT34 = reader.IsDBNull(25) == false ? reader.GetString(25).Trim() : null,
					OOOT35 = reader.IsDBNull(26) == false ? reader.GetDecimal(26) : decimal.Zero,
					OOOT36 = reader.IsDBNull(27) == false ? reader.GetString(27).Trim() : null,
					OOOT37 = reader.IsDBNull(28) == false ? reader.GetDecimal(28) : decimal.Zero,
					OOOT38 = reader.IsDBNull(29) == false ? reader.GetDecimal(29) : decimal.Zero,
					OOOT39 = reader.IsDBNull(30) == false ? reader.GetDecimal(30) : decimal.Zero,
					OOOT42 = reader.IsDBNull(31) == false ? reader.GetDecimal(31) : decimal.Zero,
					OOOT45 = reader.IsDBNull(32) == false ? reader.GetDecimal(32) : decimal.Zero,
					OOOT46 = reader.IsDBNull(33) == false ? reader.GetDecimal(33) : decimal.Zero,
					OOOT47 = reader.IsDBNull(34) == false ? reader.GetString(34).Trim() : null,
					OOOT53 = reader.IsDBNull(35) == false ? reader.GetDecimal(35) : decimal.Zero,
					OOOT54 = reader.IsDBNull(36) == false ? reader.GetDecimal(36) : decimal.Zero,
					OOOT55 = reader.IsDBNull(37) == false ? reader.GetDecimal(37) : decimal.Zero,
					OOOT59 = reader.IsDBNull(38) == false ? reader.GetDecimal(38) : decimal.Zero,
					OOOT60 = reader.IsDBNull(39) == false ? reader.GetString(39).Trim() : null,
					OOOT61 = reader.IsDBNull(40) == false ? reader.GetDecimal(40) : decimal.Zero,
					OOOT63 = reader.IsDBNull(41) == false ? reader.GetDecimal(41) : decimal.Zero,
					OOOT65 = reader.IsDBNull(42) == false ? reader.GetDecimal(42) : decimal.Zero,
					OOOT66 = reader.IsDBNull(43) == false ? reader.GetDecimal(43) : decimal.Zero,
					OOOT67 = reader.IsDBNull(44) == false ? reader.GetDecimal(44) : decimal.Zero,
					OOOT68 = reader.IsDBNull(45) == false ? reader.GetDecimal(45) : decimal.Zero,
					OOOT69 = reader.IsDBNull(46) == false ? reader.GetDecimal(46) : decimal.Zero,
					OOOT70 = reader.IsDBNull(47) == false ? reader.GetDecimal(47) : decimal.Zero,
					OOOT71 = reader.IsDBNull(48) == false ? reader.GetDecimal(48) : decimal.Zero,
					OOOT72 = reader.IsDBNull(49) == false ? reader.GetDecimal(49) : decimal.Zero,
					OOOT73 = reader.IsDBNull(50) == false ? reader.GetString(50).Trim() : null,
					OOOT74 = reader.IsDBNull(51) == false ? reader.GetDecimal(51) : decimal.Zero,
					OOOT75 = reader.IsDBNull(52) == false ? reader.GetDecimal(52) : decimal.Zero,
					OOOT77 = reader.IsDBNull(53) == false ? reader.GetDecimal(53) : decimal.Zero,
					OOOT80 = reader.IsDBNull(54) == false ? reader.GetDecimal(54) : decimal.Zero,
					OOOT81 = reader.IsDBNull(55) == false ? reader.GetDecimal(55) : decimal.Zero,
					OOOT84 = reader.IsDBNull(56) == false ? reader.GetDecimal(56) : decimal.Zero,
					OOOT85 = reader.IsDBNull(57) == false ? reader.GetDecimal(57) : decimal.Zero,
					OOOT86 = reader.IsDBNull(58) == false ? reader.GetDecimal(58) : decimal.Zero,
					OOOT88 = reader.IsDBNull(59) == false ? reader.GetDecimal(59) : decimal.Zero,
					OOPDAD = reader.IsDBNull(60) == false ? reader.GetDecimal(60) : decimal.Zero,
					OOQFCT = reader.IsDBNull(61) == false ? reader.GetDecimal(61) : decimal.Zero,
					OOCLOE = reader.IsDBNull(62) == false ? reader.GetDecimal(62) : decimal.Zero,
					OOCLLE = reader.IsDBNull(63) == false ? reader.GetDecimal(63) : decimal.Zero,
					OOCLOQ = reader.IsDBNull(64) == false ? reader.GetDecimal(64) : decimal.Zero,
					OOCLFD = reader.IsDBNull(65) == false ? reader.GetDecimal(65) : decimal.Zero,
					OOIVGP = reader.IsDBNull(66) == false ? reader.GetString(66).Trim() : null,
					OOTSIN = reader.IsDBNull(67) == false ? reader.GetDecimal(67) : decimal.Zero,
					OOTOTP = reader.IsDBNull(68) == false ? reader.GetString(68).Trim() : null,
					OOALCM = reader.IsDBNull(69) == false ? reader.GetDecimal(69) : decimal.Zero,
					OORLFA = reader.IsDBNull(70) == false ? reader.GetDecimal(70) : decimal.Zero,
					OORLFB = reader.IsDBNull(71) == false ? reader.GetDecimal(71) : decimal.Zero,
					OORLTD = reader.IsDBNull(72) == false ? reader.GetDecimal(72) : decimal.Zero,
					OORLTB = reader.IsDBNull(73) == false ? reader.GetDecimal(73) : decimal.Zero,
					OOOVIS = reader.IsDBNull(74) == false ? reader.GetDecimal(74) : decimal.Zero,
					OODOVA = reader.IsDBNull(75) == false ? reader.GetString(75).Trim() : null,
					OODEVC = reader.IsDBNull(76) == false ? reader.GetDecimal(76) : decimal.Zero,
					OOPLSS = reader.IsDBNull(77) == false ? reader.GetDecimal(77) : decimal.Zero,
					OOPRWV = reader.IsDBNull(78) == false ? reader.GetDecimal(78) : decimal.Zero,
					OOALIP = reader.IsDBNull(79) == false ? reader.GetDecimal(79) : decimal.Zero,
					OOTRPP = reader.IsDBNull(80) == false ? reader.GetDecimal(80) : decimal.Zero,
					OOTRPH = reader.IsDBNull(81) == false ? reader.GetDecimal(81) : decimal.Zero,
					OOMQOH = reader.IsDBNull(82) == false ? reader.GetDecimal(82) : decimal.Zero,
					OORITS = reader.IsDBNull(83) == false ? reader.GetDecimal(83) : decimal.Zero,
					OOTOLI = reader.IsDBNull(84) == false ? reader.GetString(84).Trim() : null,
					OOSFUP = reader.IsDBNull(85) == false ? reader.GetDecimal(85) : decimal.Zero,
					OOQTTH = reader.IsDBNull(86) == false ? reader.GetDecimal(86) : decimal.Zero,
					OOPAVR = reader.IsDBNull(87) == false ? reader.GetString(87).Trim() : null,
					OOAGWU = reader.IsDBNull(88) == false ? reader.GetDecimal(88) : decimal.Zero,
					OOROPP = reader.IsDBNull(89) == false ? reader.GetDecimal(89) : decimal.Zero,
					OOCINA = reader.IsDBNull(90) == false ? reader.GetDecimal(90) : decimal.Zero,
					OOTRLV = reader.IsDBNull(91) == false ? reader.GetDecimal(91) : decimal.Zero,
					OOIVLV = reader.IsDBNull(92) == false ? reader.GetDecimal(92) : decimal.Zero,
					OOSHLV = reader.IsDBNull(93) == false ? reader.GetDecimal(93) : decimal.Zero,
					OOCMOP = reader.IsDBNull(94) == false ? reader.GetDecimal(94) : decimal.Zero,
					OOAUFM = reader.IsDBNull(95) == false ? reader.GetDecimal(95) : decimal.Zero,
					OOSPIC = reader.IsDBNull(96) == false ? reader.GetString(96).Trim() : null,
					OOAGCL = reader.IsDBNull(97) == false ? reader.GetDecimal(97) : decimal.Zero,
					OOSEA1 = reader.IsDBNull(98) == false ? reader.GetString(98).Trim() : null,
					OODPCH = reader.IsDBNull(99) == false ? reader.GetDecimal(99) : decimal.Zero,
					OOTXID = reader.IsDBNull(100) == false ? reader.GetDecimal(100) : decimal.Zero,
					OOOT89 = reader.IsDBNull(101) == false ? reader.GetDecimal(101) : decimal.Zero,
					OOWHMR = reader.IsDBNull(102) == false ? reader.GetDecimal(102) : decimal.Zero,
					OODEFC = reader.IsDBNull(103) == false ? reader.GetDecimal(103) : decimal.Zero,
					OODELP = reader.IsDBNull(104) == false ? reader.GetString(104).Trim() : null,
					OOROPK = reader.IsDBNull(105) == false ? reader.GetDecimal(105) : decimal.Zero,
					OORGDT = reader.IsDBNull(106) == false ? reader.GetDecimal(106) : decimal.Zero,
					OORGTM = reader.IsDBNull(107) == false ? reader.GetDecimal(107) : decimal.Zero,
					OOLMDT = reader.IsDBNull(108) == false ? reader.GetDecimal(108) : decimal.Zero,
					OOCHNO = reader.IsDBNull(109) == false ? reader.GetDecimal(109) : decimal.Zero,
					OOCHID = reader.IsDBNull(110) == false ? reader.GetString(110).Trim() : null,
				});
			}

			connection.Close();

			return rows.FirstOrDefault();
		}
	}
}
