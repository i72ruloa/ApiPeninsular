/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

namespace Agsw.Peninsular.Api.Common.Server
{
    /// <summary>
    /// Api Reponse interface
    /// </summary>
    public interface IApiResponse
    {
        /// <summary>
        /// Response status
        /// </summary>
        ApiResponseStatus Status { get; }
        /// <summary>
        /// Error data in case response status is Error
        /// </summary>
        ErrorInfo Error { get; }
		/// <summary>
		/// Response data in case response status is Ok
		/// </summary>
		object Response { get; }
	}
}
