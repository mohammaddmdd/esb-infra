using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Bourse.BlockCustomerDepositNoAuth
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always, PropertyName = "clientAddress")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string ClientAddress { get; set; }

        [Description("شناسه کارگزاری بورس")]
        [JsonProperty(Required = Required.Always, PropertyName = "brokerId")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string BrokerId { get; set; }

        [Description("شماره شبا")]
        [JsonProperty(Required = Required.Always, PropertyName = "sheba")]
        [JsonConverter(typeof(NonEmptyStringConverter))]        
        public string Sheba { get; set; }

        [Description("مبلغ مسدودی")]
        [JsonProperty(Required = Required.Always, PropertyName = "amount")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string Amount { get; set; }

        [Description("شماره مسدودی")]
        [JsonProperty(Required = Required.Always, PropertyName = "blockNumber")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string BlockNumber { get; set; }

        [Description("توضیحات")]
        [JsonProperty(Required = Required.Always, PropertyName = "comment")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string Comment { get; set; }

        [JsonProperty(PropertyName = "timestamp")]
        [Description("yyyy/MM/dd HH:mm:ss:fff")]
        public string Timestamp { get; set; }

        [JsonProperty(PropertyName = "transactionId")]
        [Description("شناسه تراکنش مقدار یونیک")]
        public string TransactionId { get; set; }
    }    
}
