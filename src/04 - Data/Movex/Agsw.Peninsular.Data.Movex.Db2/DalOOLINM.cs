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
	public class DalOOLINM : IDalOOLINM
	{
		private readonly MovexSettings Settings = Core.GetSettings<MovexSettings>();

		public DalOOLINM() { }

		public int Insert(OOLINM entity)
		{
			var connection = new OdbcConnection(Settings.ConnectionString);
			connection.Open();

			var command = new OdbcCommand
			{
				Connection = connection,
				CommandType = System.Data.CommandType.Text,
				CommandText = @"INSERT INTO PDLBDTA.OOLINM (
				OMCONO, OMORNO, OMPONR,OMPOSX, OMPOTR, OMDIEX,
				OMOBMR, OMRGDT, OMRGTM, OMLMDT, OMCHNO, OMCHID)
                VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"
			};

			command.Parameters.AddWithValue("@OMCONO", entity.OMCONO);
			command.Parameters.AddWithValue("@OMORNO", entity.OMORNO);
			command.Parameters.AddWithValue("@OMPONR", entity.OMPONR);
			command.Parameters.AddWithValue("@OMPOSX", entity.OMPOSX);
			command.Parameters.AddWithValue("@OMPOTR", entity.OMPOTR);
			command.Parameters.AddWithValue("@OMDIEX", entity.OMDIEX);
			command.Parameters.AddWithValue("@OMOBMR", entity.OMOBMR);
			command.Parameters.AddWithValue("@OMRGDT", entity.OMRGDT);
			command.Parameters.AddWithValue("@OMRGTM", entity.OMRGTM);
			command.Parameters.AddWithValue("@OMLMDT", entity.OMLMDT);
			command.Parameters.AddWithValue("@OMCHNO", entity.OMCHNO);
			command.Parameters.AddWithValue("@OMCHID", entity.OMCHID);

			var response = command.ExecuteNonQuery();
			connection.Close();
			return response;
		}
	}
}
