using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.In.Core.BlockDepositAmountPhoenix.Start.Helper;

namespace Mediator.In.Core.BlockDepositAmountPhoenix.Start.Models
{
    public class ResultDataModel
    {
        public string DepositNumber { get; set; }
        public string TraceNumber { get; set; }
        public string TransactionDate { get; set; }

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
                TransactionDate = CommonHelper.ToPersianDate(responseModel.ResultData?.Result?.CreationDate),
            };
        }
    }
}


