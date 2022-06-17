/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using Agsw.Peninsular.Models.QueryAnalyzer.Users;
using Peninsular.Api.Client.Models.Api;

namespace Peninsular.Api.Client.Models.QueryAnalyzer
{
	/// <summary>
	/// Api User Authorization GetById response object
	/// </summary>
	[DataContract]
    public class ApiUserAuthorizationGetByIdRS : ApiResponse
    {
        /// <summary>
        /// Response data in case response status is Ok
        /// </summary>
        /// <value>Response data in case response status is Ok</value>
        [DataMember(Name = "response", EmitDefaultValue = false)]
        public UserAuthorizationGetByIdRS Response { get; set; }
    }
}
