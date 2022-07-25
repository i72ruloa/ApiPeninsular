/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using Peninsular.Api.Client.Models.Api;

namespace Peninsular.Api.Client.Models.Picking2
{
	/// <summary>
	/// Api Picking UpdDevice response object
	/// </summary>
	[DataContract]
    public class ApiPicking2UpdDeviceRS : ApiResponse
    {
        /// <summary>
        /// Response data in case response Device is Ok
        /// </summary>
        /// <value>Response data in case response Device is Ok</value>
        [DataMember(Name = "response", EmitDefaultValue = false)]
        public PickingUpdDeviceRS Response { get; set; }
    }
}
