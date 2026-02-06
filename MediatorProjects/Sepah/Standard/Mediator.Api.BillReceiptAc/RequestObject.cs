using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mediator.Api.BillReceiptAc
{
    public class RequestObject
    {
        [Description("شناسه قبض")]
        [JsonProperty(Required = Required.Always, PropertyName = "BillId")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string BillId { get; set; }

        [Description("شناسه پرداخت")]
        [JsonProperty(Required = Required.Always, PropertyName = "PaymentId")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string PaymentId { get; set; }

        [Description("کد شعبه / کد بانک")]
        [JsonProperty(Required = Required.Always, PropertyName = "Bank")]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string Bank { get; set; }

        [Description("شناسه نحوه پرداخت")]
        public string ChannelType { get; set; }

        [JsonProperty(Required = Required.Always, PropertyName = "PayDateTime")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string PayDateTime { get; set; }

        [Description("کد رهگیری")]
        [JsonProperty(Required = Required.Always, PropertyName = "RefCode")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string RefCode { get; set; }

        [Description("مبلغ قبض")]
        [JsonProperty(Required = Required.Always, PropertyName = "Amount")]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string Amount { get; set; }

        [Description("کد نحوه پرداخت")]
        public string ChanelTypeCode { get; set; }

        public string PayDate { get => PayDateTime.Split(' ').FirstOrDefault().Replace("/", ""); }
        public string PayTime { get => PayDateTime.Split(' ').LastOrDefault(); }
    }
}
