using Mediator.Ex.Pod.UsersIdentity.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Pod.UsersIdentity.Models.ResultModels
{
    public class ResultToken
    {
        public string AccessToken { get; set; }

        public long? AccessTokenExpiry { get; set; }

        public string IdToken { get; set; }

        public string RefreshToken { get; set; }

        public static ResultToken Set(ResponseToken response)
        {
            if (response == null)
                return null;

            return new ResultToken()
            {
                AccessToken = response.AccessToken,
                AccessTokenExpiry = response.AccessTokenExpiry,
                IdToken = response.IdToken,
                RefreshToken = response.RefreshToken
            };
        }
    }
}
