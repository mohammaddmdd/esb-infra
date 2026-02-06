using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using Mediator.Sayah.GetFollowCD.Shares;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Sayah.GetFollowCD.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public Customer Customer { get; set; }
        [JsonProperty(Required = Required.Always)]
        public Account Account { get; set; }
        public string TransactionId { get; set; }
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
    public class Account
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString")]
        public string BankCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString")]
        public string AccountType { get; set; }
        public string ShobeCode { get; set; }
        public string ShebaId { get; set; }
        public string AccountCode { get; set; }
        public string AccountNature { get; set; }
        public string ArzCode { get; set; }
        public string AccountState { get; set; }
        public string OpenDate { get; set; }
        public string DepositType { get; set; }
        public string ChangeDate { get; set; }
        public string FollowCode { get; set; }
        public string WithdrawalDeviceType { get; set; }
        public string SamatId { get; set; }
    }
}
