using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Cms.IssueBonCard
{
    public interface IRequestBody { }

    public class RequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CustomerName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string PersonnelCode { get; set; }

        public string NationalId { get; set; }

        public string MobileNumber { get; set; }

        public decimal Amount { get; set; } = 0;

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;")]
        public string CustomerType { get; set; }

        public string TextOnCard { get; set; }

        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string BranchCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string FileDesc { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int OrganizationCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int CardGroupCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string FirstChargeAccount { get; set; }

        public string PayType { get; set; }

        public string DepositNumber { get; set; }

        public bool? SetNewExpireDate { get; set; }

        public string NewExpireDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int FeePayType { get; set; }

        public string PayFeeAccountNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }

        public string DeviceIP { get; set; }

        public string TerminalId { get; set; }

        public string TerminalTypeCode { get; set; }
    }
}
