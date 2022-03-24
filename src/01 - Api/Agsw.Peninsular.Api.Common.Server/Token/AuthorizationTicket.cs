/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Api.Common.Server.Token
{
    /// <summary>
    /// Authorization Ticket
    /// </summary>
    [DataContract, Serializable]
    public class AuthorizationTicket
    {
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
        /// Numbers of created tokens
        /// </summary>
        [XmlAttribute, DataMember]
        public int TokensCreated { get; set; }
        /// <summary>
        /// Token creation start date
        /// </summary>
        [XmlAttribute, DataMember]
        public DateTime TokenCreationStartDate { get; set; }
        /// <summary>
        /// Token creation last date
        /// </summary>
        [XmlAttribute, DataMember]
        public DateTime TokenCreationLastDate { get; set; }
        /// <summary>
        /// Increment token creation
        /// </summary>
        /// <returns>Number of tokens created</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IncrementTokenCreation() => ++TokensCreated;
    }
}