/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Peninsular.Api.Common.Server.Mappers
{
    /// <summary>
    /// Api Model Mapper
    /// </summary>
    public interface IApiModelMapper
    {
		/// <summary>
		/// Show on swagger definition
		/// </summary>
		bool ShowOnSwaggerDefinition { get; }
        /// <summary>
        /// Gets the Request Model Type
        /// </summary>
        /// <returns>Request Model Type</returns>
        Type GetRequestModelType();
        /// <summary>
        /// Gets the Response Model Type
        /// </summary>
        /// <returns>Response Model Type</returns>
        Type GetResponseModelType();
    }
}
