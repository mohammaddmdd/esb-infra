using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.IPG.Result.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.IPG.Result.Models
{
    public class BaseResponse
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }        
    }

    public class CardInfoResponse : BaseResponse
    {        
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public CardInfoResponseResultData ResultData { get; set; }
    }

    public class TransferResponse : BaseResponse
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public TransferResponseResultData ResultData { get; set; }
    }

    public class CardAuthenticateResponse : BaseResponse
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public CardAuthenticateResponseResultData ResultData { get; set; }
    }
}
