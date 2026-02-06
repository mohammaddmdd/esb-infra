using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.ExceptionHandler.V15.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItems> ErrorList { get; set; }        

        public static Result CreateUnSuccess(Message message, long rsCode, string providerCode)
        {           
            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = ResultData.Create(message, rsCode, providerCode)
            };
        }
    }

    public class ResultData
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

        public static ResultData Create(Message message, long rsCode, string providerCode)
        {
            return new ResultData
            {
                Result = message.EnMessage,
                RequestId = $"{providerCode}{DateTime.Now:yyyyMMddHHmmss}000000",
                Response = rsCode,
                Comment = message.FaMessage,
                Id = null
            };
        }
    }
}
