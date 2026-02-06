using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.GeneratePhoenixResponse.Models
{
    public class ResultDataModel
    {
        public string DepositNumber { get; set; }
        public string TraceNumber { get; set; }
        public string TransactionDate { get; set; }
        public string WithdrawTraceNumber { get; set; }
        public string DepositTraceNumber { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                DepositNumber = null,
                TraceNumber = responseModel.ResultData?.Result?.Id.ToSafeString(),
                WithdrawTraceNumber = null,
                DepositTraceNumber = null,
                TransactionDate = responseModel.ResultData?.Result?.CreationDate,
            };
        }
    }
}