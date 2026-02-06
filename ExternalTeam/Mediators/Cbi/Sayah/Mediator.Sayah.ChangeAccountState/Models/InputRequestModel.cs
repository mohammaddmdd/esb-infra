using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Sayah.ChangeAccountState.Models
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

        public string ShobeCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptystring")]
        public string FollowCode { get; set; }
      
        public string ShebaId { get; set; }
       
        public string AccountCode { get; set; }
      
        public string AccountNature { get; set; }
       
        public string AccountType { get; set; }
        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptystring")]
        public string DepositType { get; set; }
        
        public string ArzCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptystring")]
        public string AccountState { get; set; }
        
        public string OpenDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string WithdrawalDeviceType { get; set; }

        public string SamatId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string ChangeDate { get; set; }
        
    }
}
