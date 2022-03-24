/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.IO;
using System.Net;

namespace Agsw.Findandgo.Tools
{
	public class Tools
	{
		public static Stream GetUrl(string URL)
		{
			try
			{
				var request = ((HttpWebRequest)WebRequest.Create(URL));
				var response = ((HttpWebResponse)request.GetResponse());
				return response.GetResponseStream();
			}
			catch
			{
			}
			return null;
		}
	}
}
