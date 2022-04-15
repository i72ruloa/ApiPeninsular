/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Peninsular.Api.Client.Models.Api
{
    /// <summary>
    /// Error information Model
    /// </summary>
    [DataContract]
    public class ErrorInfo
    {
        /// <summary>
        /// Error id
        /// </summary>
        /// <value>Error id</value>
        [DataMember(Name = "id", EmitDefaultValue = false)]
        public string Id { get; set; }

        /// <summary>
        /// Error description
        /// </summary>
        /// <value>Error description</value>
        [DataMember(Name = "description", EmitDefaultValue = false)]
        public string Description { get; set; }

        /// <summary>
        /// Error Messages
        /// </summary>
        /// <value>Error Messages</value>
        [DataMember(Name = "messages", EmitDefaultValue = false)]
        public List<string> Messages { get; set; }
    }
}
