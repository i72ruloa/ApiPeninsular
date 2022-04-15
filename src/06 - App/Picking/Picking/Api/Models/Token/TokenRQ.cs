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
    /// Token Request Model
    /// </summary>
    [DataContract]
    public class TokenRQ
    {
        /// <summary>
        /// Api key value
        /// </summary>
        /// <value>Api key value</value>
        [DataMember(Name = "key", EmitDefaultValue = false)]
        public string Key { get; set; }

        /// <summary>
        /// Phrase to validate
        /// </summary>
        /// <value>Phrase to validate</value>
        [DataMember(Name = "phrase", EmitDefaultValue = false)]
        public string Phrase { get; set; }
    }
}
