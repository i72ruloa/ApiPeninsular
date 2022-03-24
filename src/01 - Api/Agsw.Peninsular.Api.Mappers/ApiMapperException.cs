/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Peninsular.Budget.Api.Mappers
{
	/// <summary>
	/// Api Mapper Exception
	/// </summary>
	public class ApiMapperException : Exception
    {
		public ApiMapperException() { }
		public ApiMapperException(string message) : base(message) { }
		public ApiMapperException(string message, Exception innerException) : base(message, innerException) { }
	}
}
