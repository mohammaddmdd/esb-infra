using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.SearchLoanIB1.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string FromDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ToDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string EffectiveDate { get; set; }
        public string ManualId { get; set; }
        public string CustomerNumber { get; set; }

        public string FileNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string FirstIndex { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string MaxCount { get; set; }

        public string LoanTypeCode { get; set; }

        public string StatusId { get; set; }

        public string BranchGroupCode { get; set; }

        public string UserGroup { get; set; }
    }
}

