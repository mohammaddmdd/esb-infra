using ResultData = Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Calculate.Models.SubModels.ResultData;
using Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Calculate.Models.SubModels;
using Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Calculate.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Calculate.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, List<EsbRelationsResponse> relationsResponses = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.Create(relationsResponses)
            };
        }
    }
}
