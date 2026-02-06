using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.BlockAmountForSiagh.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BlockOrUnBlockLetterId { get; set; }
        public string TransactionDate { get; set; }


        public static string Create(Message message, GeneralVO responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                BlockOrUnBlockLetterId = responseModel?.otherValues?.GetValue("blockOrUnBlockLetterId"),
                TransactionDate = responseModel?.responseDateTime,
                Message = message.FaMessage,
                RsCode = message.RsCode,

            }.ToJson();
        }
    }
}