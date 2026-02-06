using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Bourse.UnblockDepositAndTransferNoAuth
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string ClientAddress { get; set; }

        [Description("شماره رفع مسدودی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string UnblockNumber { get; set; }

        [Description("شماره شبا مبدا در بانک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string SourceSheba { get; set; }

        [Description("شماره شبا مقصد در بانک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string DestSheba { get; set; }

        [Description("مبلغ مسدودشده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string BlockedAmount { get; set; }

        [Description("مبلغ مسدودی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string Amount { get; set; }

        [Description("شرح رفع مسدودی")]
        [JsonProperty(Required = Required.Always)]
        public string UnblockComment { get; set; }

        [Description("شرح انتقال ")]
        [JsonProperty(Required = Required.Always)]
        public string TransferComment { get; set; }

        [Description("مابقی مبلغ مسدود شده با این شماره را رفع انسداد کند یا خیر")]
        [JsonProperty(Required = Required.Always)]
        public bool IsUnblockRemainAmount { get; set; }

        [Description("yyyy/MM/dd HH:mm:ss:fff")]
        public string Timestamp { get; set; }

        [Description("شناسه تراکنش مقدار یونیک")]
        public string TransactionId { get; set; }

        [Description("شناسه کارگزاری بورس")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string BrokerId { get; set; }
    }
}
