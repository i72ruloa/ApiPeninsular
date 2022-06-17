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
	public class DalSTOCK : IDalSTOCK
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalSTOCK() { }

		public List<STOCK> GetByConoWhlo(decimal cono, string whlo)
		{
			var rows = new List<STOCK>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT MILOMA.LMBANO             AS TICKET,
									   MILOMA.LMITNO             AS ARTICULO,
									   MITMAS.MMITDS             AS DES_ARTICULO,
									   MITMAS.MMCFI2             AS MEDIDA,
									   MITMAS.MMITTY             AS ALEACION_I,
									   MITITR.ITSRWR             AS ALEACION_E,
									   MITTRA.MTTRQT             AS KILOS,
									   MILOMA.LMBREF             AS COLADA,
									   MILOMA.LMRORN             AS PEDIDO,
									   MILOMA.LMRORL / 100       AS LINEA,
									   MILOMA.LMRGDT             AS FECHA,
									   MILOMA.LMSUNO             AS CLIENTE,
									   OCUSMA.OKCUNM             AS CLIENTE_NOMBRE,
									   OCUSMA.OKCFC6             AS CLIENTE_FINAL,
									   OCUSM1.OKCUNM             AS CLIENTE_FINAL_NOMBRE
								FROM MVXBDTA.MILOMA90 MILOMA
									 LEFT JOIN MVXBDTA.MITMAS00 MITMAS ON MITMAS.MMCONO = MILOMA.LMCONO AND MITMAS.MMITNO = MILOMA.LMITNO
									 LEFT JOIN MVXBDTA.OCUSMA00 OCUSMA ON OCUSMA.OKCONO = MILOMA.LMCONO AND OCUSMA.OKCUNO = MILOMA.LMSUNO
									 LEFT JOIN PDLBDTA.MITTRAY1 MITTRA ON MITTRA.MTCONO = MILOMA.LMCONO AND MITTRA.MTITNO = MILOMA.LMITNO AND MITTRA.MTBANO = MILOMA.LMBANO
									 LEFT JOIN MVXBDTA.OCUSMA00 OCUSM1 ON OCUSM1.OKCONO = OCUSMA.OKCONO AND OCUSMA.OKCFC6 = OCUSM1.OKCUNO
									 LEFT JOIN MVXBDTA.MITITR00 MITITR ON MITITR.ITCONO = MITMAS.MMCONO AND MITITR.ITITRF = MITMAS.MMITRF
								WHERE MILOMA.LMCONO = ?
								  AND MITTRA.MTWHLO = ?
								  AND MILOMA.LMCFI3 <> '1'
								  AND MITMAS.MMSALE = 1
								  AND MITMAS.MMITCL IN ('GE', 'ARTIC')
								  AND MILOMA.LMRORC IN (0 ,3)
								  AND MILOMA.LMBANO <> 'XXX'
								ORDER BY MITMAS.MMCFI2,
										 MITMAS.MMITTY,
										 MITITR.ITSRWR,
										 MILOMA.LMITNO"
			};

			command.CommandTimeout = 120000;
			command.Parameters.AddWithValue("@Cono", cono);
			command.Parameters.AddWithValue("@Whlo", whlo);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new STOCK
				{
					TICKET = reader.IsDBNull(0) == false ? reader.GetString(0).Trim() : null,
					ARTICULO = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					DES_ARTICULO = reader.IsDBNull(2) == false ? reader.GetString(2).Trim() : null,
					MEDIDA = reader.IsDBNull(3) == false ? reader.GetDecimal(3) : decimal.Zero,
					ALEACION_I = reader.IsDBNull(4) == false ? reader.GetString(4).Trim() : null,
					ALEACION_E = reader.IsDBNull(5) == false ? reader.GetString(5).Trim() : null,
					KILOS = reader.IsDBNull(6) == false ? reader.GetDecimal(6) : decimal.Zero,
					COLADA = reader.IsDBNull(7) == false ? reader.GetString(7).Trim() : null,
					PEDIDO = reader.IsDBNull(8) == false ? reader.GetString(8).Trim() : null,
					LINEA = reader.IsDBNull(9) == false ? reader.GetDecimal(9) : decimal.Zero,
					FECHA = reader.IsDBNull(10) == false ? reader.GetDecimal(10) : decimal.Zero,
					CLIENTE = reader.IsDBNull(11) == false ? reader.GetString(11).Trim() : null,
					CLIENTE_NOMBRE = reader.IsDBNull(12) == false ? reader.GetString(12).Trim() : null,
					CLIENTE_FINAL = reader.IsDBNull(13) == false ? reader.GetString(13).Trim() : null,
					CLIENTE_FINAL_NOMBRE = reader.IsDBNull(14) == false ? reader.GetString(14).Trim() : null
				});
			}

			connection.Close();

			return rows;
		}

		public STOCK GetByConoWhloBano(decimal cono, string whlo, string bano)
		{
			var rows = new List<STOCK>();
			var connection = new OdbcConnection(Settings.ConnectionString);

			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"SELECT MILOMA.LMBANO             AS TICKET,
									   MILOMA.LMITNO             AS ARTICULO,
									   MITMAS.MMITDS             AS DES_ARTICULO,
									   MITMAS.MMCFI2             AS MEDIDA,
									   MITMAS.MMITTY             AS ALEACION_I,
									   MITITR.ITSRWR             AS ALEACION_E,
									   MITTRA.MTTRQT             AS KILOS,
									   MILOMA.LMBREF             AS COLADA,
									   MILOMA.LMRORN             AS PEDIDO,
									   MILOMA.LMRORL / 100       AS LINEA,
									   MILOMA.LMRGDT             AS FECHA,
									   MILOMA.LMSUNO             AS CLIENTE,
									   OCUSMA.OKCUNM             AS CLIENTE_NOMBRE,
									   OCUSMA.OKCFC6             AS CLIENTE_FINAL,
									   OCUSM1.OKCUNM             AS CLIENTE_FINAL_NOMBRE
								FROM MVXBDTA.MILOMA90 MILOMA
									 LEFT JOIN MVXBDTA.MITMAS00 MITMAS ON MITMAS.MMCONO = MILOMA.LMCONO AND MITMAS.MMITNO = MILOMA.LMITNO
									 LEFT JOIN MVXBDTA.OCUSMA00 OCUSMA ON OCUSMA.OKCONO = MILOMA.LMCONO AND OCUSMA.OKCUNO = MILOMA.LMSUNO
									 LEFT JOIN PDLBDTA.MITTRAY1 MITTRA ON MITTRA.MTCONO = MILOMA.LMCONO AND MITTRA.MTITNO = MILOMA.LMITNO AND MITTRA.MTBANO = MILOMA.LMBANO
									 LEFT JOIN MVXBDTA.OCUSMA00 OCUSM1 ON OCUSM1.OKCONO = OCUSMA.OKCONO AND OCUSMA.OKCFC6 = OCUSM1.OKCUNO
									 LEFT JOIN MVXBDTA.MITITR00 MITITR ON MITITR.ITCONO = MITMAS.MMCONO AND MITITR.ITITRF = MITMAS.MMITRF
								WHERE MILOMA.LMCONO = ?
								  AND MITTRA.MTWHLO = ?
								  AND MITMAS.MMSALE = 1
								  AND MITMAS.MMITCL IN ('GE', 'ARTIC')
								  AND MILOMA.LMRORC IN (0 ,3)
								  AND MILOMA.LMBANO = ?"
			};

			command.CommandTimeout = 120000;
			command.Parameters.AddWithValue("@Cono", cono);
			command.Parameters.AddWithValue("@Whlo", whlo);
			command.Parameters.AddWithValue("@Bano", bano);

			var reader = command.ExecuteReader();
			while (reader.Read())
			{
				rows.Add(new STOCK
				{
					TICKET = reader.IsDBNull(0) == false ? reader.GetString(0).Trim() : null,
					ARTICULO = reader.IsDBNull(1) == false ? reader.GetString(1).Trim() : null,
					DES_ARTICULO = reader.IsDBNull(2) == false ? reader.GetString(2).Trim() : null,
					MEDIDA = reader.IsDBNull(3) == false ? reader.GetDecimal(3) : decimal.Zero,
					ALEACION_I = reader.IsDBNull(4) == false ? reader.GetString(4).Trim() : null,
					ALEACION_E = reader.IsDBNull(5) == false ? reader.GetString(5).Trim() : null,
					KILOS = reader.IsDBNull(6) == false ? reader.GetDecimal(6) : decimal.Zero,
					COLADA = reader.IsDBNull(7) == false ? reader.GetString(7).Trim() : null,
					PEDIDO = reader.IsDBNull(8) == false ? reader.GetString(8).Trim() : null,
					LINEA = reader.IsDBNull(9) == false ? reader.GetDecimal(9) : decimal.Zero,
					FECHA = reader.IsDBNull(10) == false ? reader.GetDecimal(10) : decimal.Zero,
					CLIENTE = reader.IsDBNull(11) == false ? reader.GetString(11).Trim() : null,
					CLIENTE_NOMBRE = reader.IsDBNull(12) == false ? reader.GetString(12).Trim() : null,
					CLIENTE_FINAL = reader.IsDBNull(13) == false ? reader.GetString(13).Trim() : null,
					CLIENTE_FINAL_NOMBRE = reader.IsDBNull(14) == false ? reader.GetString(14).Trim() : null
				});
			}

			connection.Close();

			return rows.FirstOrDefault();
		}
	}
}
