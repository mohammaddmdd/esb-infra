using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.SaveWithdrawCondition.Models.Requests
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Id { get; set; }

        public string Description { get; set; }

        public string SignatureFormula { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string StartDate { get; set; }

        public string DepositNumber { get; set; }

        public Dictionary<string, string> Signatures { get; set; }

        public List<FormulaSignatureExtraInfo> FormulaSignatureExtraInfos { get; set; }
    }

    public class FormulaSignatureExtraInfo
    {
        public string Description { get; set; }

        public string SignatureFormula { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string AmountFrom { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string AmountTo { get; set; }

        public Dictionary<string, string> Signatures { get; set; }
    }
}
