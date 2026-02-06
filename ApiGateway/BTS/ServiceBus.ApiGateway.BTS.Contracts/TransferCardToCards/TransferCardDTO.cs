using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.BTS.Contracts.TransferCardToCards
{
    public class TransferCardDTO
    {
        public bool IsSuccess { get; set; }
        public long Amount { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public TransactionKind DataKind { get; set; }
        public string MerchantId { get; set; }
        public string TermId { get; set; }
        public string TerminalType { get; set; }
        public string ReferenceNumber { get; set; }
        public string EncryptDestinationPAN { get; set; }
        public string EncryptSourcePAN { get; set; }
    }
}
