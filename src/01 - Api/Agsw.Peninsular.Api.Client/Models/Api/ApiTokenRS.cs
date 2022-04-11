/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using Peninsular.Api.Client.Models.Token;

namespace Peninsular.Api.Client.Models.Api
{
    /// <summary>
    /// Api Token response object
    /// </summary>
    [DataContract]
    public class ApiTokenRS : ApiResponse
    {
        /// <summary>
        /// Response data in case response status is Ok
        /// </summary>
        /// <value>Response data in case response status is Ok</value>
        [DataMember(Name = "response", EmitDefaultValue = false)]
        public TokenRS Response { get; set; }
    }
}
