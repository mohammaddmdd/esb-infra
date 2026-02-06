using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Models;

public class SsoDto
{
    public class SsoResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string AccessToken { get; set; }
        public static SsoResponse Success(string token)
        {
            return new SsoResponse
            {
                AccessToken = token,
                IsSuccess = true,
            };
        }
        public static SsoResponse Error(string message)
        {
            return new SsoResponse
            {
                Message = message,
                IsSuccess = false,
            };
        }
    }

    public class BaseResult
    {
        [JsonProperty("error")]
        public string Error { get; set; }
        [JsonProperty("error_description")]
        public string Error_Description { get; set; }
        public HttpStatusCode StatusCode { get; set; }
    }

    public class ClientCredentionalResult : BaseResult
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }
        [JsonProperty("token_type")]
        public string TokenType { get; set; }
        [JsonProperty("expires_in")]
        public long ExpireIn { get; set; }
        [JsonProperty("scope")]
        public string Scope { get; set; }
        [JsonProperty("iat")]
        public long IsuueAt { get; set; }
    }
}
