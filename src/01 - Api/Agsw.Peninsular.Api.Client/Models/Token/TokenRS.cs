/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;

namespace Peninsular.Api.Client.Models.Token
{
    /// <summary>
    /// Token Response Model
    /// </summary>
    [DataContract]
    public class TokenRS
    {
        /// <summary>
        /// Token value
        /// </summary>
        /// <value>Token value</value>
        [DataMember(Name = "token", EmitDefaultValue = false)]
        public string Token { get; set; }

        /// <summary>
        /// Token timeout
        /// </summary>
        /// <value>Token timeout</value>
        [DataMember(Name = "timeout", EmitDefaultValue = false)]
        public int? Timeout { get; set; }
    }
}
