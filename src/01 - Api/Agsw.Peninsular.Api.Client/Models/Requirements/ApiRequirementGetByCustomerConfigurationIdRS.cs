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
	/// Api Requirement Get By Customer ConfigurationId response object
	/// </summary>
	[DataContract]
    public class ApiRequirementGetByCustomerConfigurationIdRS : ApiResponse
    {
        /// <summary>
        /// Response data in case response status is Ok
        /// </summary>
        /// <value>Response data in case response status is Ok</value>
        [DataMember(Name = "response", EmitDefaultValue = false)]
        public RequirementGetByCustomerConfigurationIdRS Response { get; set; }
    }
}
