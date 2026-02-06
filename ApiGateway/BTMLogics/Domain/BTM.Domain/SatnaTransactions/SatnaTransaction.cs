using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System;

namespace BTM.Domain.SatnaTransactions
{
    public class SatnaTransaction : BaseTransactionModel
    {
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
        public string Date { get; set; }
        public string UserReferenceNumber { get; set; }
        public string ErrorCode { get; set; }
        public bool? IsAutoVerify { get; set; }
        public bool? AutoConfirmRequest { get; set; }
        public DateTime? ActivationDateTime { get; set; }
        public bool? IsDirectVerify { get; set; }
        public string Branch { get; set; }
        public string MetaData { get; set; }
        public string ShaparakTrackingNumber { get; set; }
        public string ShaparakReferenceNumber { get; set; }
        public string Description { get; set; }
        public int Status { get; set; }
        public string Error { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public bool? IsNewSatna { get; set; }  
    }
}