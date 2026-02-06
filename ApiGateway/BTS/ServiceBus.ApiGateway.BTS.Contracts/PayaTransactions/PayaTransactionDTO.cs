using ServiceBus.ApiGateway.BTS.Contracts.Transactions.DTOs;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.BTS.Contracts.PayaTransactions
{
    public class PayaTransactionDTO
    {
        public string TransferMoneyBillNumber { get; set; }
        public string EndToEndId { get; set; }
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
        public string ShaparakTrackingNumber { get; set; }
        public string ShaparakReferenceNumber { get; set; }
        public string Error { get; set; }
        public string ErrorCode { get; set; }
        public bool IsAutoVerify { get; set; }
        public int Status { get; set; }
        public string Description { get; set; }
        public DateTime? ActivationDateTime { get; set; }
        public bool? IsDirectVerify { get; set; }
        public string Branch { get; set; }
        public int FlowIndex { get; set; }
        public int Id { get; set; }
        public string TransactionId { get; set; }
        public bool IsSuccess { get; set; }
        public TransactionDTO Transaction { get; set; }
        public TransactionKind TransactionType { get; set; }
        public string RequestZone { get; set; }
        public int RsCode { get; set; } = 0;
        public string Message { get; set; }
        public DateTime CreateDateTime { get; set; }
        public string RequestId { get; set; }
        public DateTime? BaseDateTime { get; set; }
        public DateTime InsertDate { get; set; } = DateTime.Now;
        public DateTime? RegistrationDate { get; set; }
    }
}
