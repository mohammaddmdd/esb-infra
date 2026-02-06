using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;


namespace Mediator.Charging.InquiryTransaction
{
    public class RequestModel
    {
        [Description("شناسه تراکنش")]
        public string TransactionId { get; set; }

        [Description("شناسه یکتا")]
        public string Guid { get; set; }

        [Description("کد محصول")]
        public string ProductId { get; set; }

        [Description("شناسه محصول")]
        public string ProductItems { get; set; }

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

        [Description("کد سازمان")]
        [JsonProperty(Required = Required.Always)]
        public string CompanyCode { get; set; }

        [Description("تعداد سفارش شارژ")]        
        public int ChargeCount { get; set; }

        [Description("مبلغ شارژ")]
        [JsonProperty(Required = Required.Always)]
        public long ChargeAmt { get; set; }        

		[Description("نوع ترمینال")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string TerminalType { get; set; }

        [Description("تاریخ درخواست")]
        public string RequestDate { get; set; }

        [Description("زمان درخواست")]
        public string RequestTime { get; set; }
        public string ClientGuid { get; set; }
        public string Sender { get; set; }
    }
}
