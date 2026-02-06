using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.ModifyMandateInfo.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string OldMandateRequestId { get; set; }
        public string MandateRequestId { get; set; }
        public string CustomerNumber { get; set; }
        public string NationalCode { get; set; }
        public string Name { get; set; }
        public string MobileNumber { get; set; }
        public string PostalCode { get; set; }
        public string RegistrationNo { get; set; }
        public string Address { get; set; }
        public string EmailAddress { get; set; }
        public string Bank { get; set; }
        public string BranchCode { get; set; }
        public string DebtorIban { get; set; }
        public string MaxAmount { get; set; }
        public string Period { get; set; }
        [JsonConverter(typeof(ESBJsonConverter),"PDateTime(YYYY/MM/DD)")]
        public string FromDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string ToDate { get; set; }
        public string Nationality { get; set; }
        public string CreditorIban { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string ReferredDocDate { get; set; }
        public string ReferredDocNo { get; set; }
        public string RemainingAmountDepositNumber { get; set; }
        public string ReferredDocType { get; set; }
        public string CountryCode { get; set; }
    }
}
