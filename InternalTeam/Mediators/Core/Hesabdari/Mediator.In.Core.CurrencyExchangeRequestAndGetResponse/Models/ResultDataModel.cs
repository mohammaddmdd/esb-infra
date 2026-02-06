using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.CurrencyExchangeRequestAndGetResponse.Models
{
    public class ResultDataModel
    {
        public string TransactionCode { get; set; }

        public static ResultDataModel Create(GeneralVO responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                TransactionCode = responseModel.transactionCode
            };
        }
    }
}