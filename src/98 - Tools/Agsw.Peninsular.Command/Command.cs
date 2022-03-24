using System;
using cwbx;

namespace Agsw.Peninsular.Command
{
	public class Command
	{
		public void Execute(decimal company, string orderNumber)
		{
			var system = new AS400System();
			system.Define("S650A625");
			system.UserID = "MANUEL";
			system.Password = "GENESIS";
			system.IPAddress = "192.168.200.231";
			system.Connect(cwbcoServiceEnum.cwbcoServiceRemoteCmd);

			if (system.IsConnected(cwbcoServiceEnum.cwbcoServiceRemoteCmd) == 1)
			{
				var program = new Program
				{
					system = system,
					LibraryName = "MMM",
					ProgramName = "TESTCL"
				};

				var parameters = new ProgramParameters();
				parameters.Append("EVCONO", cwbrcParameterTypeEnum.cwbrcInout, 8);
				var stringConverterFrmname = new StringConverter();
				stringConverterFrmname.Length = 3;
				parameters["EVCONO"].Value = stringConverterFrmname.ToBytes(company.ToString().PadLeft(3, '0'));

				parameters.Append("EVORNO", cwbrcParameterTypeEnum.cwbrcInout, 8);
				stringConverterFrmname = new StringConverter();
				stringConverterFrmname.Length = 7;
				parameters["EVORNO"].Value = stringConverterFrmname.ToBytes(orderNumber);

				try
				{
					program.Call(parameters);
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
		}
	}
}
