using Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResponseModels.BlockCredit;
using Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResponseModels.UnBlockCredit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public ResultData ResultData { get; set; }

        public static Result Create(ResponseUnBlockCredit unBlockCreditResponse)
        {
            return new Result
            {
                IsSuccess = unBlockCreditResponse.IsSuccess,
                RsCode = unBlockCreditResponse.RsCode,
                Message = unBlockCreditResponse.Message,
                ErrorList = unBlockCreditResponse.ErrorList,
                ResultData = ResultData.Create(unBlockCreditResponse.ResultData, null)
            };
        }

        public static Result Create(ResponseUnBlockCredit unBlockCreditResponse, ResponseBlockCredit blockCreditResponse)
        {
            return new Result
            {
                IsSuccess = blockCreditResponse.IsSuccess,
                RsCode = blockCreditResponse.RsCode,
                Message = blockCreditResponse.Message,
                ErrorList = blockCreditResponse.ErrorList,
                ResultData = ResultData.Create(unBlockCreditResponse.ResultData, blockCreditResponse.ResultData)
            };
        }
    }
}
