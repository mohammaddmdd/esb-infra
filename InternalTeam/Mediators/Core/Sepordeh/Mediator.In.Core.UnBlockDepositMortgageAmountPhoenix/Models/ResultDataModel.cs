using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.UnBlockDepositMortgageAmountPhoenix.Models
{
    public class ResultDataModel
    {
        public string TransactionDate { get; set; }

        public static ResultDataModel Create(GeneralVO responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                TransactionDate = responseModel.responseDateTime
            };
        }
    }
}


