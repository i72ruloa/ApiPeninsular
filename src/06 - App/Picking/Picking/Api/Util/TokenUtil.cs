/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Peninsular.Api.Client.Util
{
    public static class TokenUtil
    {
        /// <summary>
        /// Gets the Phrase 
        /// </summary>
        /// <param name="key">Api key</param>
        /// <param name="secretKey">Api key secret</param>
        /// <param name="utcDate">Utc time</param>
        /// <returns>Api phrase</returns>
        public static string GetPhrase(string key, string secretKey, DateTime utcDate)
        {
            var hash1 = GenerateHash(key + secretKey);
            var hash2 = GenerateHash(utcDate.Year.ToString("0000") + utcDate.Month.ToString("00") + utcDate.Day.ToString("00"));
            var finalHash = GenerateHash(hash1 + hash2);
            return finalHash;
        }

        private static string GenerateHash(string input)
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
