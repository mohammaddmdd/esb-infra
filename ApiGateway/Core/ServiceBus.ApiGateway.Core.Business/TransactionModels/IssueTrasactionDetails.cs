namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    public class IssueTransactionDetail 
    {
        public bool IsDeptor { get; set; }
        public string AccountNumber { get; set; }
        public string BranchCode { get; set; }
        public long Amount { get; set; }
        public string Comment { get; set; }
        public string DocumentItemType { get; set; }
        public string BillNumber { get; set; }
    }
}
