/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Peninsular.Api.Client.Models.Api;
using Peninsular.Api.Client.Util;
using Picking;

namespace Peninsular.Api.Client.Clients
{
	public class ApiClient
	{
		public ApiClient(string basePath = "http://localhost:50300")
		{
			var settings = Settings.GetInstance();
			BasePath = settings.ApiEndPoint;
			RestClient = new RestClient(BasePath);
		}

		public string BasePath { get; set; }

		public RestClient RestClient { get; set; }

		public string CallApi(string path, HttpMethod method, Dictionary<string, string> queryParams, string postBody)
		{
			string response = null;
			var renew = false;
			var call = true;
			while (call)
			{
				var newPath = path;

				call = false;
				StringContent stringContent = null;

				//if (!newPath.Contains("/token", StringComparison.InvariantCultureIgnoreCase))
				if (!newPath.Contains("/token"))
				{
					if (queryParams.ContainsKey("AuthToken"))
						queryParams["AuthToken"] = TokenManager.Instance.GetToken(renew);
					else
						queryParams.Add("AuthToken", TokenManager.Instance.GetToken(renew));
				}

				if (queryParams.Count > 0)
				{
					newPath += "?" + string.Join("&", queryParams.Select((v) => v.Key + "=" + v.Value));
				}

				if (method == HttpMethod.Post)
				{
					stringContent = new StringContent(postBody, Encoding.UTF8, "application/json");
				}

				var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

				response = RestClient.Execute(newPath, method, stringContent);

				var apiResponse = JsonSerializer.Deserialize<ApiResponse>(response, options);
				if (apiResponse.Error != null && apiResponse.Error.Id == "TokenExpired")
				{
					Console.WriteLine("El token ha expirado, volvemos a hacer la llamada pidiendo token nuevo");
					call = true;
					renew = true;
				}
				if (apiResponse.Error != null && apiResponse.Error.Id == "TokenNotFound")
				{
					Console.WriteLine("El token no existe, volvemos a hacer la llamada pidiendo token nuevo");
					call = true;
					renew = true;
				}

			}

			return response;

		}

	}
}
