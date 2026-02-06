using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Core.Tashilat.SaveDepositUsage.Models
{
    public class ResultData
    {
        public string TransactionCode { get; set; }

        public static ResultData Create(GeneralVO data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                TransactionCode = data.transactionCode
            };
        }
    }
}