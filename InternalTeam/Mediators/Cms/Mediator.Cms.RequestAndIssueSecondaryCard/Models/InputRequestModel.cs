using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Cms.RequestAndIssueSecondaryCard.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString=>1038")]
        public string CardNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public RequestCause RequestCause { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string FileDesc { get; set; }

        public string DepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public PayType PayType { get; set; }

        public bool ApplyFeeDiscount { get; set; }

        public string AppliedFeeAmount { get; set; }

        public string DiscountDesc { get; set; }

        public DiscountCause? DiscountCause { get; set; }

        public string AdditionalField { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }

        public string ExpireDate { get; set; }

        public string Address { get; set; }

        public string PostalCode { get; set; }

        public string MobileNumber { get; set; }

        public string ConfirmationCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string IssueSecondaryCardType { get; set; }

        public string DeviceIP { get; set; }

        public string TerminalId { get; set; }

        public string TerminalTypeCode { get; set; }
    }

    public enum PayType
    {
        WithdrawalDeposit = 2,
        LackCost = 4
    }

    public enum DiscountCause
    {
        Colleague = 1,
        RetiredColleague = 2,
        JudicialAuthorities = 3,
        ManagementAndBranches = 4,
        ProphecyOrganizations = 5,
        ArmedForces = 6,
        LackSufficientLiquidity = 7,
        Other = 8
    }

    public enum RequestCause
    {
        CardLoss = 3,
        CardSteal = 4,
        Replacement = 5,
        CardExpiration = 2,
    }
}
