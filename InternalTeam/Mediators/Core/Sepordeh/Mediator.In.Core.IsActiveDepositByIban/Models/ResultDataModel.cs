using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.IsActiveDepositByIban.Models
{
    public class ResultDataModel
    {
        public bool? IsActiveDeposit { get; set; }

        public static ResultDataModel Set(ResponseModel responseModel)
        {
            if (responseModel == null)
                return null;
            return new ResultDataModel
            {
                IsActiveDeposit = responseModel.IsActiveDeposit.ToSafeBool()
            };
        }
    }
}


