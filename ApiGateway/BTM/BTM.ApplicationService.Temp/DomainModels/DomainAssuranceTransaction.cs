using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.DomainModels
{
    public class DomainAssuranceTransaction
    {
        public int Id { get; set; }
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
        public string TransferBillNumber { get; set; }
        public string CustomerComment { get; set; }
        public string InsurerShare { get; set; }
        public string InsurerComment { get; set; }
        public string BankShare { get; set; }
        public string BankComment { get; set; }
        public string InsurerAccount { get; set; }
        public string BankAccount { get; set; }        
        public bool IsSuccess { get; set; }
        public int DataKind { get; set; }
        public string DataKindName { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
    }
}
