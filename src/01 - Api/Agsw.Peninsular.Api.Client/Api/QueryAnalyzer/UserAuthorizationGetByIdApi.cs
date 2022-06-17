/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using Agsw.Peninsular.Models.QueryAnalyzer.Users;
using Peninsular.Api.Client.Models.QueryAnalyzer;

namespace Peninsular.Api.Client.Api.QueryAnalyzer
{
	public class UserAuthorizationGetByIdApi : ApiBase
    {
        private static readonly string Path = "/userauthorizationsgetbyid";

        /// <summary>
        /// Post
        /// </summary>
        /// <param name="request">Request object</param> 
        /// <returns>Response object</returns>            
        public ApiUserAuthorizationGetByIdRS Post(UserAuthorizationGetByIdRQ request)
        {
            var queryParams = new Dictionary<string, string>();
            var postBody = JsonSerializer.Serialize(request);
            var response = ApiClient.CallApi(Path, HttpMethod.Post, queryParams, postBody);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
			options.Converters.Add(new JsonStringEnumConverter());
			return JsonSerializer.Deserialize<ApiUserAuthorizationGetByIdRS>(response, options);
        }
    }
}
