using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.UnBlockDepositAmount.Order.Models
{
    public class ResponseModel
    {

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
    }

    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultBlockInfo Result { get; set; }
    }

    public class ResultBlockInfo
    {
        public long? Id { get; set; }
        public ResultCurrency Currency { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }
        public decimal? Amount { get; set; }
        public string CreationDate { get; set; }
        public ResultBlockedUser Issuer { get; set; }
        public string SrcWallet { get; set; }
        public decimal? UnblockAmount { get; set; }
        public string Context { get; set; }
        public string TransactionId { get; set; }
        public List<ResultUnblockInfoList> UnblockInfoList { get; set; }
        public ResultBlockedUser BlockedUser { get; set; }
        public ResultLetterInfo LetterInfo { get; set; }
        public decimal? WillBeBlockAmount { get; set; }
        public ResultWallet Wallet { get; set; }
        public string Deadline { get; set; }
        public string CauseType { get; set; }
        public decimal? BranchCode { get; set; }
    }
    public class ResultCurrency
    {
        public string Name { get; set; }

        public string Code { get; set; }
    }
    public class ResultBlockedUser
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        public string ProfileImage { get; set; }
    }

    public class ResultUnblockInfoList
    {
        public long? Id { get; set; }

        public string CreationDate { get; set; }

        public ResultBlockedUser Issuer { get; set; }

        public ResultUnblockInfoLetter UnblockInfoLetter { get; set; }

        public string Context { get; set; }
    }

    public class ResultUnblockInfoLetter
    {
        public long? Id { get; set; }

        public string Title { get; set; }

        public string Number { get; set; }

        public string Date { get; set; }

        public string ReceiptDate { get; set; }

        public string Context { get; set; }

        public string CauseValue { get; set; }

        public string FileAddress { get; set; }

        public string Organization { get; set; }
    }

    public class ResultLetterInfo
    {
        public long? Id { get; set; }

        public string Title { get; set; }

        public string Number { get; set; }

        public string Date { get; set; }

        public string ReceiptDate { get; set; }

        public string Context { get; set; }

        public string CauseValue { get; set; }

        public string FileAddress { get; set; }

        public string Organization { get; set; }
    }

    public class ResultWallet
    {
        public string Code { get; set; }

        public string Name { get; set; }
    }
}