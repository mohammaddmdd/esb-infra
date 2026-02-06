using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Cms.CardPrintingRequestStateInquiry.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, ResponseModel responseModels = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModels)
            }.ToJson();
        }
    }

    public class Result
    {
        public string CardPrintingRequestState { get; set; }
        public string CardPrintingRequestStateCode { get; set; }
        public string PhysicalCardState { get; set; }
        public string PhysicalCardStateCode { get; set; }
        public string CardPrintingRequestPersonnelUId { get; set; }
        public string CardPrintingRequestBranchCode { get; set; }
        public string CardPrintingRequestBranchName { get; set; }

        public static Result Set(ResponseModel responseModels)
        {
            if (responseModels == null)
                return null;

            return new Result
            {
                CardPrintingRequestState = responseModels.CardPrintingRequestState,
                CardPrintingRequestStateCode = responseModels.CardPrintingRequestStateCode,
                PhysicalCardState = responseModels.PhysicalCardState,
                PhysicalCardStateCode = responseModels.PhysicalCardStateCode,
                CardPrintingRequestPersonnelUId = responseModels.CardPrintingRequestPersonnelUId,
                CardPrintingRequestBranchCode = responseModels.CardPrintingRequestBranchCode,
                CardPrintingRequestBranchName = responseModels.CardPrintingRequestBranchName
            };
        }
    }
}
