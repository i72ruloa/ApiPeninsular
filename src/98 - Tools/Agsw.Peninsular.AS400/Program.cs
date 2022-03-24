/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using cwbx;

namespace Agsw.Peninsular.AS400
{
	internal class Program
	{
		static int Main(string[] args)
		{
			var company = args[0];
			var bachtOrderNumber = args[1];
			var exitCode = 0;

			var system = new AS400System();
			system.Define(System.Configuration.ConfigurationSettings.AppSettings["Define"].ToString());
			system.UserID = System.Configuration.ConfigurationSettings.AppSettings["UserID"].ToString();
			system.Password = System.Configuration.ConfigurationSettings.AppSettings["Password"].ToString();
			system.IPAddress = System.Configuration.ConfigurationSettings.AppSettings["IPAddress"].ToString();
			system.Connect(cwbcoServiceEnum.cwbcoServiceRemoteCmd);

			if (system.IsConnected(cwbcoServiceEnum.cwbcoServiceRemoteCmd) == 1)
			{
				var program = new cwbx.Program
				{
					system = system,
					LibraryName = System.Configuration.ConfigurationSettings.AppSettings["LibraryName"].ToString(),
					ProgramName = System.Configuration.ConfigurationSettings.AppSettings["ProgramName"].ToString()
				};

				var stringConverter = new StringConverter();
				var parameters = new ProgramParameters();
				parameters.Append("EVCONO", cwbrcParameterTypeEnum.cwbrcInout, 3);
				stringConverter.Length = 3;
				parameters["EVCONO"].Value = stringConverter.ToBytes(company.PadLeft(3, '0'));

				parameters.Append("EVORNO", cwbrcParameterTypeEnum.cwbrcInout, 7);
				stringConverter.Length = 7;
				parameters["EVORNO"].Value = stringConverter.ToBytes(bachtOrderNumber);

				parameters.Append("EVORNR", cwbrcParameterTypeEnum.cwbrcInout, 7);
				stringConverter.Length = 7;
				parameters["EVORNR"].Value = stringConverter.ToBytes(string.Empty);

				parameters.Append("EVSTAT", cwbrcParameterTypeEnum.cwbrcInout, 2);
				stringConverter.Length = 2;
				parameters["EVSTAT"].Value = stringConverter.ToBytes(string.Empty);

				try
				{
					program.Call(parameters);

					stringConverter.Length = 7;
					var orderNumber = ((string)stringConverter.FromBytes(parameters["EVORNR"].Value)).Trim().PadLeft(7, '0');
					stringConverter.Length = 2;
					var orderStatus = ((string)stringConverter.FromBytes(parameters["EVSTAT"].Value)).Trim().PadLeft(2, '0');

					exitCode = (int.Parse(orderStatus) * 10000000) + int.Parse(orderNumber);
				}
				catch (Exception ex)
				{
					if (system.Errors.Count > 0)
					{
						foreach (Error error in system.Errors)
						{
							Console.WriteLine(error.Text);
						}
					}

					if (program.Errors.Count > 0)
					{
						foreach (Error error in program.Errors)
						{
							Console.WriteLine(error.Text);
						}
					}
				}
			}
			system.Disconnect(cwbcoServiceEnum.cwbcoServiceAll);

			return exitCode;
		}
	}
}
