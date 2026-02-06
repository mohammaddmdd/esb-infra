using System;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Pol.PolPaymentOrder.Models
{
    [Serializable]
    public class PolPaymentTransaction : TransactionObject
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
        public string PaymentOrderIdentity { get; set; }

        internal static PolPaymentTransaction Set(InputRequest request)
        {
            if (request == null)
                return null;

            return new PolPaymentTransaction
            {
                Identifier = request.Identifier,
                IdentifierType = request.IdentifierType,
                CustomerNumber = request.CustomerNumber,
                Amount = request.Amount,
                DestIBAN = request.DestIBAN,
                TerminalType = request.TerminalType,
                Description = request.Description,
                PurposeCode = request.PurposeCode,
                WithOutInquiry = request.WithOutInquiry,
                CreditorFullName = request.CreditorFullName,
                PaymentId = request.PaymentId,
                EffectiveDate = request.EffectiveDate,
                PaymentOrderIdentity=request.PaymentOrderIdentity
            };
        }
    }
}
