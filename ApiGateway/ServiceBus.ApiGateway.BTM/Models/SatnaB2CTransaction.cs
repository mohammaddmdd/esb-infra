using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Models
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
    }
}
