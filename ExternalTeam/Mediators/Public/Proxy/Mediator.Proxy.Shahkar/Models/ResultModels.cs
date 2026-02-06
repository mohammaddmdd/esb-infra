using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using ResultData = Mediator.Proxy.Shahkar.Models.SubModels.ResultData;

namespace Mediator.Proxy.Shahkar.Models
{
    public class InternalServerErrorResult
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("messageCode")]
        public string MessageCode { get; set; }

        [JsonProperty("data")]
        public string Data { get; set; }

        public static InternalServerErrorResult Create(string message, string messageCode)
        {
            return new InternalServerErrorResult
            {
                MessageCode = messageCode,
                Message = message,
                Data = null,
            };
        }
    }

    public class EsbResult
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("response")]
        public long? Response { get; set; }

        [JsonProperty("comment")]
        public string Comment { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        public static EsbResult CreateUnSuccess(Message message ,int sourceCode,string reqId)
        {
            if (message is null) return null;

            return new EsbResult
            {
                Result = message.Title,
                RequestId = reqId,
                Response = sourceCode,
                Comment = message.FaMessage,
                Id = null,
            };
        }

        public static EsbResult CreateUnSuccess(ResultData data)
        {
            if (data is null)
                return null;

            return new EsbResult
            {
                Result = data.Result,
                RequestId = data.RequestId,
                Response = data.Response,
                Comment = data.Comment,
                Id = null
            };
        }

        public static EsbResult CreateSuccess(ResultData data)
        {
            if (data is null)
                return null;

            return new EsbResult
            {
                Result = data.Result,
                RequestId = data.RequestId,
                Response = data.Response,
                Comment = data.Comment,
                Id = null
            };
        }

        public static EsbResult Create(Message message ,int sourceCode)
        {
            if (message is null) 
                return null;

            return new EsbResult
            {
                Result = null,
                RequestId = $"{new Random().Next(1000, 9999)}{DateTime.Now:yyyyMMddHHmmssffffffff}",
                Response = sourceCode,
                Comment = message.FaMessage,
                Id = null,
            };
        }
    }
}
