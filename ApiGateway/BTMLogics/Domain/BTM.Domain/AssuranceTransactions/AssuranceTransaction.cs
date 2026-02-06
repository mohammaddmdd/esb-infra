using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.AssuranceTransactions
{

    public class AssuranceTransaction : BaseTransactionModel
    {
        public long InsuranceAmount { get; set; }
        public string InsuranceDate { get; set; }
        public string InsuranceDeadLine { get; set; }
        public string InsuranceNumber { get; set; }
        public string RequestedInsurance { get; set; }
        public string InsuranceCompany { get; set; }
        public string Serial { get; set; }
        public string TransactionCode { get; set; }
        public string CustomerAccount { get; set; }
        public string CustomerComment { get; set; }
        public string InsurerShare { get; set; }
        public string InsurerComment { get; set; }
        public string BankShare { get; set; }
        public string BankComment { get; set; }
        public string InsurerAccount { get; set; }
        public string BankAccount { get; set; }
        public string ErrorCode { get; set; }
        public string TransferBillNumber { get; set; }
        public string MetaData { get; set; }
    }
}
