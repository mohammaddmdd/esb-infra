using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.DomainModels
{
    public class DomainPolPaymentTransaction
    {
        public string Identifier { get; set; }
        public int? IdentifierType { get; set; }
        public string CustomerNumber { get; set; }
        public double? Amount { get; set; }
        public string DestIBAN { get; set; }
        public int? TerminalType { get; set; }
        public string Description { get; set; }
        public string ReferenceNumber { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
        public int? PurposeCode { get; set; }
        public bool? WithOutInquiry { get; set; }
        public string CreditorFullName { get; set; }
        public string PaymentId { get; set; }
        public string EffectiveDate { get; set; }
        public string EndPointAddress { get; set; }
    }
}
