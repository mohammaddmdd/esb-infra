using System;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class PayaTransferTransaction : TransactionObject
    {
        public string SourceIBAN { get; set; }
        public string DestinationNationalCode { get; set; }
        public string DestinationFirstName { get; set; }
        public string DestinationLastName { get; set; }
        public string DestinationBranchCode { get; set; }
        public string DestinationIBAN { get; set; }
        public string TransactionAmount { get; set; }
        public string TransactionBillNumber { get; set; }
    }
}
