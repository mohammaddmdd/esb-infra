using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Bourse.GetBlockingDetailsNoAuth
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string ClientAddress { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("شماره مسدودی")]
        public string BlockNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [Description("شناسه کارگزاری بورس")]
        public string BrokerId { get; set; }

        [Description("yyyy/MM/dd HH:mm:ss:fff")]
        public string Timestamp { get; set; } 

        [Description("شناسه تراکنش مقدار یونیک")]
        public string TransactionId { get; set; } 
    }   
}
