using ServiceBus.ApiGateway.BTS.Contracts.Transactions.DTOs;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.BTS.Contracts.DepositStateChangesTransactions
{
    public class DepositStateChangesTransactionDTO
    {
        public TransactionDTO Transaction { get; set; }
        public int Organization { get; set; }
        public string LetterNumber { get; set; }
        public int PersonType { get; set; }
        public string PersonCode { get; set; }
        public long BlockAmount { get; set; }
        public long BlockedAmount { get; set; }
        public string AccountNumber { get; set; }
        public string DueDate { get; set; }
        public string ErrorCode { get; set; }
        public string TransactionCode { get; set; }
        public string BlockLetterNumber { get; set; }
        public int FlowIndex { get; set; }
        public int Id { get; set; }
        public string TransactionId { get; set; }
        public bool IsSuccess { get; set; }
        public TransactionKind TransactionType { get; set; }
        public string RequestZone { get; set; }
        public int RsCode { get; set; } = 0;
        public string Message { get; set; }
        public DateTime CreateDateTime { get; set; }
        public string RequestId { get; set; }
        public DateTime? BaseDateTime { get; set; }
        public DateTime InsertDate { get; set; }
    }
}
