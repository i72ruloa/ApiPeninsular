/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;

namespace Peninsular.Api.Client.Models.Api
{
    /// <summary>
    /// Api response object
    /// </summary>
    [DataContract]
    public class ApiResponse
    {
        /// <summary>
        /// Response status
        /// </summary>
        /// <value>Response status</value>
        [DataMember(Name = "status", EmitDefaultValue = false)]
        public string Status { get; set; }

        /// <summary>
        /// Error data in case response status is Error
        /// </summary>
        /// <value>Error data in case response status is Error</value>
        [DataMember(Name = "error", EmitDefaultValue = false)]
        public ErrorInfo Error { get; set; }
    }
}
