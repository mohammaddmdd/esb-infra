namespace ServiceBus.ApiGateway.Core.Business.TransactionModels

{
    public class WithdrawIssueTransactionType : TransactionObject
    {
        public string BillSerialNumber { get; set; }
        public string SecondaryBillSerialNumber { get; set; }
        public long Amount { get; set; }
        public string DebtorDepositNumber { get; set; }
        public string NationalCode { get; set; }
        public string CreditorDepositNumber { get; set; }
    }
}
