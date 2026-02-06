using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.Core.UpdateLoanFileInPayment.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string FileNumber { get; set; }
        public string DepositNumber { get; set; }
        public string GrantDepositNumber { get; set; }
        public string SubsidyDepositNumber { get; set; }
        public List<string> ThirdPartyDepositNumbers { get; set; }
        public string CityCode { get; set; }
        public string ReceiveTarget { get; set; }
        public string UseType { get; set; }
        public string EconomicalSectionCode { get; set; }
        public string SubEconomicalSectionCode { get; set; }
        public string ExceptionCode { get; set; }
        public string InquiryNumber { get; set; }
        public string GovernmentGuaranteeNumber { get; set; }
        public string Description { get; set; }
        public string RenewFileNumber { get; set; }
        public string CredibilityRank { get; set; }

    }
}

