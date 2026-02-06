using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.BlockDepositMortgageAmountPhoenix.Models
{
    public class ResultDataModel
    {
        public string DepositNumber { get; set; }
        public string TraceNumber { get; set; }
        public string TransactionDate { get; set; }

        public static ResultDataModel Create(GeneralVO responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                DepositNumber = responseModel.otherValues.GetValue("depositNumber"),
                TraceNumber = responseModel.otherValues.GetValue("traceNumber"),
                TransactionDate = responseModel.responseDateTime
            };
        }
    }
}
