using Mediator.Proxy.Military.Dispatch.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Proxy.Military.Dispatch.Models
{
    public interface IResponseBody { }
    #region MilitaryResult
    public class ExceptionResult :IResponseBody
    {
        [JsonProperty("conversationId")]
        public string ConversationId { get; set; }

        [JsonProperty("payloadClass")]
        public string PayloadClass { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("payload")]
        public ExceptionPayloadResult Payload { get; set; }

        public static ExceptionResult Create(string type, string payloadClass, string exceptionCode, string exceptionMessage)
        {
            return new ExceptionResult
            {
                ConversationId = $"{new Random().Next(1000, 9999)}",
                PayloadClass = payloadClass,
                Type = type,
                Payload = ExceptionPayloadResult.Create(exceptionCode, exceptionMessage)
            };
        }
    }

    public class SuccessResult : IResponseBody
    {
        [JsonProperty("conversationId")]
        public string ConversationId { get; set; }

        [JsonProperty("payloadClass")]
        public string PayloadClass { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("payload")]
        public SuccessPayloadResult Payload { get; set; }

        public static SuccessResult Create(ResponseResultData response,string type, string payloadClass, Dictionary<string, string> resultMapping, string setExpiration = null)
        {
            if (response is null)
                return null;

            return new SuccessResult
            {
                ConversationId = $"{new Random().Next(1000, 9999)}",
                PayloadClass = payloadClass,
                Type = type,
                Payload = SuccessPayloadResult.Create(response, resultMapping, setExpiration)
            };
        }

        public static SuccessResult CreateDgt(DgtResponseResultData response, string type, string payloadClass, Dictionary<string, string> resultMapping, string setExpiration = null)
        {
            if (response is null)
                return null;

            return new SuccessResult
            {
                ConversationId = $"{new Random().Next(1000, 9999)}",
                PayloadClass = payloadClass,
                Type = type,
                Payload = SuccessPayloadResult.CreateDgt(response, resultMapping, setExpiration)
            };
        }
    }
    #endregion

    #region EsbResult
    public class EsbResult :IResponseBody
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public static EsbResult Create(Message message)
        {
            if(message is null)
                return null;

            return new EsbResult
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,    
                Message = message.FaMessage
            };
        }
    }
    #endregion
}
