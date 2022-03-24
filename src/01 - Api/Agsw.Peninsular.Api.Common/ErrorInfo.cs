/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Linq;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Api.Common
{
	/// <summary>
	/// Error information
	/// </summary>
	[DataContract]
    public class ErrorInfo : ICloneable
    {
        /// <summary>
        /// Error id
        /// </summary>
        [XmlAttribute, DataMember]
        public string Id { get; set; }
        /// <summary>
        /// Error description
        /// </summary>
        [XmlAttribute, DataMember]
        public string Description { get; set; }
		/// <summary>
		/// Error Messages
		/// </summary>
        [XmlArray("Messages"), XmlArrayItem("Message"), DataMember]
		public string[] Messages { get; set; }

        #region .ctor
        /// <summary>
        /// Error information
        /// </summary>
        public ErrorInfo()
        {
        }
        /// <summary>
        /// Error information
        /// </summary>
        /// <param name="id">Error id</param>
        /// <param name="description">Error description</param>
        public ErrorInfo(string id, string description)
        {
            Id = id;
            Description = description;
        }
		/// <summary>
		/// Error information
		/// </summary>
		/// <param name="id">Error id</param>
		/// <param name="description">Error description</param>
		/// <param name="messages">Error messages</param>
		public ErrorInfo(string id, string description, string[] messages)
		{
			Id = id;
			Description = description;
			Messages = messages;
		}
		/// <summary>
		/// Error information
		/// </summary>
		/// <param name="baseInfo">Base error info</param>
		/// <param name="messages">Error messages</param>
		public ErrorInfo(ErrorInfo baseInfo, string[] messages)
		{
			Id = baseInfo.Id;
			Description = baseInfo.Description;
			Messages = messages;
		}
		#endregion

		/// <inheritdoc />
		public override string ToString()
        {
            return "[" + Id + "]: " + Description;
        }

		/// <summary>
		/// Clone the error info instnace
		/// </summary>
		/// <returns>New error info instance</returns>
		public object Clone()
		{
			return new ErrorInfo(Id, Description, Messages?.ToArray());
		}
	}
}
