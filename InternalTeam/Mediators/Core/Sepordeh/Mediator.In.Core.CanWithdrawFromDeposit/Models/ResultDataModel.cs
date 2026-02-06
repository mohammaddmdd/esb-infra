using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.CanWithdrawFromDeposit.Models
{
    public class ResultDataModel
    {
        public bool CanWithdrawFromDeposit { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                CanWithdrawFromDeposit = responseModel.CanWithdrawFromDeposit.ToSafeBool()
            };
        }
    }
}
