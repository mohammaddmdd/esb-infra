using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.GuaranteeFileListByCustomerNumber.Models
{
    public class InputRequestModel
    {
        public string CustomerNumber { get; set; }
        public string StakeholderNationalCode { get; set; }
        public string Status { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string IssueDateFrom { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string IssueDateTo { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string ExpireDateFrom { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string ExpireDateTo { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public string NationalCode { get; set; }
    }
}