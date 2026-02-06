using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.CreateToGrantLoanTransactions
{
    public class CreateToGrantLoanTransaction : BaseTransactionModel
    {
        public int CustomerNumber { get; set; }
        public string LoanTypeCode { get; set; }
        public long Amount { get; set; }
        public long GrantAmount { get; set; }
        public string ManualId { get; set; }
        public string GrantDepositNumber { get; set; }
        public string MetaData { get; set; }


    }
}
