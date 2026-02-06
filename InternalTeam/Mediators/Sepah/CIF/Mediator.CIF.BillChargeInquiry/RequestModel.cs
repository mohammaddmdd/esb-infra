using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.CIF.BillChargeInquiry
{
    public class RequestModel
    {
        [Description("شناسه یکتا")]
        public string Guid { get; set; }

        [Description("کد محصول")]
        public int ProductId { get; set; }

        [Description("شناسه پرداخت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string PaymentId { get; set; }

        [Description("شناسه قبض")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string BillId { get; set; }
    }
}
