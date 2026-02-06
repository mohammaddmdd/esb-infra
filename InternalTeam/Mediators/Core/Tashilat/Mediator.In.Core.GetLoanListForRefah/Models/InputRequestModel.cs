using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;


namespace Mediator.In.Core.GetLoanListForRefah.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string FileNumber { get; set; }

        public string CustomerNumber { get; set; }

        public string StatusCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string FromDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ToDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string LoanTypeCode { get; set; }

        public string UserGroup { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string FirstIndex { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string MaxCount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string FirstInstallment { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string MaxInstallmentCount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string EffectiveDate { get; set; }

        public string ManualId { get; set; }

        public string BranchGroup { get; set; }

        public int? UnPayedInstallmentCount { get; set; }
    }
}
