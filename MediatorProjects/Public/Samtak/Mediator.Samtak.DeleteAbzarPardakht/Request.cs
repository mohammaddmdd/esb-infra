using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Samtak.DeleteAbzarPardakht
{
    public class Request
    {
        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(NonEmptyStringConverter))]
        //[Description("کد بانک")]
        public string BankShobehCode { get; set; }
        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(NonEmptyStringConverter))]
        //[Description("شماره ابزارپرداخت")]
        public string ShomarehAbzar { get; set; }

    }


}
