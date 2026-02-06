using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.ChangeAssuranceBranch.Models
{
    public class ResultDataModel
    {
        public string TransactionCode { get; set; }

        public static ResultDataModel Create(GeneralVO response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                TransactionCode = response.transactionCode
            };
        }
    }

    
}
