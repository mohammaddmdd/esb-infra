using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Bi.GetTransactionOfOrganizationBonCard.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd HH:mm:ss)")]
        public string FromDate { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd HH:mm:ss)")]
        public string ToDate { get; set; }     
        public string DepositNumber { get; set; }
        public string CardNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string AmountFrom { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string AmountTo { get; set; }
        public string TransactionTypeCode { get; set; }
        public string ResultCode { get; set; }
        public string OrganizationId { get; set; }
        public string Page { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Size { get; set; }

    }
}
