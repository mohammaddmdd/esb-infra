using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Xml.Serialization;

namespace Mediator.MCI.InsertVirtualVosoli
{

    public class Request
    {
        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string P_bank { get; set; }
        public string P_pay_date { get; set; }
        public string P_bill_id { get; set; }
        public string P_payment_id { get; set; }
        public string P_ref_code { get; set; }
        public string P_branch { get; set; }
        public string P_channel_type { get; set; }
        public string P_send_date { get; set; }

    }
}
