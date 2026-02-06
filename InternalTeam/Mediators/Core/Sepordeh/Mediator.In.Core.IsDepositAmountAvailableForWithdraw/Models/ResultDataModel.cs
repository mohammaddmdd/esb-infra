using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.IsDepositAmountAvailableForWithdraw.Models
{
    public class ResultDataModel
    {
        public bool IsDepositAmountAvailableForWithdraw { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                IsDepositAmountAvailableForWithdraw = responseModel.IsDepositAmountAvailableForWithdraw.ToSafeBool()
            };
        }
    }
}
