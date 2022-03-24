/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Api.Common.Server
{
    /// <inheritdoc />
    /// <summary>
    /// Api response object
    /// </summary>
    /// <typeparam name="T">Type of response</typeparam>
    [XmlRoot("ApiResponse")]
    [DataContract, Serializable]
    public class ApiResponse<T> : IApiResponse
    {
        /// <inheritdoc />
        /// <summary>
        /// Response status
        /// </summary>
        [XmlAttribute, DataMember]
        public ApiResponseStatus Status { get; set; }
        /// <inheritdoc />
        /// <summary>
        /// Error data in case response status is Error
        /// </summary>
        [XmlElement, DataMember]
        public ErrorInfo Error { get; set; }
        /// <summary>
        /// Response data in case response status is Ok
        /// </summary>
        [XmlElement, DataMember]
        public T Response { get; set; }
		object IApiResponse.Response => Response;

        #region .ctor
        /// <summary>
        /// Api response object
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ApiResponse()
        {
        }
        /// <summary>
        /// Api response object
        /// </summary>
        /// <param name="response">Response data</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ApiResponse(T response)
        {
            Status = ApiResponseStatus.Ok;
            Response = response;
        }
        #endregion

        /// <summary>
        /// Create an error Api Response
        /// </summary>
        /// <param name="error">Error info</param>
        /// <returns>Api response object</returns>
        public static ApiResponse<object> CreateErrorResponse(ErrorInfo error)
        {
            return new ApiResponse<object>
            {
                Status = ApiResponseStatus.Error,
                Error = error
            };
        }
    }
}
