using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Core.GetLoanList.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string FileNumber { get; set; }

        public int? CustomerNumber { get; set; }

        public string LoanTypeCode { get; set; }

        public string StatusCode { get; set; }

        public long? StatusId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string FromDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ToDate { get; set; }

        public int? FirstIndex { get; set; }

        public int? MaxCount { get; set; }

        public string BranchGroup { get; set; }

        public string UserGroup { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string FirstInstallment { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string MaxInstallmentCount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string EffectiveDate { get; set; }

        /// <summary>
        /// شناسه ای یکتا برای تشخیص پرونده
        /// </summary>
        public string ManualId { get; set; }

        public int? UnPayedInstallmentCount { get; set; }
    }
}