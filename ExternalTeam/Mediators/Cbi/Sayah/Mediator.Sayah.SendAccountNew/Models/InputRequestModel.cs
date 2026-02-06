using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Sayah.SendAccountNew.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public Account Account { get; set; }
    }

    public class Account
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptynumericstring")]
        public string BankCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptynumericstring")]
        public string ShobeCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptystring")]
        public string FollowCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptystring")]
        public string ShebaId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptystring")]
        public string AccountCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptystring")]
        public string AccountNature { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptystring")]
        public string DepositType { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptystring")]
        public string ArzCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptystring")]
        public string AccountState { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptystring=>1038;pdatetime(yyyyMMdd)=>1984;Range(10000101::16000102)=>1984")]
        public string OpenDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptystring")]
        public string WithdrawalDeviceType { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptystring")]
        public string AccountType { get; set; }
        public string SamatId { get; set; }
        public string ChangeDate { get; set; }

    }
}