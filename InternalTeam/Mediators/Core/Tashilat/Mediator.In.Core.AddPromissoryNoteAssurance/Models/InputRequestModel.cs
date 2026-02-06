using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.Core.AddPromissoryNoteAssurance.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public long CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long AssuranceTypeCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Price { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string MortgageDuration { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string MortgageStartDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<string> PromissoryNoteNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<string> PromissoryNoteAmount { get; set; }

        public List<string> PromissoryNoteIssueDate { get; set; }

        public List<string> PromissoryNoteExpireDate { get; set; }

        public bool? IsSpecial { get; set; }

        public string RelatedFileNumber { get; set; }
        
        public List<string> AttCode { get; set; }

        public List<string> AttValue { get; set; }

        public List<AssuranceInfo> AssuranceInfo { get; set; }

        public List<UnderwriterInfo> UnderwriterInfo { get; set; }

        public List<SignersInfo> SignersInfo { get; set; }

        public string UniqueTrackingCode { get; set; }

    }

    public class AssuranceInfo
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string PromissoryNoteIndex { get; set; }

        public string TotalTreasuryNumber { get; set; }

        public string TotalTreasurySeries { get; set; }

        public bool DemandNote { get; set; }

        public string InsteadOfPaying { get; set; }

        public string Remittance { get; set; }
    }

    public class UnderwriterInfo
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string EndorserIndex { get; set; }

        public string EndorserCustomerNumber { get; set; }

        public string EndorserCustomerName { get; set; }

        public string EndorserFatherName { get; set; }

        public string EndorserJob { get; set; }

        public string EndorserNationalCode { get; set; }

        public string EndorserAddress { get; set; }
    }

    public class SignersInfo
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string SignatoryIndex { get; set; }

        public string SignatoryCustomerNumber { get; set; }

        public string SignatoryCustomerName { get; set; }

        public string SignatoryFatherName { get; set; }

        public string SignatoryJob { get; set; }

        public string SignatoryNationalCode { get; set; }

        public string SignatoryAddress { get; set; }
    }
}
