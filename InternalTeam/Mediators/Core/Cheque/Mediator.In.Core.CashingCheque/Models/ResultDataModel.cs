using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.CashingCheque.Models
{
    public class ResultDataModel
    {
        public string TransactionCode { get; set; }

        public static ResultDataModel Create(GeneralVO generalResponseModel)
        {

            if (generalResponseModel == null)
                return null;

            return new ResultDataModel
            {
                TransactionCode = generalResponseModel.transactionCode
            };
        }
    }
}
