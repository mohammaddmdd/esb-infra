using System;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class DepositIssueTransactionType : TransactionObject
    {
        public string BillSerialNumber { get; set; }
        public string SecondaryBillSerialNumber { get; set; }
        public long Amount { get; set; }
        public string DebtorDepositNumber { get; set; }
        public string NationalCode { get; set; }
        public string CreditorDepositNumber { get; set; }
        public string TransactionCode { get; set; }
        public long CurrentAmount { get; set; }        
        public string Message { get; set; }
    }
}
