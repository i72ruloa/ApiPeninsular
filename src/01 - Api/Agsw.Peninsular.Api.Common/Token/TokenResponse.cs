/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Api.Common.Token
{
    /// <summary>
    /// Token Response Model
    /// </summary>
    [DataContract]
    public class TokenResponse
    {
        /// <summary>
        /// Token value
        /// </summary>
        [XmlAttribute, DataMember]
        public string Token { get; set; }
        /// <summary>
        /// Token timeout
        /// </summary>
        [XmlAttribute, DataMember]
        public int Timeout { get; set; }
    }
}