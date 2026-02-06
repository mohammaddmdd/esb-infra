using System;
using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.PayaTransactions
{
    public class PayaTransaction : BaseTransactionModel
    {
        public string TransferMoneyBillNumber { get; set; }
        public string EndToEndId { get; set; }
        public string CustomerNumber { get; set; }
        public string DestinationIBAN { get; set; }
        public string NationalCode { get; set; }
        public string Amount { get; set; }
        public string SourceDepositNumber { get; set; }
        public string DepositIBAN { get; set; }
        public string TransactionCode { get; set; }
        public string SpecialNumber { get; set; }
        public string FullName { get; set; }
        public string AccountType { get; set; }
        public string DestAccount { get; set; }
        public string ShaparakTrackingNumber { get; set; }
        public string ShaparakReferenceNumber { get; set; }
        public string Error { get; set; }
        public string ErrorCode { get; set; }
        public bool IsAutoVerify { get; set; }
        public int Status { get; set; }
        public string Description { get; set; }
        public DateTime? ActivationDateTime { get; set; }
        public bool? IsDirectVerify { get; set; }
        public string Branch { get; set; }
        public string MetaData { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public bool? IsNewPaya { get; set; }
        public string PayaType { get; set; }
        public string PersonnelCode { get; set; }
        public string UserName { get; set; }
    }
}
