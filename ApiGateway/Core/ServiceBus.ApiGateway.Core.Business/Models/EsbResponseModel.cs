using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class EsbResponseBasicModel
    {
        [JsonProperty("RsCode")]
        public int RsCode { get; set; }
        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }
        [JsonProperty("Message")]
        public string Message { get; set; }

        public static EsbResponseBasicModel Set(Message message)
        {
            if (message == null)
                return null;
            return new EsbResponseBasicModel
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage
            };
        }
    }

    public class EsbResponseModel
    {
        [JsonProperty("RsCode")]
        public int RsCode { get; set; }
        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }
        [JsonProperty("Message")]
        public string Message { get; set; }
        [JsonProperty("ResultData")]
        public object ResultData { get; set; }

        public static EsbResponseModel Set(Message message,object content)
        {
            if (message == null)
                return null;
            return new EsbResponseModel
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = content
            };
        }
    }
}
