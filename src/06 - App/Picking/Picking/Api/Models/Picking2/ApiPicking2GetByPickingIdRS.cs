/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using Peninsular.Api.Client.Models.Api;
using Picking.Models;

namespace Peninsular.Api.Client.Models.Picking2
{
	/// <summary>
	/// Api Picking Available response object
	/// </summary>
	[DataContract]
    public class ApiPicking2GetByPickingIdRS : ApiResponse
    {
        /// <summary>
        /// Response data in case response status is Ok
        /// </summary>
        /// <value>Response data in case response status is Ok</value>
        [DataMember(Name = "response", EmitDefaultValue = false)]
        public PickingGetByPickingIdRS Response { get; set; }
    }
}
