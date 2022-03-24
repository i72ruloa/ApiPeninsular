/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace Agsw.Peninsular.Api.Common
{
	/// <summary>
	/// Error information wrapper exception
	/// </summary>
	[DataContract, Serializable]
	public class ErrorInfoWrapperException : Exception
	{
		/// <summary>
		/// Error information
		/// </summary>
		[DataMember]
		public ErrorInfo Error { get; }

		/// <summary>
		/// Error information wrapper exception
		/// </summary>
		/// <param name="errorInfo">Error information</param>
		public ErrorInfoWrapperException(ErrorInfo errorInfo) : base($"{errorInfo.Id}: {errorInfo.Description}")
		{
			Error = errorInfo;
			SaveErrorInfoData(errorInfo);
		}

		/// <summary>
		/// Error information wrapper exception
		/// </summary>
		/// <param name="errorInfo">Error information</param>
		/// <param name="message">Additional error message</param>
		public ErrorInfoWrapperException(ErrorInfo errorInfo, string message) : base($"{errorInfo.Id}: {errorInfo.Description}. {message}")
		{
			Error = errorInfo;
			SaveErrorInfoData(errorInfo);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void SaveErrorInfoData(ErrorInfo errorInfo)
		{
			if (errorInfo != null)
			{
				Data.Add(nameof(errorInfo.Id), errorInfo.Id);
				Data.Add(nameof(errorInfo.Description), errorInfo.Description);
				if (errorInfo.Messages != null && errorInfo.Messages.Length > 0)
				{
					for (var i = 0; i < errorInfo.Messages.Length; i++)
						Data.Add("Message-" + i, errorInfo.Messages[i]);
				}
			}
		}
	}
}
