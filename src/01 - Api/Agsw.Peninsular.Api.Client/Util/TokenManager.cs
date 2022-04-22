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
        private static string key = null;
        private static string secret = null;
        private static string token = null;

        private readonly static TokenManager _instance = new TokenManager();

        private TokenManager()
        {
			var config = Config.GetInstance();
			key = config.ApiKey;
			secret = config.ApiSecret;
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
