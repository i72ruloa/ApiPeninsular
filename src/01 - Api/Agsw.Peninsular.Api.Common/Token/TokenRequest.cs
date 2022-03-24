/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Serialization;
using TWCore;
using TWCore.Security;

namespace Agsw.Peninsular.Api.Common.Token
{
    /// <summary>
    /// Token Request Model
    /// </summary>
    [DataContract]
    public class TokenRequest
    {
        #region Properties
        /// <summary>
        /// Api key value
        /// </summary>
        [XmlAttribute, DataMember]
        public string Key { get; set; }
        /// <summary>
        /// Phrase to validate
        /// </summary>
        [XmlAttribute, DataMember]
        public string Phrase { get; set; }
        /// <summary>
        /// Client Host info
        /// </summary>
        [XmlAttribute, DataMember]
        public string Host { get; set; }
        /// <summary>
        /// Client UserAgent info
        /// </summary>
        [XmlAttribute, DataMember]
        public string UserAgent { get; set; }
        /// <summary>
        /// Client IpAddress
        /// </summary>
        [XmlAttribute, DataMember]
        public string IpAddress { get; set; }
        #endregion

        /// <summary>
        /// Checks if the current Phrase is Ok
        /// </summary>
        /// <param name="secretKey">Api secret key</param>
        /// <returns>true if the phrase is ok; otherwise, false</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CheckPhrase(string secretKey)
        {
            Ensure.ArgumentNotNull(secretKey, "The secret is empty");
            var utcNow = DateTime.UtcNow.Date;
            var hash = GetPhrase(Key, secretKey, utcNow);
            if (Phrase == hash)
                return true;
            if (DateTime.UtcNow.Hour <= 1) // puede ser que ya se ha cambiado de día (máximo dos horas), pero recibimos una frase del dia anterior por desincronización.
            {
                var hashPrevious = GetPhrase(Key, secretKey, DateTime.UtcNow.Date.AddDays(-1));
                return Phrase == hashPrevious;
            }
            if (DateTime.UtcNow.Hour >= 22) // puede ser que para el servidor sean las 22 o las 23 pero recibimos una frase del dia siguiente por desincronización.
            {
                var hashNext = GetPhrase(Key, secretKey, DateTime.UtcNow.Date.AddDays(1));
                return Phrase == hashNext;
            }
            return false;
        }
        /// <summary>
        /// Sets the Phrase from the secret key
        /// </summary>
        /// <param name="secretKey">Api secret key</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetPhrase(string secretKey)
        {
            Phrase = GetPhrase(Key, secretKey, DateTime.UtcNow);
        }
        /// <summary>
        /// Gets the Phrase 
        /// </summary>
        /// <param name="key">Api key</param>
        /// <param name="secretKey">Api key secret</param>
        /// <param name="utcDate">Utc time</param>
        /// <returns>Api phrase</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static string GetPhrase(string key, string secretKey, DateTime utcDate)
        {
			Core.Log.InfoDetail("Key: " + key + " Secret: " + secretKey);
			Core.Log.InfoDetail(utcDate.Year.ToString("0000") + utcDate.Month.ToString("00") + utcDate.Day.ToString("00"));
			var hash1 = GenerateHash(key + secretKey);
			Core.Log.InfoDetail("hash1 : " + hash1);
            var hash2 = GenerateHash(utcDate.Year.ToString("0000") + utcDate.Month.ToString("00") + utcDate.Day.ToString("00"));
			Core.Log.InfoDetail("hash2 : " + hash2);
            var finalHash = GenerateHash(hash1 + hash2);
			Core.Log.InfoDetail("finalHash : " + finalHash);
            return finalHash;
        }

		public static string GenerateHash(string input)
		{
			// Use a new engine every time
			using (var hashEngine = SHA256.Create())
			{
				var bytes = Encoding.UTF8.GetBytes(input);
				var hash = HexStringFromBytes(hashEngine.ComputeHash(bytes, 0, bytes.Length));

				return hash;
			}
		}

		private static string HexStringFromBytes(IEnumerable<byte> bytes)
		{
			var sb = new StringBuilder();

			foreach (var b in bytes)
			{
				var hex = b.ToString("x2");
				sb.Append(hex);
			}

			return sb.ToString();
		}
	}
}
