using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System;

namespace BTM.Domain.PolPaymentOrderTransactions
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
        public int? PurposeCode { get; set; }
        public bool? WithOutInquiry { get; set; }
        public string CreditorFullName { get; set; }
        public string PaymentId { get; set; }
        public string EffectiveDate { get; set; }
    }
}
