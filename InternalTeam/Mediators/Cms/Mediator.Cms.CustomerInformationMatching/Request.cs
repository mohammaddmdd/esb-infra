using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Cms.CustomerInformationMatching
{
    public class Request
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string CardNumber { get; set; }
        public string MobileNumber { get; set; }
        public string NationalId { get; set; }
        public string DepositNumber { get; set; }
 
    }
}
