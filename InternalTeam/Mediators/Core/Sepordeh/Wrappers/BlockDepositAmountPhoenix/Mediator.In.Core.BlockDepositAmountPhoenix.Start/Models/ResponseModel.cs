using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.Core.BlockDepositAmountPhoenix.Start.Models
{
    public class BlockedUser
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SsoId { get; set; }
        public int SsoIssuerCode { get; set; }
        public string ProfileImage { get; set; }
    }

    public class Currency
    {
        public string Name { get; set; }
        public string Code { get; set; }
    }

    public class Issuer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SsoId { get; set; }
        public int SsoIssuerCode { get; set; }
        public object ProfileImage { get; set; }
    }

    public class LetterInfo
    {
        public int LetterIdentifier { get; set; }
        public string Title { get; set; }
        public string Number { get; set; }
        public string Date { get; set; }
        public string ReceiptDate { get; set; }
        public string Context { get; set; }
        public string Organization { get; set; }
        public string CauseValue { get; set; }
        public object FileAddress { get; set; }
    }

    public class Result
    {
        public int Id { get; set; }
        public Currency Currency { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }
        public double Amount { get; set; }
        public string CreationDate { get; set; }
        public Issuer Issuer { get; set; }
        public string SrcWallet { get; set; }
        public double UnblockAmount { get; set; }
        public string Context { get; set; }
        public BlockedUser BlockedUser { get; set; }
        public LetterInfo LetterInfo { get; set; }
        public double WillBeBlockAmount { get; set; }
        public Wallet Wallet { get; set; }
        public object Deadline { get; set; }
        public string CauseType { get; set; }
        public object BranchCode { get; set; }
        public string TransactionId { get; set; }
    }

    public class ResultData
    {
        public string ReferenceNumber { get; set; }
        public int Count { get; set; }
        public string Ott { get; set; }
        public Result Result { get; set; }
    }

    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultData ResultData { get; set; }
    }

    public class Wallet
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }
}