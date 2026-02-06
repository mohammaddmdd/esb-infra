using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Hamyari.GetkanonAndProject.Models
{
   public class RequestModel
    {
        public string CustomerNumber { get; set; }
        public string BankerCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(InternetBankPanel,EsbCustomerMobileBank,EsbCustomerPishkhan)")]
        public string PanelType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DepositNumber { get; set; }

    }
}
