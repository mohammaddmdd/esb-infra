using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.BillPaymentWithAccount
{
    public class RequestModel
    {
        [Description("شماره تراکنش")]
        public string TransactionId { get; set; }

        [Description("شناسه پرداخت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string PaymentId { get; set; }

        [Description("شناسه قبض")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string BillId { get; set; }

        [Description("مبلغ")]
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        [Description("حساب مشتری")]
        [JsonProperty(Required = Required.Always)]
        public string DepositNumber { get; set; }

        public string PAN { get; set; }

        [Description("شماره پیگیری")]
        public string TraceNo { get; set; }

        [Description("شماره ارجاع")]
        public string ReferenceNo { get; set; }

        [Description("کد شعبه")]
        public string BranchIndex { get; set; }

        [Description("کد منطقه")]
        public string RegionIndex { get; set; }

        [Description("ترمینال پرداخت کننده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string TerminalType { get; set; }

        public List<Detail> SystemMetaData { get; set; }
    }

    public class IssueDocument
    {
        public string BillId { get; set; }
        public string PayId { get; set; }
        public string TransactionId { get; set; }
        public string SourceAccount { get; set; }
        public long SourceAmount { get; set; }
        public TransactionKind TransactionKind { get; set; }
        public string CurrentBranch { get; set; }
        //  در صورتی که دسترسی شعبه کارت  با یوزر و پسورد شعبه ما امکان پذیر نبود این 2 فیلد و همچنین شرط مربوط به این سرویس 
        // در مدیاتور ثبت سند تغییر خواهد کرد.
        //public string UserName { get; set; }
        //public string Password { get; set; }

        public string DocumentItemType { get; set; }

        public List<DocumentItem> DocumentItem { get; set; }

        public string DocumentTitle { get; set; }
    }

    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class DocumentItem
    {
        public bool? IsDebtor { get; set; }
        public string AccountNumber { get; set; }
        public string DocumentItemType { get; set; }
        public string BranchCode { get; set; }
        public decimal Amount { get; set; }
        public string Comment { get; set; }
        public string SequenceCounter { get; set; }
        public List<Detail> SystemMetaData { get; set; }
    }
}
