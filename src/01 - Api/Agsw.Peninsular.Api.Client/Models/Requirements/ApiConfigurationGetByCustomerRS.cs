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
	/// Api Configuration Get By Customer response object
	/// </summary>
	[DataContract]
    public class ApiConfigurationGetByCustomerRS : ApiResponse
    {
        /// <summary>
        /// Response data in case response status is Ok
        /// </summary>
        /// <value>Response data in case response status is Ok</value>
        [DataMember(Name = "response", EmitDefaultValue = false)]
        public ConfigurationGetByCustomerRS Response { get; set; }
    }
}
