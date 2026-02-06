using ResultData = Mediator.Ex.Sitaad.Tax.SettlementInquiryByTaxId.Models.SubModels.ResultData;
using Mediator.Ex.Sitaad.Tax.SettlementInquiryByTaxId.Models.SubModels;
using Mediator.Ex.Sitaad.Tax.SettlementInquiryByTaxId.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.SettlementInquiryByTaxId.Models
{
    public interface IResponseBody { }
    public class Result : IResponseBody
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, DataResponse response = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.Create(response)
            };
        }
    }
}
