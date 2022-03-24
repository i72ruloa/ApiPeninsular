/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Api.Common.Token;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Xml.Serialization;
// ReSharper disable UnusedMethodReturnValue.Global

namespace Agsw.Peninsular.Api.Common.Server.Token
{
    /// <summary>
    /// Token Ticket
    /// </summary>
    [DataContract, Serializable]
    public class TokenTicket
    {
        #region Properties
        /// <summary>
        /// Token value
        /// </summary>
        [XmlAttribute, DataMember]
        public string Value { get; set; }
        /// <summary>
        /// Name
        /// </summary>
        [XmlAttribute, DataMember]
        public string Name { get; set; }
        /// <summary>
        /// Key
        /// </summary>
        [XmlAttribute, DataMember]
        public string Key { get; set; }
        /// <summary>
        /// Issue date
        /// </summary>
        [XmlAttribute, DataMember]
        public DateTime IssueDate { get; set; }
        /// <summary>
        /// Expiration date
        /// </summary>
        [XmlAttribute, DataMember]
        public DateTime ExpirationDate { get; set; }
        /// <summary>
        /// Timeout
        /// </summary>
        [XmlAttribute, DataMember]
        public int Timeout { get; set; }
        /// <summary>
        /// Request count
        /// </summary>
        [XmlAttribute, DataMember]
        public int RequestCount { get; set; }
        /// <summary>
        /// Client Ip address
        /// </summary>
        [XmlAttribute, DataMember]
        public string IpAddress { get; set; }
        /// <summary>
        /// Client Host
        /// </summary>
        [XmlAttribute, DataMember]
        public string Host { get; set; }
        /// <summary>
        /// Client UserAgent
        /// </summary>
        [XmlAttribute, DataMember]
        public string UserAgent { get; set; }
        /// <summary>
        /// Is Token expired
        /// </summary>
        public bool IsExpired => DateTime.UtcNow > ExpirationDate;
        #endregion

        /// <summary>
        /// Increment request count
        /// </summary>
        /// <returns>Request count</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IncrementRequestCount() => ++RequestCount;

        /// <summary>
        /// Create a new Token ticket
        /// </summary>
        /// <param name="name">Name</param>
        /// <param name="key">Api key</param>
        /// <param name="timeout">Token timeout</param>
        /// <returns>TokenTicket instance</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TokenTicket CreateTicket(string name, string key, int timeout)
        {
            var now = DateTime.UtcNow;
            return new TokenTicket
            {
                Value = now.ToString("MMddHHmm") + Guid.NewGuid().ToString("N"),
                Name = name,
                Key = key,
                IssueDate = now,
                ExpirationDate = now.AddMinutes(timeout),
                Timeout = timeout
            };
        }

        /// <summary>
        /// Get the TokenResponse instance from the Token Ticket
        /// </summary>
        /// <returns>TokenResponse instance</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TokenResponse GetTokenResponse()
        {
            return new TokenResponse
            {
                Token = Value,
                Timeout = (int)Math.Ceiling((ExpirationDate - DateTime.UtcNow).TotalMinutes)
            };
        }
    }
}
