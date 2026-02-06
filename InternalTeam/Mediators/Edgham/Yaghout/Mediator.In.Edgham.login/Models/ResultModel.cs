using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Edgham.login.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, string sessionId = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(sessionId)
            }.ToJson();
        }

        public class Result
        {
            public string SessionId { get; set; }
            public static Result Set(string sessionId)
            {
                return string.IsNullOrEmpty(sessionId) 
                    ? null
                    : new Result
                        {
                            SessionId = sessionId
                        };
            }
        }
        public class SessionObject
        {
            public string SessionId { get; set; }
            public DateTime InitialDateTime { get; set; }
        }
    }
}
