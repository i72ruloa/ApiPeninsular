/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using Peninsular.Api.Client.Models.Api;

namespace Peninsular.Api.Client.Models.Zebra
{
	/// <summary>
	/// Api Picking Close response object
	/// </summary>
	[DataContract]
    public class ApiPickingCloseRS : ApiResponse
    {
        /// <summary>
        /// Response data in case response Status is Ok
        /// </summary>
        /// <value>Response data in case response Status is Ok</value>
        [DataMember(Name = "response", EmitDefaultValue = false)]
        public PickingCloseRS Response { get; set; }
    }
}
