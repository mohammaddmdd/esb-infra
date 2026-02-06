using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.CanBeDeposited.Models
{
    public class ResultDataModel
    {
        public bool CanDepositFromDeposit { get; set; }


        public static ResultDataModel Create(ResponseModel responseModel)
        {

            if (responseModel == null || responseModel.CanDepositFromDeposit == null)
                return null;

            return new ResultDataModel
            {
                CanDepositFromDeposit = responseModel.CanDepositFromDeposit.ToSafeBool()
            };
        }
    }
}
