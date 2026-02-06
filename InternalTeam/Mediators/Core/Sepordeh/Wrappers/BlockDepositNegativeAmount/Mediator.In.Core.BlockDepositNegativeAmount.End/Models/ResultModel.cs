using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.BlockDepositNegativeAmount.End.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        
        public static string Set(BlockDepositMortgageAmountPhoenixResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = responseModel.IsSuccess,
                Message = responseModel.Message,
                RsCode = responseModel.RsCode,
                ResultData = responseModel.ResultData != null ?  Result.Set(responseModel) : null
            }.ToJson();
        }
    }
    public class Result
    {
        public string NegativeBlockOrUnBlockLetterId { get; set; }
        public string TransactionDate { get; set; }
        public static Result Set(BlockDepositMortgageAmountPhoenixResponseModel responseModel)
        {
            if (responseModel == null)
                return null;
            return new Result
            {
                NegativeBlockOrUnBlockLetterId = responseModel.ResultData?.TraceNumber,
                TransactionDate = responseModel.ResultData?.TransactionDate,
            };
        }
    }
}
