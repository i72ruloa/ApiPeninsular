/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Peninsular.Api.Client.Models.Api;
using System.Text.Json.Serialization;
using Agsw.Peninsular.Models.Zebra;
using Peninsular.Api.Client.Models.Zebra;
using Agsw.Peninsular.Models.Zebra.Deliveries;

namespace Peninsular.Api.Client.Api
{
    public class DeliveryGetByPickingApi : ApiBase
    {
        private static readonly string Path = "/zebra/deliveriesgetbypicking";

        /// <summary>
        /// Post
        /// </summary>
        /// <param name="request">Request object</param> 
        /// <returns>Response object</returns>            
        public ApiDeliveryGetByPickingRS Post(DeliveryGetByPickingRQ request)
        {
            var queryParams = new Dictionary<string, string>();
            var postBody = JsonSerializer.Serialize(request);
            var response = ApiClient.CallApi(Path, HttpMethod.Post, queryParams, postBody);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
			options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<ApiDeliveryGetByPickingRS>(response, options);
        }
    }
}
