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
using Agsw.Peninsular.Models.Pickings.Orders;
using Peninsular.Api.Client.Models.Pickings;

namespace Peninsular.Api.Client.Api.Pickings
{
	public class OrderGetByConoWhloApi : ApiBase
    {
        private static readonly string Path = "/pickings/ordersgetbyconowhlo";

        /// <summary>
        /// Post
        /// </summary>
        /// <param name="request">Request object</param> 
        /// <returns>Response object</returns>            
        public ApiOrderGetByConoWhloRS Post(OrderGetByConoWhloRQ request)
        {
            var queryParams = new Dictionary<string, string>();
            var postBody = JsonSerializer.Serialize(request);
            var response = ApiClient.CallApi(Path, HttpMethod.Post, queryParams, postBody);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
			options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<ApiOrderGetByConoWhloRS>(response, options);
        }
    }
}
