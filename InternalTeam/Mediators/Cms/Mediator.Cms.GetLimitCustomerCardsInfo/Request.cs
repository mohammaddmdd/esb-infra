using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Cms.GetLimitCustomerCardsInfo
{
    public class Request
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string DepositNumber { get; set; }
    }
    public class CustomerCardsInfoModel
    {
        public string MainDepositNumber { get; set; }
        public string State { get; set; }
        public string CardPAN { get; set; }
        public string Cvv2 { get; set; }
        public string ExpireDate { get; set; }
        public string CardType { get; set; }
    }
}
