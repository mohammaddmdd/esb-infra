using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.ChargingWithAccount
{
    public class RequestModel
    {
        [Description("شماره تراکنش")]
        public string TransactionId { get; set; }

        [Description("شناسه یکتا")]
        public string Guid { get; set; }

        [Description("کد محصول")]
        public int ProductId { get; set; }

        [Description("شناسه محصول")]
        public string ProductItems { get; set; }

        [Description("کد سازمان")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string CompanyCode { get; set; }

        [Description("تعداد سفارش شارژ")]
        public int ChargeCount { get; set; }

        [Description("مبلغ شارژ")]
        [JsonProperty(Required = Required.Always)]
        public long ChargeAmt { get; set; }

        [Description("شماره حساب یا شماره کارت مسک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string DepositNumber { get; set; }

        [Description("شماره حساب یا شماره کارت مسک")]
        public string PAN { get; set; }

        [Description("شماره پیگیری")]
        public string TraceNo { get; set; }

        [Description("شماره ارجاع")]
        public string ReferenceNo { get; set; }

        [Description("کد شعبه")]
        public string BranchIndex { get; set; }

        [Description("کد ناحیه")]
        public string RegionIndex { get; set; }

        [Description("تاریخ درخواست")]
        public string RequestDate { get; set; }

        [Description("زمان درخواست")]
        public string RequestTime { get; set; }

        [Description("نوع ترمینال")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string TerminalType { get; set; }
        public List<Detail> SystemMetaData { get; set; }

    }
    public class IssueDocument
    {
        public string TransactionId { get; set; }
        public string TransferBillNumber { get; set; }
        public string SourceAccount { get; set; }
        public long SourceAmount { get; set; }
        public string BranchCode { get; set; }
        public string DocumentItemType { get; set; }
        public TransactionKind TransactionKind { get; set; }
        public string CurrentBranch { get; set; }
        public List<DocumentItem> DocumentItem { get; set; }
        public string DocumentTitle { get; set; }

    }
    public class DocumentItem
    {
        public bool? IsDebtor { get; set; }
        public string AccountNumber { get; set; }
        public string DocumentItemType { get; set; }
        public decimal Amount { get; set; }
        public string Comment { get; set; }
        public string BranchCode { get; set; }
        public List<Detail> SystemMetaData { get; set; }
    }
    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class Creditor
    {
        public string DestinationAccount { get; set; }
        public long DestinationAmount { get; set; }
        public string BranchCode { get; set; }
        public string DocumentItemType { get; set; }
    }
}
