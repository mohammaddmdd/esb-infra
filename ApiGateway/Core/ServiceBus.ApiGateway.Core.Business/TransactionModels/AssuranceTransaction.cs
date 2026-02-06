using System;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class AssuranceTransaction : TransactionObject
    {
        public string TransactionId { get; set; }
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
        public bool IsSuccess { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
        public string TransferBillNumber { get; set; }
    }
}
