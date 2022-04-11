/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Net.Http;
using System.Net.Http.Headers;

namespace Peninsular.Api.Client.Clients
{
    public class RestClient
    {
		//public RestClient(String basePath = "http://yomapai.com:50300")
		public RestClient(String basePath = "http://localhost:50300")
		//public RestClient(String basePath = "http://localhost:60962")
		{
            BasePath = basePath;
            Client = new HttpClient();
            Client.BaseAddress = new Uri(basePath);
            Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        }

        /// <summary>
        /// Gets or sets the base path.
        /// </summary>
        /// <value>The base path</value>
        public string BasePath { get; set; }

        private HttpClient Client { get; set; }

        /// <summary>
        /// Dispose Client
        /// </summary>
        public void Clear()
        {
            Client.Dispose();
        }

        internal string Execute(string path, HttpMethod method, HttpContent content)
        {
            HttpResponseMessage response = null;
			if (method == HttpMethod.Post)
            {
                response = Client.PostAsync(path, content).Result;
            }
            else if (method == HttpMethod.Get)
            {
                response = Client.GetAsync(path).Result;
            }
            else if (method == HttpMethod.Put)
            {
                response = Client.PutAsync(path, content).Result;
            }

            if (response != null && response.IsSuccessStatusCode)
            {
                return response.Content.ReadAsStringAsync().Result;
            }
            return null;
        }
    }
}
