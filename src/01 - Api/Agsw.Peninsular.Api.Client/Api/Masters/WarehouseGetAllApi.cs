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
using Peninsular.Api.Client.Models.Masters;
using Agsw.Peninsular.Models.Masters;

namespace Peninsular.Api.Client.Api.Masters
{
    public class WarehouseGetAllApi : ApiBase
    {
        private static readonly string Path = "/masters/warehousesgetall";

        /// <summary>
        /// Post
        /// </summary>
        /// <param name="request">Request object</param> 
        /// <returns>Response object</returns>            
        public ApiWarehouseGetAllRS Post(WarehouseGetAllRQ request)
        {
            var queryParams = new Dictionary<string, string>();
            var postBody = JsonSerializer.Serialize(request);
            var response = ApiClient.CallApi(Path, HttpMethod.Post, queryParams, postBody);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
			options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<ApiWarehouseGetAllRS>(response, options);
        }
    }
}
