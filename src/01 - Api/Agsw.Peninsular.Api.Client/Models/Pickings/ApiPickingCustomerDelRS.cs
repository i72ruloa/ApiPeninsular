/*
Copyright (C) Avant-Garde Software, S.L. - ById Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using Agsw.Peninsular.Models.Pickings;
using Peninsular.Api.Client.Models.Api;

namespace Peninsular.Api.Client.Models.Pickings
{
	/// <summary>
	/// Api Picking Customer Del response object
	/// </summary>
	[DataContract]
    public class ApiPickingCustomerDelRS : ApiResponse
    {
        /// <summary>
        /// Response data in case response status is Ok
        /// </summary>
        /// <value>Response data in case response status is Ok</value>
        [DataMember(Name = "response", EmitDefaultValue = false)]
        public PickingCustomerDelRS Response { get; set; }
    }
}
