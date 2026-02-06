using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.SatnaB2CTransactions
{
    public class SatnaB2CTransaction : BaseTransactionModel
    {
        public string Amount { get; set; }
        public string DetailType { get; set; }
        public string SourceAccount { get; set; }
        public string RecieverNameOrCompanyType { get; set; }
        public string RecieverFamilyNameOrCompanyName { get; set; }
        public string DestinationIban { get; set; }
        public string InstructionId { get; set; }
        public string RecieverNationalCode { get; set; }
        public string UserReferenceNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public string Status { get; set; }
        public string TransactionChannel { get; set; }
        public string ErrorCode { get; set; }
        public string TransactionCode { get; set; }
        public string Branch { get; set; }
        public string TransactionNumber { get; set; }
        public bool IsAutoVerify { get; set; }
        public bool IsDirectVerify { get; set; }
        public string MetaData { get; set; }
        public bool? IsNewSatna { get; set; } 
    }
}
