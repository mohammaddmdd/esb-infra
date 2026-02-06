using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ResultData = Mediator.Ex.Sitaad.SaftehV1.GuaranteeRequest.Result.Models.SubModels.ResultData;

namespace Mediator.Ex.Sitaad.SaftehV1.GuaranteeRequest.Result.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public ResultData ResultData { get; set; }
        public static Result Create(GuaranteeRequestInputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;
            return new Result
            {
                IsSuccess = inputRequest.IsSuccess,
                Message = inputRequest.Message,
                RsCode = inputRequest.RsCode,
                ResultData = ResultData.Create(inputRequest.ResultData)
            };
        }
    }
}
