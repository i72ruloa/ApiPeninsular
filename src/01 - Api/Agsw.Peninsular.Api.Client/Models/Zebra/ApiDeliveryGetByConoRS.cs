/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using Agsw.Peninsular.Models.Zebra;
using Agsw.Peninsular.Models.Zebra.Deliveries;
using Peninsular.Api.Client.Models.Api;

namespace Peninsular.Api.Client.Models.Zebra
{
    /// <summary>
    /// Api Login response object
    /// </summary>
    [DataContract]
    public class ApiDeliveryGetByConoRS : ApiResponse
    {
        /// <summary>
        /// Response data in case response status is Ok
        /// </summary>
        /// <value>Response data in case response status is Ok</value>
        [DataMember(Name = "response", EmitDefaultValue = false)]
        public DeliveryGetByConoRS Response { get; set; }
    }
}
