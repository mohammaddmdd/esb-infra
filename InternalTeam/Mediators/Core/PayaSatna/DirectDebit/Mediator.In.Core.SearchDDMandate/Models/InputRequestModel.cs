using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.SearchDDMandate.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string MandateRequestId { get; set; }
        public string CustomerNumber { get; set; }
        public string IssueBranchCode { get; set; }
        public string ReferredDocNo { get; set; }
        public string DebtorNationalCode { get; set; }
        public string DebtorIban { get; set; }
        public string CreditorNationalCode { get; set; }
        public string CreditorIban { get; set; }
        public string Bank { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string FromRegisterDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")] 
        public string ToRegisterDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string FromExpireDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ToExpireDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string FromActiveDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ToActiveDate { get; set; }
        public bool? CustomerType { get; set; }
        public string MandateType { get; set; }
        public string State { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int FirstIndex { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int MaxResult { get; set; }
    }
}