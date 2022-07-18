/*
Copyright (C) Avant-Garde Software, S.L. - ById Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using Peninsular.Api.Client.Models.Pickings;
using Agsw.Peninsular.Models.Pickings;

namespace Peninsular.Api.Client.Api.Pickings
{
    public class PickingGetAllApi : ApiBase
    {
        private static readonly string Path = "/pickings/getall";

        /// <summary>
        /// Post
        /// </summary>
        /// <param name="request">Request object</param> 
        /// <returns>Response object</returns>            
        public ApiPickingGetAllRS Post(PickingGetAllRQ request)
        {
            var queryParams = new Dictionary<string, string>();
            var postBody = JsonSerializer.Serialize(request);
            var response = ApiClient.CallApi(Path, HttpMethod.Post, queryParams, postBody);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
			options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<ApiPickingGetAllRS>(response, options);
        }
    }
}
