/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using Agsw.Peninsular.Models.Requirements;
using Peninsular.Api.Client.Models.Api;

namespace Peninsular.Api.Client.Models.Requirements
{
	/// <summary>
	/// Api Extension Get All response object
	/// </summary>
	[DataContract]
    public class ApiExtensionGetAllRS : ApiResponse
    {
        /// <summary>
        /// Response data in case response status is Ok
        /// </summary>
        /// <value>Response data in case response status is Ok</value>
        [DataMember(Name = "response", EmitDefaultValue = false)]
        public ExtensionGetAllRS Response { get; set; }
    }
}
