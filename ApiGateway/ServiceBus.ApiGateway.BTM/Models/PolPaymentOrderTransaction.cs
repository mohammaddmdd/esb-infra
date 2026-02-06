using System;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public class PolPaymentOrderTransaction : BaseTransactionModel
    {
        public string ErrorCode { get; set; }
        public string Identifier { get; set; }
        public int? IdentifierType { get; set; }
        public string CustomerNumber { get; set; }
        public double? Amount { get; set; }
        public string DestIBAN { get; set; }
        public int? TerminalType { get; set; }
        public string Description { get; set; }
        public string ReferenceNumber { get; set; }
    }
}
