using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.UnblockDepositWithoutAmountPhoenix.Models
{
    public class ResultDataModel
    {
        public string TransactionDate { get; set; }

        public static ResultDataModel Create(GeneralVO response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                TransactionDate = response.responseDateTime
            };
        }
    }

    
}
