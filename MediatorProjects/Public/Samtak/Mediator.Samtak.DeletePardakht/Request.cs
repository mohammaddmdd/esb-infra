using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Samtak.DeletePardakht
{
    public class Request
    {
        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(NonEmptyStringConverter))]
        //[Description("کد بانک")]
        public string BankShobehCode { get; set; }
        public string ShomarehAbzar { get; set; }
        public string ShomarehRadifSanad { get; set; }
 
    }

}
