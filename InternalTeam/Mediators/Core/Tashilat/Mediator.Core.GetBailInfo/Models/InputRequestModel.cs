using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Core.GetBailInfo.Models
{
    public interface IRequestModel { }
    public class InputRequestModel : IRequestModel
    {
        public string NationalCode { get; set; }
        public string GuaranteeNo { get; set; }
        public string CentralBankCode { get; set; }
        public bool IsDefaultCurrency { get; set; } = true;
        public string BranchCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Amount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string IssueDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ExpireDate { get; set; }

        public bool? MustIssued { get; set; }
    }
}