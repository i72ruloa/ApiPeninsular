/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using Peninsular.Api.Client.Api;
using Peninsular.Api.Client.Models.Token;

namespace Peninsular.Api.Client.Util
{
    public class TokenManager
    {
        private static string key = "c4b72bcf-d75a-4cac-a3af-e6d3876082fb";
        private static string secret = "mySecret";
        private static string token = null;

        private readonly static TokenManager _instance = new TokenManager();

        private TokenManager()
        {
        }

        public static TokenManager Instance
        {
            get
            {
                return _instance;
            }
        }

        public string GetToken(bool renew = false)
        {
            if (token == null || token == string.Empty || renew)
                token = RenewToken();
            return token;
        }

        private string RenewToken()
        {
            var phrase = TokenUtil.GetPhrase(key, secret, DateTime.Now);
            var tokenApi = new TokenApi();
            var tokenRq = new TokenRQ { Key = key, Phrase = phrase };
            var tokenRs = tokenApi.Post(tokenRq);
            if (tokenRs.Status ==  "Ok")
            {
                return tokenRs.Response.Token;
            }
            return null;
        }
    }
}
