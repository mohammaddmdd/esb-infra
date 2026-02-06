using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.StagnantDepositStatus.Models
{
    public class ResultDataModel
    {
        public string IsStagnantDeposit { get; set; }
 
        public static ResultDataModel Create(ResponseModel responseModel)
        {

            if (responseModel == null || responseModel.IsStagnantDeposit == null)
                return null;

            return new ResultDataModel
            {
                IsStagnantDeposit = responseModel.IsStagnantDeposit
            };
        }
    }
}