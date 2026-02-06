using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.ExecuteFormulaDepositSignature.Models.Requests
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public List<DebtorSignatureInfo> DebtorSignatureInfoList { get; set; }
    }

    public class DebtorSignatureInfo
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string Amount { get; set; }

        public List<string> SelectedSignatures { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)")]
        public string SelectedFormula { get; set; }
    }
}
