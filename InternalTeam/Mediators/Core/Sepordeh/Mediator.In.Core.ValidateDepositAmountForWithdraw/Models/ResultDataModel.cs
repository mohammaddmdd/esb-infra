using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.ValidateDepositAmountForWithdraw.Models
{
    public class ResultDataModel
    {
        public bool CanWithdrawFromDeposit { get; set; }

        public static ResultDataModel Create(CanWithdrawFromDepositDTO responseModel)
        {

            if (responseModel == null || responseModel.CanWithdrawFromDeposit == null)
                return null;

            return new ResultDataModel
            {
                CanWithdrawFromDeposit = responseModel.CanWithdrawFromDeposit.ToSafeBool()
            };
        }
    }
}
