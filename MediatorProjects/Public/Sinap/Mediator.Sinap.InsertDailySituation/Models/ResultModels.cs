using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Sinap.InsertDailySituation.Models.SubModels;

namespace Mediator.Sinap.InsertDailySituation.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }        

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TraceCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EsbSinapException SinapException { get; set; }

        public static Result Set(Message message, string traceCode = null, SinapException sinap = null)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                TraceCode = traceCode,
                SinapException = EsbSinapException.Set(sinap)
            };
        }
    }
}
