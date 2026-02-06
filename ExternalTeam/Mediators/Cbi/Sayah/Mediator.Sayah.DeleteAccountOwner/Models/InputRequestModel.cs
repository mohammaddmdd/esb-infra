using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Sayah.DeleteAccountOwner.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString")]
        public string BankCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString")]
        public string FollowCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString")]
        public string AccountOwnerType { get; set; }
        public string NationalId { get; set; }
        public string LegalId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptystring=>1038;pdatetime(yyyyMMdd)=>1984;Range(10000101::16000102)=>1984")]
        public string DeleteDate { get; set; }
    }
}
