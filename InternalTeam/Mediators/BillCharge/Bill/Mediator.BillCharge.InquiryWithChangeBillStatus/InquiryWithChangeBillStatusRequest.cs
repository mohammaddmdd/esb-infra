using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Xml.Serialization;

namespace Mediator.BillCharge.InquiryWithChangeBillStatus
{

    public class InquiryWithChangeBillStatusRequest
    {
        public int ProductId = 1;
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string PaymentId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string BillId { get; set; }

       
    }
}
