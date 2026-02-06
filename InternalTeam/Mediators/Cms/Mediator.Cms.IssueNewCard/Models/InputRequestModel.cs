using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Cms.IssueNewCard.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public CustomerEnumType CustomerType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CustomerNumber { get; set; }

        public string NationalId { get; set; }

        public string TransactionId { get; set; }

        public bool ChangeNameOnCard { get; set; }

        public string CardHolderFullName { get; set; }

        public string CardHolderLatinName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DepositNumber { get; set; }

        public string ExpireDate { get; set; }

        public long? CardGroupId { get; set; }

        public int? CardGroupCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public FeePayEnumType FeePayType { get; set; }

        public bool ApplyFeeDiscount { get; set; }

        public double? AppliedFeeAmount { get; set; }

        public string DiscountDescription { get; set; }

        public DiscountCauseType? DiscountCause { get; set; }

        public string AdditionalField { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string FileDescription { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string BranchCode { get; set; }

        public List<string> SubAccountNumbers { get; set; }

        public string DeviceIP { get; set; }

        public string TerminalId { get; set; }

        public string TerminalTypeCode { get; set; }

        public string UserId { get; set; }
    }

    public enum CustomerEnumType
    {
        True = 0,
        False = 1
    }

    public enum FeePayEnumType
    {
        WithdrawFromDeposit = 0,
        NoCharge = 1
    }

    public enum DiscountCauseType
    {
        Colleague = 1,
        Retired_Colleague = 2,
        Judicial_Sentence = 3,
        Branches_Managements = 4,
        Communication_Organizations = 5,
        Armed_Forces = 6,
        Insufficient_Liquidity = 7,
        Other = 8
    }
}
