using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.InquiryNationalIdAndGenderWithDepositNumber
{
   public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public string DepositNumberOrIban { get; set; }
    }
}
