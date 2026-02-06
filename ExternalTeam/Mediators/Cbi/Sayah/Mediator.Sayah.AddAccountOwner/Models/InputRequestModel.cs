using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Sayah.AddAccountOwner.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString")]
        public string BankCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string FollowCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        public Customer Customer { get; set; }
    }
    public class Customer
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString")]
        public string CustomerType { get; set; }
        public string NationalCd { get; set; }
        public string LegalId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString")]
        public string ShahabCd { get; set; }
        public string Sex { get; set; }
        public string SpecialCases { get; set; }
    }
}
